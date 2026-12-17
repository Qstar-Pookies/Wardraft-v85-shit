// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
[DefaultExecutionOrder(-32000)]
private class ScopeStabilizeSelfTest.Driver : MonoBehaviour // TypeDefIndex: 1417
{
	// Fields
	public Action step; // 0x20

	// Methods

	private void Update()
	{
		System_Action_o *pSVar1;

		pSVar1 = this.step;
		if (pSVar1 != null) {
			(*(code *)pSVar1.invoke_impl)(pSVar1.method_code,pSVar1.method);
			return;
		}
		return;
	}

	public void .ctor()
	{
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}
}

// Namespace: 
[DefaultExecutionOrder(32000)]
private class ScopeStabilizeSelfTest.Late : MonoBehaviour // TypeDefIndex: 1418
{
	// Fields
	public Action step; // 0x20

	// Methods

	private void LateUpdate()
	{
		System_Action_o *pSVar1;

		pSVar1 = this.step;
		if (pSVar1 != null) {
			(*(code *)pSVar1.invoke_impl)(pSVar1.method_code,pSVar1.method);
			return;
		}
		return;
	}

	public void .ctor()
	{
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}
}

// Namespace: 
private struct ScopeStabilizeSelfTest.Stats // TypeDefIndex: 1419
{
	// Fields
	public float rms; // 0x0
	public float peak; // 0x4
}

// Namespace: 
private sealed class ScopeStabilizeSelfTest.<>c__DisplayClass38_0.<<Test>g__Sample|2>d : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1420
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public ScopeStabilizeSelfTest.<>c__DisplayClass38_0 <>4__this; // 0x20
	public bool rigidCheck; // 0x28
	public float seconds; // 0x2C
	private float <until>5__2; // 0x30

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
		System_Action_o **ppSVar2;
		System_Action_o *__this_00;
		System_Collections_Generic_List_Vector3__o *pSVar3;
		Wardraft_Dev_ScopeStabilizeSelfTest___c__DisplayClass38_0_o *object;
		Wardraft_Dev_ScopeStabilizeSelfTest_Late_o *pWVar4;
		float fVar5;

		iVar1 = this.__1__state;
		object = this.__4__this;
		if (iVar1 == 2) {
			this.__1__state = -1;
		}
		else {
			if (iVar1 == 1) {
				this.__1__state = -1;
			}
			else {
				if (iVar1 != 0) {
					return false;
				}
				this.__1__state = -1;
				if ((object == null) || (object.late == null)) goto LAB_02af3068;
				ppSVar2 = &object.late.step;
				*ppSVar2 = 0x0;
				func_0x026009b8(ppSVar2,0);
				fVar5 = UnityEngine_Time.get_time();
				this._until_5__2 = fVar5 + 0.4;
			}
			fVar5 = UnityEngine_Time.get_time();
			if (fVar5 < this._until_5__2) {
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				this.__1__state = 1;
				return true;
			}
			if ((object == null) || (pSVar3 = object.dirs, pSVar3 == null)) goto LAB_02af3068;
			pSVar3._size = 0;
			pSVar3._version = pSVar3._version + 1;
			object.maxRigid = 0.0;
			object.frames = 0;
			object.stabFrames = 0;
			pWVar4 = object.late;
			object.rigidCheckOn = this.rigidCheck;
			__this_00 = func_0x02600c80(System_Action_TypeInfo);
			System_Action.ctor(__this_00,object, (longlong) Method_Wardraft_Dev_ScopeStabilizeSelfTest_<>c__DisplayClass38_0_<Test>g__Record_1__);
			if (pWVar4 == null) goto LAB_02af3068;
			ppSVar2 = &pWVar4.step;
			*ppSVar2 = __this_00;
			func_0x026009b8(ppSVar2,__this_00);
			fVar5 = UnityEngine_Time.get_time();
			this._until_5__2 = fVar5 + this.seconds;
		}
		fVar5 = UnityEngine_Time.get_time();
		if (fVar5 < this._until_5__2) {
			this.__2__current = 0x0;
			func_0x026009b8(&this.__2__current,0);
			this.__1__state = 2;
			return true;
		}
		if ((object != null) && (object.late != null)) {
			ppSVar2 = &object.late.step;
			*ppSVar2 = 0x0;
			func_0x026009b8(ppSVar2,0);
			return false;
		}
		LAB_02af3068:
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_ScopeStabilizeSelfTest_<>c__DisplayClass38_0_<<Test>g__Sample_2>d_System_Collections_IEnumerator_Reset__);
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
private sealed class ScopeStabilizeSelfTest.<>c__DisplayClass38_0 // TypeDefIndex: 1421
{
	// Fields
	public Transform eye; // 0x10
	public GunRecoil recoil; // 0x18
	public Gun gun; // 0x20
	public List<Vector3> dirs; // 0x28
	public int frames; // 0x30
	public int stabFrames; // 0x34
	public bool rigidCheckOn; // 0x38
	public float maxRigid; // 0x3C
	public ScopeStabilizeSelfTest <>4__this; // 0x40
	public Quaternion gunInHand; // 0x48
	public ScopeStabilizeSelfTest.Late late; // 0x58
	public Vector3 aimInHand; // 0x60
	public Vector3 displayed; // 0x6C
	public bool fired; // 0x78
	public float shotErr; // 0x7C
	public float rawErr; // 0x80
	public bool wasStab; // 0x84

	// Methods

	public void .ctor()
	{
		return;
	}

	internal void <Test>g__EyeAtScope|0()
	{
		UnityEngine_Transform_o *pUVar1;
		UnityEngine_Transform_o *pUVar2;
		UnityEngine_Vector3_o forward;

		if ((this.recoil != null) && (pUVar1 = this.recoil.eyepiece, pUVar1 != null)) {
			pUVar2 = this.eye;
			UnityEngine_Transform.get_position(pUVar1);
			if ((this.gun != null) && (pUVar1 = UnityEngine_Component.get_transform(this.gun), pUVar1 != null)) {
				UnityEngine_Transform.get_forward(pUVar1);
				if (this.gun != null) {
					pUVar1 = UnityEngine_Component.get_transform(this.gun);
					if (pUVar1 != null) {
						forward = UnityEngine_Transform.get_forward(pUVar1);
						UnityEngine_Quaternion.LookRotation(forward,UnityEngine_Vector3.upVector);
						if (pUVar2 != null) {
							if (pcRam0000000005e1b380 == (code *)0x0) {
								pcRam0000000005e1b380 = (code *)func_0x026009d0(&UNK_011749d7 /* constant table: int[] {1953066581, 1735279993, 778399337, 1851880020} */,0);
							}
							(*pcRam0000000005e1b380)(pUVar2,&stack0xffffffffffffffd0,&stack0xffffffffffffffc0);
							return;
						}
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	internal void <Test>g__Record|1()
	{
		uint uVar1;
		UnityEngine_Vector3_o item;
		MethodInfo *pMVar2;
		System_Collections_Generic_List_Vector3__o *__this_00;
		Wardraft_Interaction_HandGrabber_o *__this_01;
		UnityEngine_Transform_o *pUVar3;
		UnityEngine_Vector3_array *pUVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		float fVar13;
		UnityEngine_Quaternion_o UVar14;
		UnityEngine_Vector3_o UStack_60;
		UnityEngine_Vector3_o UStack_50;

		UStack_50.z = 0.0;
		UStack_50.x = 0.0;
		UStack_50.y = 0.0;
		UStack_60.z = 0.0;
		UStack_60.x = 0.0;
		UStack_60.y = 0.0;
		if (this.gun != null) {
			Wardraft_Weapons_Gun.GetAimRay(this.gun,&UStack_60,&UStack_50);
			pMVar2 = Method_System_Collections_Generic_List<Vector3>_Add__;
			__this_00 = this.dirs;
			if (__this_00 != null) {
				item.y = UStack_50.y;
				item.x = UStack_50.x;
				item.z = UStack_50.z;
				pUVar4 = __this_00._items;
				__this_00._version = __this_00._version + 1;
				if (pUVar4 != null) {
					uVar1 = __this_00._size;
					if (uVar1 < (uint)pUVar4.Length) {
						__this_00._size = uVar1 + 1;
						pUVar4[(int)uVar1].x = UStack_50.x;
						pUVar4[(int)uVar1].y = UStack_50.y;
						pUVar4[(int)uVar1].z = UStack_50.z;
					}
					else {
						System_Collections_Generic_List<Vector3>.AddWithResize(__this_00,item, *(MethodInfo_35CCB3C **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
					}
					this.frames = this.frames + 1;
					if (this.recoil != null) {
						if (this.recoil.stabilizedLastFrame != false) {
							this.stabFrames = this.stabFrames + 1;
						}
						if (this.rigidCheckOn == false) {
							return;
						}
						if ((this.__4__this != null) && (__this_01 = this.__4__this.right, __this_01 != null)) {
							fVar13 = this.maxRigid;
							pUVar3 = UnityEngine_Component.get_transform(__this_01);
							if (pUVar3 != null) {
								UVar14 = UnityEngine_Transform.get_rotation(pUVar3);
								UVar14 = UnityEngine_Quaternion.Inverse(UVar14);
								fVar11 = UVar14.w;
								fVar9 = UVar14.z;
								fVar8 = UVar14.y;
								fVar6 = UVar14.x;
								if ((this.gun != null) && (pUVar3 = UnityEngine_Component.get_transform(this.gun), pUVar3 != null)) {
									UVar14 = UnityEngine_Transform.get_rotation(pUVar3);
									fVar12 = UVar14.w;
									fVar10 = UVar14.z;
									fVar7 = UVar14.y;
									fVar5 = UVar14.x;
									fVar6 = (float)NEON_fminnm(ABS((this.gunInHand).w * (((fVar11 * fVar12 - fVar6 * fVar5) - fVar8 * fVar7) - fVar9 * fVar10) + (this.gunInHand).z * ((fVar6 * fVar7 + fVar11 * fVar10 + fVar9 * fVar12) - fVar8 * fVar5) + (this.gunInHand).x * ((fVar8 * fVar10 + fVar11 * fVar5 + fVar6 * fVar12) - fVar9 * fVar7) + (this.gunInHand).y * ((fVar9 * fVar5 + fVar11 * fVar7 + fVar8 * fVar12) - fVar6 * fVar10)),0x3f800000);
									fVar8 = 0.0;
									if (fVar6 <= 0.999999) {
										fVar6 = (float)func_0x05699b20();
										fVar8 = (fVar6 + fVar6) * 57.29578;
									}
									if (fVar13 <= fVar8) {
										fVar13 = fVar8;
									}
									this.maxRigid = fVar13;
									return;
								}
							}
						}
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	[IteratorStateMachine(typeof(ScopeStabilizeSelfTest.<>c__DisplayClass38_0.<<Test>g__Sample|2>d))]
	internal IEnumerator <Test>g__Sample|2(float seconds, bool rigidCheck)
	{
		System_Collections_IEnumerator_o *__this_00;

		__this_00 =  func_0x02600c80(Wardraft_Dev_ScopeStabilizeSelfTest_<>c__DisplayClass38_0_<<Test>g__Sample_2>d_TypeInfo);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		*(float *)&__this_00[1].field_0x14 = seconds;
		__this_00[1].field_0x10 = rigidCheck;
		return __this_00;
	}

	internal void <Test>b__3()
	{
		UnityEngine_Vector3_o UStack_20;

		UStack_20.z = 0.0;
		UStack_20.x = 0.0;
		UStack_20.y = 0.0;
		if (this.gun != null) {
			Wardraft_Weapons_Gun.GetAimRay(this.gun,&UStack_20,&this.displayed);
			return;
		}
		ThrowNullReferenceException();
	}

	internal void <Test>b__4(ShotInfo s)
	{
		Wardraft_Interaction_HandGrabber_o *__this_00;
		UnityEngine_Transform_o *__this_01;
		float fVar1;
		double dVar2;
		float fVar3;
		float fVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		UnityEngine_Vector3_o UVar10;
		UnityEngine_Quaternion_o rotation;

		this.fired = true;
		fVar4 = (this.displayed).x;
		fVar5 = (this.displayed).y;
		fVar9 = (s.direction).x;
		fVar8 = (s.direction).y;
		fVar6 = (s.direction).z;
		fVar7 = (this.displayed).z;
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		fVar1 = SQRT((fVar6 * fVar6 + fVar9 * fVar9 + fVar8 * fVar8) * (fVar7 * fVar7 + fVar4 * fVar4 + fVar5 * fVar5));
		fVar3 = 0.0;
		if (1e-15 <= fVar1) {
			fVar1 = (fVar6 * fVar7 + fVar9 * fVar4 + fVar8 * fVar5) / fVar1;
			if (fVar1 < -1.0) {
				fVar1 = -1.0;
			}
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			dVar2 = (double)FUN_05699c10((double)fVar1);
			fVar3 = (float)dVar2 * 57.29578;
		}
		this.shotErr = fVar3;
		if (((this.__4__this != null) && (__this_00 = this.__4__this.right, __this_00 != null)) && (__this_01 = UnityEngine_Component.get_transform(__this_00), __this_01 != null)) {
			rotation = UnityEngine_Transform.get_rotation(__this_01);
			UVar10 = UnityEngine_Quaternion.op_Multiply(rotation,this.aimInHand);
			fVar6 = UVar10.z;
			fVar5 = UVar10.y;
			fVar4 = UVar10.x;
			fVar7 = (this.displayed).x;
			fVar8 = (this.displayed).y;
			fVar9 = (this.displayed).z;
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar1 = SQRT((fVar6 * fVar6 + fVar4 * fVar4 + fVar5 * fVar5) * (fVar9 * fVar9 + fVar7 * fVar7 + fVar8 * fVar8));
			fVar3 = 0.0;
			if (1e-15 <= fVar1) {
				fVar1 = (fVar6 * fVar9 + fVar4 * fVar7 + fVar5 * fVar8) / fVar1;
				if (fVar1 < -1.0) {
					fVar1 = -1.0;
				}
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				dVar2 = (double)FUN_05699c10((double)fVar1);
				fVar3 = (float)dVar2 * 57.29578;
			}
			this.rawErr = fVar3;
			if (this.recoil != null) {
				this.wasStab = this.recoil.stabilizedLastFrame;
				return;
			}
		}
		ThrowNullReferenceException();
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class ScopeStabilizeSelfTest.<>c__DisplayClass38_1 // TypeDefIndex: 1422
{
	// Fields
	public float endT; // 0x10
	public float maxLag; // 0x14
	public float settle; // 0x18
	public ScopeStabilizeSelfTest.<>c__DisplayClass38_0 CS$<>8__locals1; // 0x20

	// Methods

	public void .ctor()
	{
		return;
	}

	internal void <Test>b__5()
	{
		float fVar1;
		float fVar2;
		float fVar3;
		Wardraft_Interaction_HandGrabber_o *__this_00;
		UnityEngine_Transform_o *__this_01;
		Wardraft_Dev_ScopeStabilizeSelfTest___c__DisplayClass38_0_o *pWVar4;
		Wardraft_Dev_ScopeStabilizeSelfTest_o *pWVar5;
		float fVar6;
		float fVar7;
		double dVar8;
		float fVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		UnityEngine_Vector3_o UVar13;
		UnityEngine_Quaternion_o rotation;
		UnityEngine_Vector3_o UStack_80;
		UnityEngine_Vector3_o UStack_70;

		UStack_70.z = 0.0;
		UStack_70.x = 0.0;
		UStack_70.y = 0.0;
		UStack_80.z = 0.0;
		UStack_80.x = 0.0;
		UStack_80.y = 0.0;
		fVar6 = UnityEngine_Time.get_time();
		pWVar4 = this.CS___8__locals1;
		if (((pWVar4 != null) && (pWVar4.__4__this != null)) && (pWVar4.gun != null)) {
			fVar12 = pWVar4.__4__this.t0;
			Wardraft_Weapons_Gun.GetAimRay(pWVar4.gun,&UStack_80,&UStack_70);
			if (((this.CS___8__locals1 != null) && (pWVar5 = this.CS___8__locals1.__4__this, pWVar5 != null)) && ((__this_00 = pWVar5.right, __this_00 != 0x0 && (__this_01 = UnityEngine_Component.get_transform(__this_00), __this_01 != null)))) {
				rotation = UnityEngine_Transform.get_rotation(__this_01);
				if (this.CS___8__locals1 != null) {
					UVar13 = UnityEngine_Quaternion.op_Multiply(rotation,this.CS___8__locals1.aimInHand);
					fVar3 = UStack_70.z;
					fVar11 = UVar13.z;
					fVar9 = UVar13.y;
					fVar7 = UVar13.x;
					fVar1 = UStack_70.x;
					fVar2 = UStack_70.y;
					if ((System_Math_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					fVar6 = fVar6 - fVar12;
					fVar12 = SQRT((fVar11 * fVar11 + fVar7 * fVar7 + fVar9 * fVar9) * (fVar3 * fVar3 + fVar1 * fVar1 + fVar2 * fVar2));
					fVar10 = 0.0;
					if (1e-15 <= fVar12) {
						fVar12 = (fVar11 * fVar3 + fVar7 * fVar1 + fVar9 * fVar2) / fVar12;
						if (fVar12 < -1.0) {
							fVar12 = -1.0;
						}
						if ((System_Math_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						dVar8 = (double)FUN_05699c10((double)fVar12);
						fVar10 = (float)dVar8 * 57.29578;
					}
					if (fVar6 <= this.endT) {
						fVar6 = this.maxLag;
						if (this.maxLag <= fVar10) {
							fVar6 = fVar10;
						}
						this.maxLag = fVar6;
					}
					else if ((fVar10 < 0.05) && (this.settle < 0.0)) {
						this.settle = fVar6 - this.endT;
					}
					return;
				}
			}
		}
		ThrowNullReferenceException();
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class ScopeStabilizeSelfTest.<Test>d__38 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1423
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public ScopeStabilizeSelfTest <>4__this; // 0x20
	private ScopeStabilizeSelfTest.<>c__DisplayClass38_0 <>8__1; // 0x28
	private ScopeStabilizeSelfTest.<>c__DisplayClass38_1 <>8__2; // 0x30
	private ItemNetwork <net>5__2; // 0x38
	private NetworkDemoDriver <demo>5__3; // 0x40
	private CombatNetwork <core>5__4; // 0x48
	private Transform <head>5__5; // 0x50
	private NetworkedGrabbable <mag>5__6; // 0x58
	private NetworkedGrabbable <g>5__7; // 0x60
	private GunData <data>5__8; // 0x68
	private ScopeView <scope>5__9; // 0x70
	private GunForegrip <foregrip>5__10; // 0x78
	private Vector3 <fwd>5__11; // 0x80
	private GameObject <eyeGo>5__12; // 0x90
	private Transform <far>5__13; // 0x98
	private ScopeStabilizeSelfTest.Driver <driver>5__14; // 0xA0
	private ScopeStabilizeSelfTest.Stats <oneOff>5__15; // 0xA8
	private ScopeStabilizeSelfTest.Stats <oneOn>5__16; // 0xB0
	private ScopeStabilizeSelfTest.Stats <twoOff>5__17; // 0xB8
	private float <wait>5__18; // 0xC0
	private Action<ShotInfo> <onFired>5__19; // 0xC8
	private float[] <>7__wrap19; // 0xD0
	private int <>7__wrap20; // 0xD8
	private float <rate>5__22; // 0xDC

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
		Wardraft_Dev_ScopeStabilizeSelfTest_Stats_o s;
		UnityEngine_Vector2_o UVar3;
		UnityEngine_Vector2_o UVar4;
		UnityEngine_Vector2_o UVar5;
		UnityEngine_Vector2_o UVar6;
		UnityEngine_Vector2_o UVar7;
		UnityEngine_Vector2_o UVar8;
		UnityEngine_Vector2_o UVar9;
		UnityEngine_Vector3_o fromDirection;
		bool bVar10;
		bool bVar11;
		UnityEngine_GameObject_o *pUVar12;
		Wardraft_Weapons_GunRecoil_o *pWVar13;
		System_Collections_IEnumerator_o *pSVar14;
		Wardraft_Dev_ScopeStabilizeSelfTest_c *pWVar15;
		Wardraft_Dev_ScopeStabilizeSelfTest_Late_o *pWVar16;
		Wardraft_Network_Items_NetworkedGrabbable_o *pWVar17;
		Wardraft_Network_Items_ItemNetwork_o *pWVar18;
		System_Action_o *pSVar19;
		System_Action_ShotInfo__o *__this_00;
		UnityEngine_Transform_o *__this_01;
		Wardraft_Weapons_ScopeView_o *pWVar20;
		Wardraft_Weapons_GunForegrip_o *pWVar21;
		System_Object_array *pSVar22;
		Il2CppObject *pIVar23;
		long lVar24;
		UnityEngine_Object_o *obj;
		System_String_o *pSVar25;
		Il2CppObject *pIVar26;
		Il2CppObject *pIVar27;
		System_Single_array **ppSVar28;
		undefined8 uVar29;
		MethodInfo *extraout_x1;
		Wardraft_Interaction_HandGrabber_o *__;
		MethodInfo *method_00;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *method_01;
		MethodInfo *extraout_x1_03;
		Wardraft_Dev_NetworkDemoDriver_o *pWVar30;
		System_String_o *pSVar31;
		MethodInfo *in_x3;
		MethodInfo *pMVar32;
		undefined1 uVar33;
		int iVar34;
		uint uVar35;
		Wardraft_Network_Items_NetworkedGun_o *pWVar36;
		Wardraft_Dev_ScopeStabilizeSelfTest___c__DisplayClass38_0_o *pWVar37;
		Wardraft_Weapons_Gun_o *pWVar38;
		UnityEngine_Vector3_StaticFields *pUVar39;
		Wardraft_Dev_ScopeStabilizeSelfTest___c__DisplayClass38_1_o *pWVar40;
		System_Nullable_bool__o *pSVar41;
		System_Single_array *pSVar42;
		UnityEngine_Transform_o *pUVar43;
		Wardraft_Dev_ScopeStabilizeSelfTest___c__DisplayClass38_0_o **ppWVar44;
		Wardraft_Dev_NetworkDemoDriver_o **ppWVar45;
		UnityEngine_Transform_o **ppUVar46;
		UnityEngine_GameObject_o **ppUVar47;
		System_Collections_Generic_List_Vector3__o *pSVar48;
		System_Text_StringBuilder_o *pSVar49;
		Wardraft_Interaction_HandGrabber_o *pWVar50;
		Wardraft_Weapons_MagazineWell_o *pWVar51;
		Wardraft_Weapons_Magazine_o *pWVar52;
		Wardraft_Dev_ScopeStabilizeSelfTest_Driver_o *pWVar53;
		Wardraft_Dev_ScopeStabilizeSelfTest___c__DisplayClass38_1_o **ppWVar54;
		Wardraft_Weapons_Gun_o **ppWVar55;
		Wardraft_Dev_ScopeStabilizeSelfTest_Driver_o **ppWVar56;
		System_Action_o **ppSVar57;
		Wardraft_Dev_ScopeStabilizeSelfTest_Late_o **ppWVar58;
		System_Collections_Generic_List_Vector3__o **ppSVar59;
		Wardraft_Weapons_ScopeView_o **ppWVar60;
		System_Text_StringBuilder_o *pSVar61;
		Wardraft_Dev_ScopeStabilizeSelfTest_o *__this_02;
		Wardraft_Network_Items_NetworkedGrabbable_o **ppWVar62;
		Wardraft_Weapons_GunForegrip_o **ppWVar63;
		Wardraft_Weapons_GunData_o **ppWVar64;
		float fVar65;
		float fVar66;
		float fVar67;
		undefined8 uVar68;
		undefined4 uVar69;
		float fVar70;
		float fVar71;
		float fVar72;
		undefined8 in_d1;
		undefined4 uVar74;
		ulong uVar73;
		undefined4 uVar75;
		float fVar76;
		float fVar77;
		undefined8 in_d2;
		undefined8 uVar78;
		undefined8 uVar79;
		float fVar81;
		float fVar82;
		undefined8 in_d3;
		undefined4 uVar83;
		undefined4 uVar84;
		float fVar85;
		float fVar86;
		undefined4 uVar87;
		float fVar88;
		float fVar89;
		float fVar90;
		float fVar91;
		float fVar92;
		UnityEngine_Vector3_o forward;
		UnityEngine_Vector3_o UVar93;
		UnityEngine_Vector3_o value;
		UnityEngine_Vector3_o UVar94;
		UnityEngine_Quaternion_o UVar95;
		Wardraft_Dev_ScopeStabilizeSelfTest_Stats_o WVar96;
		Wardraft_Network_Items_ItemNetwork_SpawnOptions_o WStack_230;
		undefined1 auStack_200 [12];
		float fStack_1f4;
		float fStack_1f0;
		float fStack_1ec;
		bool bStack_1e8;
		undefined7 uStack_1e7;
		Wardraft_Interaction_HandGrabber_o *pWStack_1e0;
		int iStack_1d8;
		undefined4 uStack_1d4;
		Wardraft_Network_Items_ItemNetwork_SpawnOptions_o WStack_1d0;
		System_Nullable_HandGrabber_SimulatedInput__o SStack_1a0;
		undefined4 uStack_188;
		undefined4 uStack_184;
		undefined8 uStack_180;
		undefined8 uStack_178;
		undefined8 uStack_170;
		undefined8 uStack_168;
		undefined8 uStack_160;
		undefined8 uStack_158;
		ulong uStack_150;
		float fStack_148;
		undefined4 uStack_144;
		float fStack_140;
		float fStack_13c;
		undefined4 uStack_138;
		undefined1 auStack_130 [16];
		ulong uStack_120;
		undefined8 uStack_118;
		ulong uStack_110;
		float fStack_108;
		undefined4 uStack_104;
		float fStack_100;
		float fStack_fc;
		undefined4 uStack_f8;
		float fStack_f4;
		UnityEngine_Vector3_o UStack_f0;
		Wardraft_Network_Items_ItemNetwork_SpawnOptions_o WStack_e0;
		UnityEngine_Vector3_o UStack_b0;
		undefined4 extraout_var;
		undefined4 uVar80;

		uVar83 = (undefined4)((ulong)in_d3 >> 0x20);
		uVar80 = (undefined4)((ulong)in_d2 >> 0x20);
		uVar74 = (undefined4)((ulong)in_d1 >> 0x20);
		UStack_b0.z = 0.0;
		UStack_b0.x = 0.0;
		UStack_b0.y = 0.0;
		UStack_f0.z = 0.0;
		UStack_f0.x = 0.0;
		UStack_f0.y = 0.0;
		WStack_e0.exactPose = false;
		WStack_e0._25_7_ = 0;
		WStack_e0.chambered = false;
		WStack_e0._17_3_ = 0;
		WStack_e0.rounds = 0;
		WStack_e0.reserve = 0;
		WStack_e0._44_4_ = 0;
		WStack_e0.grabWith = 0x0;
		WStack_e0.insertMag = 0x0;
		WStack_e0.holdStill = false;
		WStack_e0._1_3_ = 0;
		WStack_e0.tag = 0;
		fStack_f4 = 0.0;
		if (0x17 < (uint)this.__1__state) {
			return false;
		}
		__this_02 = this.__4__this;
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			pWVar37 =  func_0x02600c80(Wardraft_Dev_ScopeStabilizeSelfTest_<>c__DisplayClass38_0_TypeInfo);
			System_Object.ctor(pWVar37);
			ppWVar44 = &this.__8__1;
			*ppWVar44 = pWVar37;
			func_0x026009b8(ppWVar44,pWVar37);
			if (*ppWVar44 == null) break;
			(*ppWVar44).__4__this = this.__4__this;
			func_0x026009b8();
			if ((Wardraft_Dev_ScopeStabilizeSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Dev_ScopeStabilizeSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Dev_ScopeStabilizeSelfTest._Running_k__BackingField = true;
			if (__this_02 == null) break;
			__this_02.failures = 0;
			pSVar61 = func_0x02600c80(System_Text_StringBuilder_TypeInfo);
			System_Text_StringBuilder.ctor(pSVar61,"=== Scope stabilizing self-test (Osprey 50) ===\n");
			__this_02.report = pSVar61;
			func_0x026009b8(&__this_02.report,pSVar61);
			this._net_5__2 = Wardraft_Network_Items_ItemNetwork._Main_k__BackingField;
			func_0x026009b8();
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar30 =  UnityEngine_Object.FindObjectOfType<object>( Method_UnityEngine_Object_FindObjectOfType<NetworkDemoDriver>__);
			ppWVar45 = &this._demo_5__3;
			*ppWVar45 = pWVar30;
			func_0x026009b8(ppWVar45,pWVar30);
			bVar10 = UnityEngine_Object.op_Inequality(*ppWVar45,null);
			if (bVar10) {
				if (*ppWVar45 == null) break;
				UnityEngine_Behaviour.set_enabled(*ppWVar45,false);
			}
			if ((Wardraft_Dev_SelfKillSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Dev_SelfKillSelfTest.StopXR();
			Wardraft_Dev_SelfKillSelfTest.LocalHands(&__this_02.left,&__this_02.right);
			if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			this._core_5__4 = Wardraft_Combat_CombatNetwork._Main_k__BackingField;
			func_0x026009b8(&this._core_5__4);
			if (this._net_5__2 != null) {
				pWVar50 = __this_02.right;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar10 = UnityEngine_Object.op_Equality(pWVar50,null);
				if (!bVar10) {
					pWVar50 = __this_02.left;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar10 = UnityEngine_Object.op_Equality(pWVar50,null);
					if (!bVar10) goto code_r0x02af392c;
				}
			}
			pSVar31 = "needs the spawned local player (both hands)";
			Wardraft_Dev_ScopeStabilizeSelfTest.Check(__this_02,false,"needs the spawned local player (both hands)",in_x3);
			pWVar30 = *ppWVar45;
			goto code_r0x02af60c4;
		case 1:
			this.__1__state = -1;
		code_r0x02af392c:
			if ((this._core_5__4 != null) && (this._core_5__4._LocalDead_k__BackingField != false)) {
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				this.__1__state = 1;
				return true;
			}
			if ((__this_02 != null) && (pWVar50 = __this_02.right, pWVar50 != null)) {
				if (pWVar50._Held_k__BackingField != null) {
					Wardraft_Interaction_HandGrabber.DropHeld(pWVar50);
				}
				pWVar50 = __this_02.left;
				if (pWVar50 != null) {
					if (pWVar50._Held_k__BackingField != null) {
						Wardraft_Interaction_HandGrabber.DropHeld(pWVar50);
					}
					this.__2__current = 0x0;
					func_0x026009b8(&this.__2__current,0);
					iVar34 = 2;
					goto code_r0x02af6480;
				}
			}
			break;
		case 2:
			this.__2__current = 0x0;
			this.__1__state = -1;
			func_0x026009b8(&this.__2__current,0);
			iVar34 = 3;
			goto code_r0x02af6480;
		case 3:
			this.__1__state = -1;
			if (((__this_02 == null) || (__this_02.left == null)) || (pUVar43 = UnityEngine_Component.get_transform(__this_02.left), pUVar43 == null)) break;
			UVar94 = UnityEngine_Transform.get_localPosition(pUVar43);
			uVar78 = CONCAT44(uVar80,UVar94.z);
			uVar29 = CONCAT44(uVar74,UVar94.y);
			if (__this_02.left == null) break;
			uVar68 = uVar29;
			uVar79 = uVar78;
			pUVar43 = UnityEngine_Component.get_transform(__this_02.left);
			uVar80 = (undefined4)((ulong)uVar79 >> 0x20);
			uVar74 = (undefined4)((ulong)uVar68 >> 0x20);
			if (pUVar43 == null) break;
			UVar95 = UnityEngine_Transform.get_localRotation(pUVar43);
			uVar68 = CONCAT44(extraout_var,UVar95.x);
			uStack_110 = 0;
			fStack_108 = 0.0;
			uStack_104._0_1_ = false;
			uStack_104._1_1_ = false;
			uStack_104._2_2_ = 0;
			uStack_f8 = 0;
			fStack_100 = 0.0;
			fStack_fc = 0.0;
			FUN_03cbd5c0(UVar94.x,uVar29,uVar78,uVar68,CONCAT44(uVar74,UVar95.y),CONCAT44(uVar80,UVar95.z), CONCAT44(uVar83,UVar95.w),&uStack_110, Method_System_ValueTuple<Vector3,_Quaternion>__ctor__);
			uVar74 = (undefined4)((ulong)uVar68 >> 0x20);
			auStack_130[8] = false;
			auStack_130[9] = false;
			auStack_130._10_2_ = 0;
			auStack_130._12_4_ = 0.0;
			auStack_130._0_4_ = 0.0;
			auStack_130._4_4_ = 0.0;
			uStack_118 = 0;
			uStack_120 = 0;
			SStack_1a0.value.trigger = fStack_108;
			SStack_1a0.hasValue = (bool)(undefined1)uStack_110;
			SStack_1a0._1_3_ = uStack_110._1_3_;
			SStack_1a0.value.grip = (float)uStack_110._4_4_;
			SStack_1a0.value.stick.y = fStack_fc;
			uStack_188 = uStack_f8;
			SStack_1a0.value.primary = uStack_104._0_1_;
			SStack_1a0.value.secondary = uStack_104._1_1_;
			SStack_1a0.value._10_2_ = uStack_104._2_2_;
			SStack_1a0.value.stick.x = fStack_100;
			fVar65 = fStack_100;
			FUN_0384c34c(auStack_130,&SStack_1a0, Method_System_Nullable<ValueTuple<Vector3,_Quaternion>>__ctor__);
			pWVar50 = __this_02.right;
			(__this_02.leftKeep).value.Item1.y = (float)auStack_130._8_4_;
			(__this_02.leftKeep).value.Item1.z = (float)auStack_130._12_4_;
			(__this_02.leftKeep).hasValue = (bool)auStack_130[0];
			*(undefined3 *)&(__this_02.leftKeep).field_0x1 = auStack_130._1_3_;
			(__this_02.leftKeep).value.Item1.x = (float)auStack_130._4_4_;
			(__this_02.leftKeep).value.Item2.z = (float)(undefined4)uStack_118;
			(__this_02.leftKeep).value.Item2.w = (float)uStack_118._4_4_;
			(__this_02.leftKeep).value.Item2.x = (float)(undefined4)uStack_120;
			(__this_02.leftKeep).value.Item2.y = (float)uStack_120._4_4_;
			if (pWVar50 == null) break;
			uVar73 = uStack_120;
			pUVar43 = UnityEngine_Component.get_transform(pWVar50);
			uVar80 = (undefined4)(uVar73 >> 0x20);
			if (pUVar43 == null) break;
			UVar94 = UnityEngine_Transform.get_localPosition(pUVar43);
			uVar78 = CONCAT44(fVar65,UVar94.z);
			uVar29 = CONCAT44(uVar80,UVar94.y);
			if (__this_02.right == null) break;
			uVar68 = uVar29;
			uVar79 = uVar78;
			pUVar43 = UnityEngine_Component.get_transform(__this_02.right);
			uVar83 = (undefined4)((ulong)uVar79 >> 0x20);
			uVar80 = (undefined4)((ulong)uVar68 >> 0x20);
			if (pUVar43 == null) break;
			UVar95 = UnityEngine_Transform.get_localRotation(pUVar43);
			uStack_150 = 0;
			fStack_148 = 0.0;
			uStack_144._0_1_ = false;
			uStack_144._1_1_ = false;
			uStack_144._2_2_ = 0;
			uStack_138 = 0;
			fStack_140 = 0.0;
			fStack_13c = 0.0;
			FUN_03cbd5c0(UVar94.x,uVar29,uVar78,UVar95.x,CONCAT44(uVar80,UVar95.y),CONCAT44(uVar83,UVar95.z),CONCAT44(uVar74,UVar95.w),&uStack_150, Method_System_ValueTuple<Vector3,_Quaternion>__ctor__);
			uStack_168 = 0;
			uStack_170 = 0;
			uStack_158 = 0;
			uStack_160 = 0;
			SStack_1a0.value.trigger = fStack_148;
			SStack_1a0.hasValue = (bool)(undefined1)uStack_150;
			SStack_1a0._1_3_ = uStack_150._1_3_;
			SStack_1a0.value.grip = (float)uStack_150._4_4_;
			SStack_1a0.value.stick.y = fStack_13c;
			uStack_188 = uStack_138;
			SStack_1a0.value.primary = uStack_144._0_1_;
			SStack_1a0.value.secondary = uStack_144._1_1_;
			SStack_1a0.value._10_2_ = uStack_144._2_2_;
			SStack_1a0.value.stick.x = fStack_140;
			pMVar32 = Method_System_Nullable<ValueTuple<Vector3,_Quaternion>>__ctor__;
			FUN_0384c34c(&uStack_170,&SStack_1a0);
			(__this_02.rightKeep).value.Item1.y = (float)(undefined4)uStack_168;
			(__this_02.rightKeep).value.Item1.z = (float)uStack_168._4_4_;
			(__this_02.rightKeep).hasValue = (bool)(undefined1)uStack_170;
			*(undefined3 *)&(__this_02.rightKeep).field_0x1 = uStack_170._1_3_;
			(__this_02.rightKeep).value.Item1.x = (float)uStack_170._4_4_;
			(__this_02.rightKeep).value.Item2.z = (float)(undefined4)uStack_158;
			(__this_02.rightKeep).value.Item2.w = (float)uStack_158._4_4_;
			(__this_02.rightKeep).value.Item2.x = (float)(undefined4)uStack_160;
			(__this_02.rightKeep).value.Item2.y = (float)uStack_160._4_4_;
			pUVar43 = Wardraft_Weapons_LocalPlayerHead.Get(0x0,__,pMVar32);
			ppUVar46 = &this._head_5__5;
			*ppUVar46 = pUVar43;
			func_0x026009b8(ppUVar46,pUVar43);
			if (__this_02.right == null) break;
			pWVar18 = this._net_5__2;
			pUVar43 = UnityEngine_Component.get_transform(__this_02.right);
			if (pUVar43 == null) break;
			UVar94 = UnityEngine_Transform.get_position(pUVar43);
			if ((__this_02.right == null) || (pUVar43 = UnityEngine_Component.get_transform(__this_02.right), pUVar43 == null)) break;
			UVar95 = UnityEngine_Transform.get_rotation(pUVar43);
			WStack_e0.reserve = 0;
			WStack_e0._44_4_ = 0;
			WStack_e0.grabWith = 0x0;
			WStack_e0.exactPose = true;
			WStack_e0._25_7_ = 0;
			WStack_e0.insertMag = 0x0;
			WStack_e0.holdStill = false;
			WStack_e0._1_3_ = 0;
			WStack_e0.tag = 0;
			WStack_e0.chambered = false;
			WStack_e0._17_3_ = 0;
			WStack_e0.rounds = -1;
			SStack_1a0.value.trigger = 0.0;
			SStack_1a0.value.primary = false;
			SStack_1a0.value.secondary = false;
			SStack_1a0.value._10_2_ = 0;
			SStack_1a0.hasValue = false;
			SStack_1a0._1_3_ = 0;
			SStack_1a0.value.grip = 0.0;
			uStack_188 = 1;
			uStack_184 = 0;
			SStack_1a0.value.stick.x = 0.0;
			SStack_1a0.value.stick.y = -NAN;
			uStack_178 = 0;
			uStack_180 = 0;
			if (pWVar18 == null) break;
			WStack_1d0.insertMag = 0x0;
			WStack_1d0.exactPose = true;
			WStack_1d0._25_7_ = 0;
			WStack_1d0.chambered = false;
			WStack_1d0._17_3_ = 0;
			WStack_1d0.rounds = -1;
			WStack_1d0.holdStill = false;
			WStack_1d0._1_3_ = 0;
			WStack_1d0.tag = 0;
			WStack_1d0.reserve = 0;
			WStack_1d0._44_4_ = 0;
			WStack_1d0.grabWith = 0x0;
			pWVar17 = Wardraft_Network_Items_ItemNetwork.Spawn(pWVar18,"Osprey50Mag",UVar94,UVar95,&WStack_1d0);
			ppWVar62 = &this._mag_5__6;
			*ppWVar62 = pWVar17;
			func_0x026009b8(ppWVar62,pWVar17);
			if (__this_02.right == null) break;
			pWVar18 = this._net_5__2;
			pUVar43 = UnityEngine_Component.get_transform(__this_02.right);
			if (pUVar43 == null) break;
			UVar94 = UnityEngine_Transform.get_position(pUVar43);
			if ((__this_02.right == null) || (pUVar43 = UnityEngine_Component.get_transform(__this_02.right), pUVar43 == null)) break;
			UVar95 = UnityEngine_Transform.get_rotation(pUVar43);
			WStack_e0.holdStill = false;
			WStack_e0._1_3_ = 0;
			WStack_e0.tag = 0;
			WStack_e0.chambered = false;
			WStack_e0._17_3_ = 0;
			WStack_e0.rounds = 0;
			WStack_e0.reserve = 0;
			WStack_e0._44_4_ = 0;
			WStack_e0.grabWith = 0x0;
			WStack_e0.exactPose = true;
			WStack_e0._25_7_ = 0;
			WStack_e0.insertMag = *ppWVar62;
			func_0x026009b8((ulong)&WStack_e0 | 8);
			uVar29 = WStack_e0._16_8_;
			WStack_e0.chambered = true;
			auStack_200._8_4_ = SUB84(WStack_e0.insertMag,0);
			fStack_1f4 = (float)((ulong)WStack_e0.insertMag >> 0x20);
			auStack_200._0_4_ = WStack_e0._0_4_;
			auStack_200._4_4_ = WStack_e0.tag;
			bStack_1e8 = WStack_e0.exactPose;
			uStack_1e7 = WStack_e0._25_7_;
			fStack_1f0 = WStack_e0._16_4_;
			fStack_1ec = SUB84(uVar29,4);
			iStack_1d8 = WStack_e0.reserve;
			uStack_1d4 = WStack_e0._44_4_;
			pWStack_1e0 = WStack_e0.grabWith;
			if (pWVar18 == null) break;
			WStack_230.insertMag = WStack_e0.insertMag;
			WStack_230.holdStill = WStack_e0.holdStill;
			WStack_230._1_3_ = WStack_e0._1_3_;
			WStack_230.tag = WStack_e0.tag;
			WStack_230.rounds = (int)fStack_1ec;
			WStack_230._16_4_ = fStack_1f0;
			WStack_230.exactPose = WStack_e0.exactPose;
			WStack_230._25_7_ = WStack_e0._25_7_;
			WStack_230.reserve = WStack_e0.reserve;
			WStack_230._44_4_ = WStack_e0._44_4_;
			WStack_230.grabWith = WStack_e0.grabWith;
			pMVar32 = 0x0;
			pWVar17 = Wardraft_Network_Items_ItemNetwork.Spawn(pWVar18,"Osprey50",UVar94,UVar95,&WStack_230);
			ppWVar62 = &this._g_5__7;
			*ppWVar62 = pWVar17;
			func_0x026009b8(ppWVar62,pWVar17);
			pWVar37 = this.__8__1;
			pWVar17 = *ppWVar62;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar10 = UnityEngine_Object.op_Inequality(pWVar17,null);
			pWVar38 = 0x0;
			if (bVar10) {
				if ((*ppWVar62 == null) || (pWVar36 = (*ppWVar62)._Gun_k__BackingField, pWVar36 == null)) break;
				pWVar38 = pWVar36.gun;
			}
			if (pWVar37 == null) break;
			ppWVar55 = &pWVar37.gun;
			*ppWVar55 = pWVar38;
			func_0x026009b8(ppWVar55);
			if (this.__8__1 == null) break;
			pWVar38 = this.__8__1.gun;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar10 = UnityEngine_Object.op_Equality(pWVar38,null);
			if (bVar10) {
				pSVar31 = "Osprey50 spawn failed";
				Wardraft_Dev_ScopeStabilizeSelfTest.Check(__this_02,false,"Osprey50 spawn failed",pMVar32);
				pWVar30 = this._demo_5__3;
				goto code_r0x02af60c4;
			}
			if ((this.__8__1 == null) || (pWVar38 = this.__8__1.gun, pWVar38 == null)) break;
			ppWVar64 = &this._data_5__8;
			*ppWVar64 = pWVar38.data;
			func_0x026009b8(ppWVar64);
			pWVar37 = this.__8__1;
			if ((pWVar37 == null) || (pWVar37.gun == null)) break;
			pWVar37.recoil = pWVar37.gun.recoil;
			func_0x026009b8();
			if ((this.__8__1 == null) || (pWVar38 = this.__8__1.gun, pWVar38 == null)) break;
			pWVar20 =  UnityEngine_Component.GetComponentInChildren<object>(pWVar38,true,  Method_UnityEngine_Component_GetComponentInChildren<ScopeView>__);
			ppWVar60 = &this._scope_5__9;
			*ppWVar60 = pWVar20;
			func_0x026009b8(ppWVar60,pWVar20);
			if ((this.__8__1 == null) || (pWVar38 = this.__8__1.gun, pWVar38 == null)) break;
			pWVar21 =  UnityEngine_Component.GetComponentInChildren<object>(pWVar38,true,  Method_UnityEngine_Component_GetComponentInChildren<GunForegrip>__);
			ppWVar63 = &this._foregrip_5__10;
			*ppWVar63 = pWVar21;
			func_0x026009b8(ppWVar63,pWVar21);
			pSVar61 = __this_02.report;
			pSVar22 = func_0x02600adc(object___TypeInfo,6);
			if (this._data_5__8 == null) break;
			uStack_150 = CONCAT71(uStack_150._1_7_,this._data_5__8.scopeStabilize);
			pIVar23 = func_0x02600b74(bool_TypeInfo,&uStack_150);
			if (pSVar22 == null) break;
			if ((pIVar23 != null) && (lVar24 = func_0x02600b70(pIVar23,(((pSVar22.obj).klass)._1).element_class), lVar24 == 0)) goto code_r0x02af6a84;
			if ((int)pSVar22.Length == 0) goto code_r0x02af6a80;
			pSVar22[0] = pIVar23;
			func_0x026009b8(pSVar22.m_Items,pIVar23);
			if (*ppWVar64 == null) break;
			SStack_1a0._0_4_ = (*ppWVar64).scopeMinCutoff;
			pIVar23 = func_0x02600b74(float_TypeInfo,&SStack_1a0);
			if ((pIVar23 != null) && (lVar24 = func_0x02600b70(pIVar23,(((pSVar22.obj).klass)._1).element_class), lVar24 == 0)) goto code_r0x02af6a84;
			if ((uint)pSVar22.Length < 2) goto code_r0x02af6a80;
			pSVar22[1] = pIVar23;
			func_0x026009b8(pSVar22.m_Items + 1,pIVar23);
			if (*ppWVar64 == null) break;
			auStack_200._0_4_ = (*ppWVar64).scopeMinCutoffTwoHand;
			pIVar23 = func_0x02600b74(float_TypeInfo,auStack_200);
			if ((pIVar23 != null) && (lVar24 = func_0x02600b70(pIVar23,(((pSVar22.obj).klass)._1).element_class), lVar24 == 0)) goto code_r0x02af6a84;
			if ((uint)pSVar22.Length < 3) goto code_r0x02af6a80;
			pSVar22[2] = pIVar23;
			func_0x026009b8(pSVar22.m_Items + 2,pIVar23);
			if (*ppWVar64 == null) break;
			auStack_130._0_4_ = (*ppWVar64).scopeBeta;
			pIVar23 = func_0x02600b74(float_TypeInfo,auStack_130);
			if ((pIVar23 != null) && (lVar24 = func_0x02600b70(pIVar23,(((pSVar22.obj).klass)._1).element_class), lVar24 == 0)) goto code_r0x02af6a84;
			if ((uint)pSVar22.Length < 4) goto code_r0x02af6a80;
			pSVar22[3] = pIVar23;
			func_0x026009b8(pSVar22.m_Items + 3,pIVar23);
			if (*ppWVar64 == null) break;
			uStack_170 = CONCAT44(uStack_170._4_4_,(*ppWVar64).scopeDerivativeCutoff);
			pIVar23 = func_0x02600b74(float_TypeInfo,&uStack_170);
			if ((pIVar23 != null) && (lVar24 = func_0x02600b70(pIVar23,(((pSVar22.obj).klass)._1).element_class), lVar24 == 0)) goto code_r0x02af6a84;
			if ((uint)pSVar22.Length < 5) goto code_r0x02af6a80;
			pSVar22[4] = pIVar23;
			func_0x026009b8(pSVar22.m_Items + 4,pIVar23);
			if (*ppWVar64 == null) break;
			uStack_110 = CONCAT44(uStack_110._4_4_,(*ppWVar64).scopeMaxLagDegrees);
			pIVar23 = func_0x02600b74(float_TypeInfo,&uStack_110);
			if ((pIVar23 != null) && (lVar24 = func_0x02600b70(pIVar23,(((pSVar22.obj).klass)._1).element_class), lVar24 == 0)) goto code_r0x02af6a84;
			if ((uint)pSVar22.Length < 6) goto code_r0x02af6a80;
			pSVar22[5] = pIVar23;
			func_0x026009b8(pSVar22.m_Items + 5,pIVar23);
			pSVar31 = System_String.Format("values: stabilize {0}, min cutoff {1} Hz (1 hand) / {2} Hz (2 hands), beta {3}, d-cutoff {4} Hz, max lag {5} deg",pSVar22);
			if (pSVar61 == null) break;
			System_Text_StringBuilder.AppendLine(pSVar61,pSVar31);
			if (this.__8__1 == null) break;
			pWVar13 = this.__8__1.recoil;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar10 = UnityEngine_Object.op_Inequality(pWVar13,null);
			if (bVar10) {
				pWVar20 = *ppWVar60;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar10 = UnityEngine_Object.op_Inequality(pWVar20,null);
				if (bVar10) {
					pWVar21 = *ppWVar63;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar10 = UnityEngine_Object.op_Inequality(pWVar21,null);
					if (bVar10) {
						if ((this.__8__1 == null) || (pWVar13 = this.__8__1.recoil, pWVar13 == null)) break;
						pUVar43 = pWVar13.eyepiece;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar10 = UnityEngine_Object.op_Inequality(pUVar43,null);
						goto code_r0x02af5d98;
					}
				}
				bVar10 = false;
			}
			else {
				bVar10 = false;
			}
		code_r0x02af5d98:
			pSVar22 = func_0x02600adc(object___TypeInfo,5);
			if (this.__8__1 == null) break;
			pWVar13 = this.__8__1.recoil;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar11 = UnityEngine_Object.op_Inequality(pWVar13,null);
			SStack_1a0.hasValue = bVar11;
			pIVar23 = func_0x02600b74(bool_TypeInfo,&SStack_1a0);
			if (pSVar22 == null) break;
			if ((pIVar23 != null) && (lVar24 = func_0x02600b70(pIVar23,(((pSVar22.obj).klass)._1).element_class), lVar24 == 0)) goto code_r0x02af6a84;
			if ((int)pSVar22.Length == 0) goto code_r0x02af6a80;
			pSVar22[0] = pIVar23;
			func_0x026009b8(pSVar22.m_Items,pIVar23);
			bVar11 = UnityEngine_Object.op_Inequality(*ppWVar60,null);
			auStack_200[0] = bVar11;
			pIVar23 = func_0x02600b74(bool_TypeInfo,auStack_200);
			if ((pIVar23 != null) && (lVar24 = func_0x02600b70(pIVar23,(((pSVar22.obj).klass)._1).element_class), lVar24 == 0)) goto code_r0x02af6a84;
			if ((uint)pSVar22.Length < 2) goto code_r0x02af6a80;
			pSVar22[1] = pIVar23;
			func_0x026009b8(pSVar22.m_Items + 1,pIVar23);
			bVar11 = UnityEngine_Object.op_Inequality(*ppWVar63,null);
			auStack_130[0] = bVar11;
			pIVar23 = func_0x02600b74(bool_TypeInfo,auStack_130);
			if ((pIVar23 != null) && (lVar24 = func_0x02600b70(pIVar23,(((pSVar22.obj).klass)._1).element_class), lVar24 == 0)) goto code_r0x02af6a84;
			if ((uint)pSVar22.Length < 3) goto code_r0x02af6a80;
			pSVar22[2] = pIVar23;
			func_0x026009b8(pSVar22.m_Items + 2,pIVar23);
			bVar11 = UnityEngine_Object.op_Inequality(*ppWVar63,null);
			pSVar31 = "Osprey has GunRecoil {0}, ScopeView {1}, support grip (GunForegrip) {2} '{3}' steers aim {4}";
			pSVar25 = "-";
			if (bVar11) {
				if (*ppWVar63 == null) break;
				pSVar25 = UnityEngine_Object.get_name(*ppWVar63);
			}
			if ((pSVar25 != null) && (lVar24 = func_0x02600b70(pSVar25,(((pSVar22.obj).klass)._1).element_class), lVar24 == 0)) goto code_r0x02af6a84;
			if ((uint)pSVar22.Length < 4) goto code_r0x02af6a80;
			pSVar22[3] = pSVar25;
			func_0x026009b8(pSVar22.m_Items + 3,pSVar25);
			pWVar21 = *ppWVar63;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar11 = UnityEngine_Object.op_Inequality(pWVar21,null);
			if (bVar11) {
				if (*ppWVar63 == null) break;
				uVar33 = (*ppWVar63).steersAim;
			}
			else {
				uVar33 = 0;
			}
			SStack_1a0.hasValue = (bool)uVar33;
			pIVar23 = func_0x02600b74(bool_TypeInfo,&SStack_1a0);
			if ((pIVar23 != null) && (lVar24 = func_0x02600b70(pIVar23,(((pSVar22.obj).klass)._1).element_class), lVar24 == 0)) goto code_r0x02af6a84;
			if ((uint)pSVar22.Length < 5) goto code_r0x02af6a80;
			pSVar22[4] = pIVar23;
			func_0x026009b8(pSVar22.m_Items + 4,pIVar23);
			pSVar31 = System_String.Format(pSVar31,pSVar22);
			if (__this_02 == null) break;
			Wardraft_Dev_ScopeStabilizeSelfTest.Check(__this_02,bVar10,pSVar31,pMVar32);
			if (this.__8__1 == null) break;
			pWVar13 = this.__8__1.recoil;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar10 = UnityEngine_Object.op_Equality(pWVar13,null);
			if (!bVar10) {
				pWVar20 = *ppWVar60;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar10 = UnityEngine_Object.op_Equality(pWVar20,null);
				if (!bVar10) {
					pWVar21 = *ppWVar63;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar10 = UnityEngine_Object.op_Equality(pWVar21,null);
					if (!bVar10) {
						pUVar43 = *ppUVar46;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar10 = UnityEngine_Object.op_Inequality(pUVar43,null);
						if (bVar10) {
							if (*ppUVar46 == null) break;
							UVar94 = UnityEngine_Transform.get_forward(*ppUVar46);
							fVar70 = UVar94.z;
							fVar88 = UVar94.y;
							fVar65 = UVar94.x;
							pUVar39 = UnityEngine_Vector3_TypeInfo.static_fields;
							fVar91 = (pUVar39.upVector).x;
							fVar89 = (pUVar39.upVector).y;
							fVar85 = (pUVar39.upVector).z;
							fVar86 = fVar85 * fVar85 + fVar91 * fVar91 + fVar89 * fVar89;
							if (UnityEngine_Mathf.Epsilon <= fVar86) {
								fVar90 = fVar70 * fVar85 + fVar65 * fVar91 + fVar88 * fVar89;
								fVar65 = fVar65 - (fVar91 * fVar90) / fVar86;
								fVar88 = fVar88 - (fVar89 * fVar90) / fVar86;
								fVar70 = fVar70 - (fVar85 * fVar90) / fVar86;
							}
							UStack_f0.y = fVar88;
							UStack_f0.x = fVar65;
							UStack_f0.z = fVar70;
							if ((System_Math_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							fVar85 = SQRT(fVar70 * fVar70 + fVar65 * fVar65 + fVar88 * fVar88);
							if (fVar85 <= 1e-05) {
								pUVar39 = UnityEngine_Vector3_TypeInfo.static_fields;
								fVar65 = (pUVar39.zeroVector).x;
								fVar88 = (pUVar39.zeroVector).y;
								fVar70 = (pUVar39.zeroVector).z;
							}
							else {
								fVar65 = fVar65 / fVar85;
								fVar88 = fVar88 / fVar85;
								fVar70 = fVar70 / fVar85;
							}
						}
						else {
							pUVar39 = UnityEngine_Vector3_TypeInfo.static_fields;
							fVar65 = (pUVar39.forwardVector).x;
							fVar88 = (pUVar39.forwardVector).y;
							fVar70 = (pUVar39.forwardVector).z;
						}
						(this._fwd_5__11).x = fVar65;
						(this._fwd_5__11).y = fVar88;
						(this._fwd_5__11).z = fVar70;
						if (fVar65 * fVar65 + fVar88 * fVar88 + fVar70 * fVar70 < 0.5) {
							pUVar39 = UnityEngine_Vector3_TypeInfo.static_fields;
							fVar65 = (pUVar39.forwardVector).y;
							fVar70 = (pUVar39.forwardVector).z;
							(this._fwd_5__11).x = (pUVar39.forwardVector).x;
							(this._fwd_5__11).y = fVar65;
							(this._fwd_5__11).z = fVar70;
						}
						pUVar43 = *ppUVar46;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar10 = UnityEngine_Object.op_Inequality(pUVar43,null);
						if (bVar10) {
							pUVar43 = *ppUVar46;
						}
						else {
							if (__this_02.right == null) break;
							pUVar43 = UnityEngine_Component.get_transform(__this_02.right);
						}
						if (pUVar43 == null) break;
						UVar93 = UnityEngine_Transform.get_position(pUVar43);
						UVar94 = this._fwd_5__11;
						pWVar15 = Wardraft_Dev_ScopeStabilizeSelfTest_TypeInfo;
						if ((Wardraft_Dev_ScopeStabilizeSelfTest_TypeInfo._2).cctor_finished == 0) {
							pWVar15 = func_0x02600b6c();
						}
						UVar94 = Wardraft_Dev_ScopeStabilizeSelfTest.ClearDirection(UVar93,UVar94,pWVar15);
						pWVar17 = this._g_5__7;
						(this._fwd_5__11).x = UVar94.x;
						(this._fwd_5__11).y = UVar94.y;
						(this._fwd_5__11).z = UVar94.z;
						if ((pWVar17 == null) || (__this_02.right == null)) break;
						Wardraft_Interaction_HandGrabber.ForceGrab(__this_02.right, pWVar17._Grabbable_k__BackingField);
						pWVar50 = __this_02.right;
						SStack_1a0.hasValue = false;
						SStack_1a0._1_3_ = 0;
						SStack_1a0.value.grip = 0.0;
						SStack_1a0.value.trigger = 0.0;
						SStack_1a0.value.primary = false;
						SStack_1a0.value.secondary = false;
						SStack_1a0.value._10_2_ = 0;
						SStack_1a0.value.stick.x = 0.0;
						SStack_1a0.value.stick.y = 0.0;
						auStack_200._0_4_ = 1.0;
						fStack_1f4 = 0.0;
						fStack_1f0 = 0.0;
						auStack_200._4_4_ = 0.0;
						auStack_200._8_4_ = 0.0;
						System_Nullable<HandGrabber_SimulatedInput>.ctor(&SStack_1a0,auStack_200,  Method_System_Nullable<HandGrabber_SimulatedInput>__ctor__);
						if (pWVar50 == null) break;
						UVar9.y = SStack_1a0.value.stick.y;
						UVar9.x = SStack_1a0.value.stick.x;
						(pWVar50._Simulated_k__BackingField).value.stick = UVar9;
						(pWVar50._Simulated_k__BackingField).value.trigger = SStack_1a0.value.trigger;
						(pWVar50._Simulated_k__BackingField).value.primary = (bool)SStack_1a0.value.primary;
						(pWVar50._Simulated_k__BackingField).value.secondary = (bool)SStack_1a0.value.secondary;
						*(short *)&(pWVar50._Simulated_k__BackingField).value.field_0xa = SStack_1a0.value._10_2_;
						(pWVar50._Simulated_k__BackingField).hasValue = SStack_1a0.hasValue;
						*(undefined3 *)&(pWVar50._Simulated_k__BackingField).field_0x1 = SStack_1a0._1_3_;
						(pWVar50._Simulated_k__BackingField).value.grip = SStack_1a0.value.grip;
						pWVar50 = __this_02.left;
						auStack_200._0_4_ = 0.0;
						auStack_200._4_4_ = 0.0;
						auStack_200._8_4_ = 0.0;
						fStack_1f4 = 0.0;
						fStack_1f0 = 0.0;
						fStack_1ec = 0.0;
						auStack_130._0_4_ = 0.0;
						auStack_130._4_4_ = 0.0;
						auStack_130[8] = false;
						auStack_130[9] = false;
						auStack_130._10_2_ = 0;
						auStack_130._12_4_ = 0.0;
						uStack_120 = uStack_120 & 0xffffffff00000000;
						System_Nullable<HandGrabber_SimulatedInput>.ctor(auStack_200, auStack_130,  Method_System_Nullable<HandGrabber_SimulatedInput>__ctor__);
						if (pWVar50 == null) break;
						UVar3.y = fStack_1ec;
						UVar3.x = fStack_1f0;
						(pWVar50._Simulated_k__BackingField).value.stick = UVar3;
						(pWVar50._Simulated_k__BackingField).value.trigger = (float)auStack_200._8_4_;
						(pWVar50._Simulated_k__BackingField).value.primary = (bool)SUB41(fStack_1f4,0);
						(pWVar50._Simulated_k__BackingField).value.secondary = (bool)(char)((uint)fStack_1f4 >> 8);
						*(short *)&(pWVar50._Simulated_k__BackingField).value.field_0xa = (short)((uint)fStack_1f4 >> 0x10);
						(pWVar50._Simulated_k__BackingField).hasValue = (bool)(char)auStack_200._0_4_;
						*(int3 *)&(pWVar50._Simulated_k__BackingField).field_0x1 = SUB43(auStack_200._0_4_,1);
						(pWVar50._Simulated_k__BackingField).value.grip = (float)auStack_200._4_4_;
						this.__2__current = 0x0;
						func_0x026009b8(&this.__2__current,0);
						iVar34 = 4;
						goto code_r0x02af5d68;
					}
				}
			}
			if (this._net_5__2 == null) break;
			pSVar31 = 0x0;
			Wardraft_Network_Items_ItemNetwork.Despawn(this._net_5__2,this._g_5__7);
			pWVar30 = this._demo_5__3;
			goto code_r0x02af60c4;
		case 4:
			this.__2__current = 0x0;
			this.__1__state = -1;
			func_0x026009b8(&this.__2__current,0);
			iVar34 = 5;
			goto code_r0x02af6480;
		case 5:
			this.__2__current = 0x0;
			this.__1__state = -1;
			func_0x026009b8(&this.__2__current,0);
			iVar34 = 6;
			goto code_r0x02af6480;
		case 6:
			this.__1__state = -1;
			pUVar43 = this._head_5__5;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar10 = UnityEngine_Object.op_Inequality(pUVar43,null);
			if (bVar10) {
				pUVar43 = this._head_5__5;
			}
			else {
				if ((__this_02 == null) || (__this_02.right == null)) break;
				pUVar43 = UnityEngine_Component.get_transform(__this_02.right);
			}
			if (pUVar43 != null) {
				UVar94 = UnityEngine_Transform.get_position(pUVar43);
				fVar91 = (this._fwd_5__11).x;
				fVar85 = (this._fwd_5__11).y;
				fVar89 = (this._fwd_5__11).z;
				fVar65 = fVar89;
				fVar70 = fVar91;
				fVar88 = fVar85;
				if (cRam0000000005e09137 == '\0') {
					func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
					cRam0000000005e09137 = '\x01';
					fVar70 = (this._fwd_5__11).x;
					fVar88 = (this._fwd_5__11).y;
					fVar65 = (this._fwd_5__11).z;
				}
				if ((this.__8__1 != null) && (pWVar38 = this.__8__1.gun, pWVar38 != null)) {
					pUVar39 = UnityEngine_Vector3_TypeInfo.static_fields;
					fVar90 = (pUVar39.upVector).x;
					fVar92 = (pUVar39.upVector).y;
					fVar86 = (pUVar39.upVector).z;
					Wardraft_Weapons_Gun.GetAimRay(pWVar38,&UStack_f0,&UStack_b0);
					if ((__this_02 != null) && (__this_02.right != null)) {
						pUVar43 = UnityEngine_Component.get_transform(__this_02.right);
						fromDirection.z = UStack_b0.z;
						fromDirection.x = UStack_b0.x;
						fromDirection.y = UStack_b0.y;
						UVar95 = UnityEngine_Quaternion.FromToRotation(fromDirection,this._fwd_5__11);
						fVar81 = UVar95.w;
						fVar76 = UVar95.z;
						fVar71 = UVar95.y;
						fVar66 = UVar95.x;
						if ((__this_02.right != null) && (__this_01 = UnityEngine_Component.get_transform(__this_02.right), __this_01 != null)) {
							UVar95 = UnityEngine_Transform.get_rotation(__this_01);
							fVar82 = UVar95.w;
							fVar77 = UVar95.z;
							fVar72 = UVar95.y;
							fVar67 = UVar95.x;
							if (pUVar43 != null) {
								UVar95.w = ((fVar81 * fVar82 - fVar66 * fVar67) - fVar71 * fVar72) - fVar76 * fVar77;
								UVar95.z = (fVar66 * fVar72 + fVar81 * fVar77 + fVar76 * fVar82) - fVar71 * fVar67;
								UVar95.y = (fVar76 * fVar67 + fVar81 * fVar72 + fVar71 * fVar82) - fVar66 * fVar77;
								UVar95.x = (fVar71 * fVar77 + fVar81 * fVar67 + fVar66 * fVar82) - fVar76 * fVar72;
								UnityEngine_Transform.set_rotation(pUVar43,UVar95);
								if ((__this_02.right != null) && (pUVar43 = UnityEngine_Component.get_transform(__this_02.right), pUVar43 != null)) {
									value.x = (UVar94.x + fVar91 * 0.35 + (fVar92 * fVar65 - fVar86 * fVar88) * 0.18) - fVar90 * 0.15;
									value.y = (UVar94.y + fVar85 * 0.35 + (fVar86 * fVar70 - fVar90 * fVar65) * 0.18) - fVar92 * 0.15;
									value.z = (UVar94.z + fVar89 * 0.35 + (fVar90 * fVar88 - fVar92 * fVar70) * 0.18) - fVar86 * 0.15;
									UnityEngine_Transform.set_position(pUVar43,value);
									this.__2__current = 0x0;
									func_0x026009b8(&this.__2__current,0);
									iVar34 = 7;
									goto code_r0x02af6480;
								}
							}
						}
					}
				}
			}
			break;
		case 7:
			this.__1__state = -1;
			if (((__this_02 != null) && (__this_02.right != null)) && (pUVar43 = UnityEngine_Component.get_transform(__this_02.right), pUVar43 != null)) {
				UVar94 = UnityEngine_Transform.get_position(pUVar43);
				pWVar50 = __this_02.right;
				(__this_02.rightBasePos).x = UVar94.x;
				(__this_02.rightBasePos).y = UVar94.y;
				(__this_02.rightBasePos).z = UVar94.z;
				if ((pWVar50 != null) && (pUVar43 = UnityEngine_Component.get_transform(pWVar50), pUVar43 != null)) {
					UVar95 = UnityEngine_Transform.get_rotation(pUVar43);
					(__this_02.rightBaseRot).x = UVar95.x;
					(__this_02.rightBaseRot).y = UVar95.y;
					(__this_02.rightBaseRot).z = UVar95.z;
					(__this_02.rightBaseRot).w = UVar95.w;
					if ((this.__8__1 != null) && (pWVar38 = this.__8__1.gun, pWVar38 != null)) {
						Wardraft_Weapons_Gun.GetAimRay(pWVar38,&UStack_f0,&UStack_b0);
						if (__this_02.right != null) {
							pWVar37 = this.__8__1;
							pUVar43 = UnityEngine_Component.get_transform(__this_02.right);
							if (pUVar43 != null) {
								UVar95 = UnityEngine_Transform.get_rotation(pUVar43);
								UVar95 = UnityEngine_Quaternion.Inverse(UVar95);
								UVar94.z = UStack_b0.z;
								UVar94.x = UStack_b0.x;
								UVar94.y = UStack_b0.y;
								UVar94 = UnityEngine_Quaternion.op_Multiply(UVar95,UVar94);
								if (pWVar37 != null) {
									(pWVar37.aimInHand).x = UVar94.x;
									(pWVar37.aimInHand).y = UVar94.y;
									(pWVar37.aimInHand).z = UVar94.z;
									if (__this_02.right != null) {
										pWVar37 = this.__8__1;
										pUVar43 = UnityEngine_Component.get_transform(__this_02.right);
										if (pUVar43 != null) {
											UVar95 = UnityEngine_Transform.get_rotation(pUVar43);
											UVar95 = UnityEngine_Quaternion.Inverse(UVar95);
											fVar85 = UVar95.w;
											fVar88 = UVar95.z;
											fVar70 = UVar95.y;
											fVar65 = UVar95.x;
											if (((this.__8__1 != null) && (pWVar38 = this.__8__1.gun, pWVar38 != null)) && (pUVar43 = UnityEngine_Component.get_transform(pWVar38), pUVar43 != null)) {
												UVar95 = UnityEngine_Transform.get_rotation(pUVar43);
												fVar90 = UVar95.w;
												fVar86 = UVar95.z;
												fVar91 = UVar95.y;
												fVar89 = UVar95.x;
												if (pWVar37 != null) {
													(pWVar37.gunInHand).x = (fVar70 * fVar86 + fVar85 * fVar89 + fVar65 * fVar90) - fVar88 * fVar91;
													(pWVar37.gunInHand).y = (fVar88 * fVar89 + fVar85 * fVar91 + fVar70 * fVar90) - fVar65 * fVar86;
													(pWVar37.gunInHand).z = (fVar65 * fVar91 + fVar85 * fVar86 + fVar88 * fVar90) - fVar70 * fVar89;
													(pWVar37.gunInHand).w = ((fVar85 * fVar90 - fVar65 * fVar89) - fVar70 * fVar91) - fVar88 * fVar86;
													pUVar12 =  func_0x02600c80(UnityEngine_GameObject_TypeInfo);
													UnityEngine_GameObject.ctor(pUVar12,"__ScopeTestEye");
													ppUVar47 = &this._eyeGo_5__12;
													*ppUVar47 = pUVar12;
													func_0x026009b8(ppUVar47,pUVar12);
													if (*ppUVar47 != null) {
														pWVar37 = this.__8__1;
														pUVar43 = UnityEngine_GameObject.get_transform(*ppUVar47);
														if (pWVar37 != null) {
															ppUVar46 = &pWVar37.eye;
															*ppUVar46 = pUVar43;
															func_0x026009b8(ppUVar46,pUVar43);
															pUVar12 =  func_0x02600c80(UnityEngine_GameObject_TypeInfo);
															UnityEngine_GameObject.ctor(pUVar12,"__ScopeTestEyeFar");
															if (pUVar12 != null) {
																pUVar43 = UnityEngine_GameObject.get_transform(pUVar12);
																ppUVar46 = &this._far_5__13;
																*ppUVar46 = pUVar43;
																func_0x026009b8(ppUVar46,pUVar43);
																pUVar43 = *ppUVar46;
																uVar84 = (__this_02.rightBasePos).x;
																uVar87 = (__this_02.rightBasePos).y;
																fVar65 = (__this_02.rightBasePos).z;
																if (pUVar43 != null) {
																	uVar29 = NEON_fmov(0xc0400000,4);
																	pUVar39 = UnityEngine_Vector3_TypeInfo.static_fields;
																	uVar69 = (pUVar39.upVector).x;
																	uVar75 = (pUVar39.upVector).y;
																	UVar93.z = fVar65 + (pUVar39.upVector).z * -3.0;
																	UVar93.x = (float)uVar84 + (float)uVar69 * (float)uVar29;
																	UVar93.y = (float)uVar87 + (float)uVar75 * (float)((ulong)uVar29 >> 0x20);
																	UnityEngine_Transform.set_position(pUVar43,UVar93);
																	pUVar43 = this._far_5__13;
																	forward.x = -(this._fwd_5__11).x;
																	forward.y = -(this._fwd_5__11).y;
																	forward.z = -(this._fwd_5__11).z;
																	UVar95 = UnityEngine_Quaternion.LookRotation(forward);
																	if (pUVar43 != null) {
																		UnityEngine_Transform.set_rotation(pUVar43,UVar95);
																		if (this.__8__1 != null) {
																			Wardraft_Dev_ScopeStabilizeSelfTest_<>c__DisplayClass38_0.<Test>g__EyeAtScope_0(this.__8__1,method_00);
																			pUVar12 = UnityEngine_Component.get_gameObject(__this_02);
																			if (pUVar12 != null) {
																				pWVar53 =  UnityEngine_GameObject.AddComponent<object>(pUVar12,

																										Method_UnityEngine_GameObject_AddComponent<ScopeStabilizeSelfTest_Driver>__);
																				ppWVar56 = &this._driver_5__14;
																				*ppWVar56 = pWVar53;
																				func_0x026009b8(ppWVar56,pWVar53);
																				pWVar53 = *ppWVar56;
																				pSVar19 =  func_0x02600c80(System_Action_TypeInfo);
																				System_Action.ctor(pSVar19,__this_02, (longlong) Method_Wardraft_Dev_ScopeStabilizeSelfTest_DriveHands__);
																				if (pWVar53 != null) {
																					ppSVar57 = &pWVar53.step;
																					*ppSVar57 = pSVar19;
																					func_0x026009b8(ppSVar57,pSVar19);
																					fVar65 = UnityEngine_Time.get_time();
																					__this_02.t0 = fVar65;
																					__this_02.twoHands = false;
																					__this_02.tremorScale = 1.0;
																					__this_02.flickRate = 0.0;
																					pWVar37 = this.__8__1;
																					pUVar12 = UnityEngine_Component.get_gameObject(__this_02);
																					if ((pUVar12 != null) && (pWVar16 =  UnityEngine_GameObject.AddComponent<object>(pUVar12,

																										Method_UnityEngine_GameObject_AddComponent<ScopeStabilizeSelfTest_Late>__), pWVar37 != null)) {
																						ppWVar58 = &pWVar37.late;
																						*ppWVar58 = pWVar16;
																						func_0x026009b8(ppWVar58,pWVar16);
																						pWVar37 = this.__8__1;
																						pSVar48 =  func_0x02600c80(System_Collections_Generic_List<Vector3>_TypeInfo);
																						System_Collections_Generic_List<Vector3>.ctor(pSVar48,

																										Method_System_Collections_Generic_List<Vector3>__ctor__);
																						if (pWVar37 != null) {
																							ppSVar59 = &pWVar37.dirs;
																							*ppSVar59 = pSVar48;
																							func_0x026009b8(ppSVar59,pSVar48);
																							pWVar37 = this.__8__1;
																							if (pWVar37 != null) {
																								pWVar37.maxRigid = 0.0;
																								pWVar37.frames = 0;
																								pWVar37.stabFrames = 0;
																								pWVar37.rigidCheckOn = false;
																								if (__this_02.report != null) {
																									pMVar32 = 0x0;
																									System_Text_StringBuilder.AppendLine(__this_02.report,"-- A) crosshair jitter, tremor path");
																									pUVar43 = *ppUVar46;
																									if ((Wardraft_Weapons_ScopeView_TypeInfo._2). cctor_finished == 0) {
																										func_0x02600b6c();
																									}
																									ppUVar46 = &Wardraft_Weapons_ScopeView_TypeInfo. static_fields.TestEye;
																									*ppUVar46 = pUVar43;
																									func_0x026009b8(ppUVar46,pUVar43);
																									if (this.__8__1 != null) {
																										pSVar14 = Wardraft_Dev_ScopeStabilizeSelfTest_<>c__DisplayClass38_0.<Test>g__Sample_2(this.__8__1,2.5,true,pMVar32);
																										this.__2__current = pSVar14;
																										func_0x026009b8(&this.__2__current,pSVar14);
																										this.__1__state = 8;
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
			if (this.__8__1 == null) break;
			pSVar48 = this.__8__1.dirs;
			if ((Wardraft_Dev_ScopeStabilizeSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				method = extraout_x1_00;
			}
			WVar96 = Wardraft_Dev_ScopeStabilizeSelfTest.Measure(pSVar48,method);
			pWVar37 = this.__8__1;
			this._oneOff_5__15 = WVar96;
			if (pWVar37 == null) break;
			if (pWVar37.stabFrames == 0) {
				if (this._scope_5__9 == null) break;
				if (this._scope_5__9._AtEye_k__BackingField != false) goto code_r0x02af4328;
				bVar10 = pWVar37.maxRigid < 0.05;
			}
			else {
		code_r0x02af4328:
				bVar10 = false;
			}
			pSVar22 = func_0x02600adc(object___TypeInfo,5);
			if (this.__8__1 == null) break;
			SStack_1a0._0_4_ = this.__8__1.stabFrames;
			pIVar23 = func_0x02600b74(int_TypeInfo,&SStack_1a0);
			if (pSVar22 == null) break;
			if ((pIVar23 != null) && (lVar24 = func_0x02600b70(pIVar23,(((pSVar22.obj).klass)._1).element_class), lVar24 == 0))
			{
		code_r0x02af6a84:
				uVar29 = func_0x02600cac();
				FUN_02600b5c(uVar29,0);
			}
			if ((int)pSVar22.Length != 0) {
				pSVar22[0] = pIVar23;
				func_0x026009b8(pSVar22.m_Items,pIVar23);
				if (this.__8__1 != null) {
					auStack_200._0_4_ = this.__8__1.frames;
					pIVar23 = func_0x02600b74(int_TypeInfo,auStack_200);
					if ((pIVar23 != null) && (lVar24 = func_0x02600b70(pIVar23,(((pSVar22.obj).klass)._1).element_class), lVar24 == 0)) goto code_r0x02af6a84;
					if ((uint)pSVar22.Length < 2) goto code_r0x02af6a80;
					pSVar22[1] = pIVar23;
					func_0x026009b8(pSVar22.m_Items + 1,pIVar23);
					if (this._scope_5__9 != null) {
						uStack_170 = CONCAT71(uStack_170._1_7_,this._scope_5__9._AtEye_k__BackingField);
						pIVar23 = func_0x02600b74(bool_TypeInfo,&uStack_170);
						if ((pIVar23 != null) && (lVar24 = func_0x02600b70(pIVar23,(((pSVar22.obj).klass)._1).element_class), lVar24 == 0)) goto code_r0x02af6a84;
						if ((uint)pSVar22.Length < 3) goto code_r0x02af6a80;
						pSVar22[2] = pIVar23;
						func_0x026009b8(pSVar22.m_Items + 2,pIVar23);
						if (this._scope_5__9 != null) {
							uStack_110 = CONCAT71(uStack_110._1_7_,this._scope_5__9._Active_k__BackingField);
							pIVar23 = func_0x02600b74(bool_TypeInfo,&uStack_110);
							if ((pIVar23 != null) && (lVar24 = func_0x02600b70(pIVar23,(((pSVar22.obj).klass)._1).element_class), lVar24 == 0)) goto code_r0x02af6a84;
							if ((uint)pSVar22.Length < 4) goto code_r0x02af6a80;
							pSVar22[3] = pIVar23;
							func_0x026009b8(pSVar22.m_Items + 3,pIVar23);
							if (this.__8__1 != null) {
								auStack_130._0_4_ = this.__8__1.maxRigid;
								pIVar23 = func_0x02600b74(float_TypeInfo,auStack_130);
								if ((pIVar23 != null) && (lVar24 = func_0x02600b70(pIVar23,(((pSVar22.obj).klass)._1).element_class), lVar24 == 0)) goto code_r0x02af6a84;
								if ((uint)pSVar22.Length < 5) goto code_r0x02af6a80;
								pSVar22[4] = pIVar23;
								func_0x026009b8(pSVar22.m_Items + 4,pIVar23);
								pSVar31 = System_String.Format("1 hand, NOT scoped: no smoothing (stabilized frames {0}/{1}, eye at the scope {2} (picture shown {3}), gun drift in the hand {4:F3} deg)",pSVar22);
								if (__this_02 != null) {
									Wardraft_Dev_ScopeStabilizeSelfTest.Check(__this_02,bVar10,pSVar31,in_x3);
									if (this.__8__1 != null) {
										pUVar43 = this.__8__1.eye;
										if ((Wardraft_Weapons_ScopeView_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										ppUVar46 = &Wardraft_Weapons_ScopeView.TestEye;
										*ppUVar46 = pUVar43;
										func_0x026009b8(ppUVar46,pUVar43);
										if (this.__8__1 != null) {
											pSVar14 = Wardraft_Dev_ScopeStabilizeSelfTest_<>c__DisplayClass38_0.<Test>g__Sample_2(this.__8__1,2.5,false,pSVar31);
											this.__2__current = pSVar14;
											func_0x026009b8(&this.__2__current,pSVar14);
											iVar34 = 9;
		code_r0x02af5d68:
											this.__1__state = iVar34;
											return true;
										}
									}
								}
							}
						}
					}
				}
				break;
			}
			goto code_r0x02af6a80;
		case 9:
			this.__1__state = -1;
			if (this.__8__1 != null) {
				pSVar48 = this.__8__1.dirs;
				if ((Wardraft_Dev_ScopeStabilizeSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					method = extraout_x1_01;
				}
				WVar96 = Wardraft_Dev_ScopeStabilizeSelfTest.Measure(pSVar48,method);
				pWVar37 = this.__8__1;
				this._oneOn_5__16 = WVar96;
				if (pWVar37 != null) {
					fVar65 = (float)pWVar37.stabFrames;
					bVar10 = false;
					if ((fVar65 == (float)pWVar37.frames) && (0 < (int)fVar65)) {
						if (this._scope_5__9 == null) break;
						bVar10 = this._scope_5__9._AtEye_k__BackingField != false;
					}
					auStack_130._0_4_ = fVar65;
					pIVar23 = func_0x02600b74(int_TypeInfo,auStack_130);
					if (this.__8__1 != null) {
						uStack_170 = CONCAT44(uStack_170._4_4_,this.__8__1.frames);
						pIVar26 = func_0x02600b74(int_TypeInfo,&uStack_170);
						if (this._scope_5__9 != null) {
							uStack_150 = CONCAT71(uStack_150._1_7_,this._scope_5__9._AtEye_k__BackingField);
							pIVar27 = func_0x02600b74(bool_TypeInfo,&uStack_150);
							pSVar31 = System_String.Format("1 hand, scoped: stabilizer on via the real scope ({0}/{1} frames, eye at the scope {2})",pIVar23,pIVar26,pIVar27);
							if (__this_02 != null) {
								Wardraft_Dev_ScopeStabilizeSelfTest.Check(__this_02,bVar10,pSVar31,pIVar27);
								pSVar61 = __this_02.report;
								WVar96 = this._oneOff_5__15;
								pWVar15 = Wardraft_Dev_ScopeStabilizeSelfTest_TypeInfo;
								if ((Wardraft_Dev_ScopeStabilizeSelfTest_TypeInfo._2).cctor_finished == 0) {
									pWVar15 = func_0x02600b6c();
								}
								pSVar31 = Wardraft_Dev_ScopeStabilizeSelfTest.Fmt(WVar96,pWVar15);
								pSVar31 = System_String.Concat("     1 hand  WITHOUT: ",pSVar31);
								if (pSVar61 != null) {
									pSVar61 = System_Text_StringBuilder.AppendLine(pSVar61,pSVar31);
									pSVar49 = __this_02.report;
									pSVar31 = Wardraft_Dev_ScopeStabilizeSelfTest.Fmt(this._oneOn_5__16,pSVar61);
									fVar65 = (this._oneOff_5__15).rms;
									if (fVar65 <= 1e-06) {
										fVar65 = 1e-06;
									}
									uStack_110 = CONCAT44(uStack_110._4_4_,((this._oneOn_5__16).rms * 100.0) / fVar65);
									pIVar23 = func_0x02600b74(float_TypeInfo,&uStack_110);
									pMVar32 = 0x0;
									pSVar31 = System_String.Format("     1 hand  WITH   : {0}  = {1:F0}% of raw",pSVar31,pIVar23);
									if (pSVar49 != null) {
										System_Text_StringBuilder.AppendLine(pSVar49,pSVar31);
										Wardraft_Dev_ScopeStabilizeSelfTest.Check(__this_02, (this._oneOn_5__16).rms <= (this._oneOff_5__15).rms * 0.5, "1 hand: scoped jitter at most 50% of raw",pMVar32);
										if ((this._foregrip_5__10 != null) && (pUVar43 = UnityEngine_Component.get_transform(this._foregrip_5__10), pUVar43 != null)) {
											UVar94 = UnityEngine_Transform.get_position(pUVar43);
											if ((this._foregrip_5__10 != null) && (pUVar43 = UnityEngine_Component.get_transform(this._foregrip_5__10), pUVar43 != null)) {
												UVar93 = UnityEngine_Transform.get_forward(pUVar43);
												(__this_02.leftBasePos).x = UVar94.x + UVar93.x * 0.11;
												(__this_02.leftBasePos).y = UVar94.y + UVar93.y * 0.11;
												(__this_02.leftBasePos).z = UVar94.z + UVar93.z * 0.11;
												if (((this.__8__1 != null) && (pWVar38 = this.__8__1.gun, pWVar38 != null)) && (pUVar43 = UnityEngine_Component.get_transform(pWVar38), pUVar43 != null)) {
													UVar94 = UnityEngine_Transform.get_forward(pUVar43);
													if (((this.__8__1 != null) && (pWVar38 = this.__8__1.gun, pWVar38 != null)) && (pUVar43 = UnityEngine_Component.get_transform(pWVar38), pUVar43 != null)) {
														UVar93 = UnityEngine_Transform.get_up(pUVar43);
														UVar95 = UnityEngine_Quaternion.LookRotation(UVar94,UVar93);
														pWVar50 = __this_02.left;
														(__this_02.leftBaseRot).x = UVar95.x;
														(__this_02.leftBaseRot).y = UVar95.y;
														(__this_02.leftBaseRot).z = UVar95.z;
														(__this_02.leftBaseRot).w = UVar95.w;
														if ((pWVar50 != null) && (pUVar43 = UnityEngine_Component.get_transform(pWVar50), pUVar43 != null)) {
															UnityEngine_Transform.SetPositionAndRotation(pUVar43,__this_02.leftBasePos,__this_02.leftBaseRot);
															pWVar50 = __this_02.left;
															SStack_1a0.hasValue = false;
															SStack_1a0._1_3_ = 0;
															SStack_1a0.value.grip = 0.0;
															SStack_1a0.value.trigger = 0.0;
															SStack_1a0.value.primary = false;
															SStack_1a0.value.secondary = false;
															SStack_1a0.value._10_2_ = 0;
															SStack_1a0.value.stick.x = 0.0;
															SStack_1a0.value.stick.y = 0.0;
															fStack_1f4 = 0.0;
															fStack_1f0 = 0.0;
															auStack_200._0_4_ = 1.0;
															auStack_200._4_4_ = 0.0;
															auStack_200._8_4_ = 0.0;
															System_Nullable<HandGrabber_SimulatedInput>.ctor(&SStack_1a0,  auStack_200,  Method_System_Nullable<HandGrabber_SimulatedInput>__ctor__);
															if (pWVar50 != null) {
																UVar4.y = SStack_1a0.value.stick.y;
																UVar4.x = SStack_1a0.value.stick.x;
																(pWVar50._Simulated_k__BackingField).value.stick = UVar4;
																(pWVar50._Simulated_k__BackingField).value.trigger = SStack_1a0.value.trigger;
																(pWVar50._Simulated_k__BackingField).value.primary = (bool)SStack_1a0.value.primary;
																(pWVar50._Simulated_k__BackingField).value.secondary = (bool)SStack_1a0.value.secondary;
																*(short *)&(pWVar50._Simulated_k__BackingField).value.field_0xa = SStack_1a0.value._10_2_;
																(pWVar50._Simulated_k__BackingField).hasValue = SStack_1a0.hasValue;
																*(undefined3 *)&(pWVar50._Simulated_k__BackingField).field_0x1 = SStack_1a0._1_3_;
																(pWVar50._Simulated_k__BackingField).value.grip = SStack_1a0.value.grip;
																if (__this_02.left != null) {
																	Wardraft_Interaction_HandGrabber.ForceGrab(__this_02.left,  this._foregrip_5__10);
																	__this_02.twoHands = true;
																	this.__2__current = 0x0;
																	func_0x026009b8(&this.__2__current,0);
																	this.__1__state = 10;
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
			break;
		case 10:
			this.__1__state = -1;
			if (this._foregrip_5__10 != null) {
				bVar10 = Wardraft_Weapons_GunForegrip.get_IsHeld(this._foregrip_5__10);
				if (bVar10) {
					if ((this.__8__1 == null) || (pWVar13 = this.__8__1.recoil, pWVar13 == null)) break;
					bVar10 = Wardraft_Weapons_GunRecoil.get_IsTwoHanded(pWVar13);
				}
				else {
					bVar10 = false;
				}
				if (this._foregrip_5__10 != null) {
					pSVar31 = UnityEngine_Object.get_name(this._foregrip_5__10);
					if ((this.__8__1 != null) && (pWVar13 = this.__8__1.recoil, pWVar13 != null)) {
						bVar11 = Wardraft_Weapons_GunRecoil.get_IsTwoHanded(pWVar13);
						SStack_1a0.hasValue = bVar11;
						pIVar23 = func_0x02600b74(bool_TypeInfo,&SStack_1a0);
						pMVar32 = 0x0;
						pSVar31 = System_String.Format("support hand on '{0}': two-handed {1}",pSVar31,pIVar23);
						if (__this_02 != null) {
							Wardraft_Dev_ScopeStabilizeSelfTest.Check(__this_02,bVar10,pSVar31,pMVar32);
							pUVar43 = this._far_5__13;
							if ((Wardraft_Weapons_ScopeView_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							ppUVar46 = &Wardraft_Weapons_ScopeView.TestEye;
							*ppUVar46 = pUVar43;
							func_0x026009b8(ppUVar46,pUVar43);
							if (this.__8__1 != null) {
								pSVar14 = Wardraft_Dev_ScopeStabilizeSelfTest_<>c__DisplayClass38_0.<Test>g__Sample_2(this.__8__1,2.5,false,pSVar31);
								this.__2__current = pSVar14;
								func_0x026009b8(&this.__2__current,pSVar14);
								iVar34 = 0xb;
								goto code_r0x02af6480;
							}
						}
					}
				}
			}
			break;
		case 0xb:
			this.__1__state = -1;
			if (this.__8__1 != null) {
				pSVar48 = this.__8__1.dirs;
				if ((Wardraft_Dev_ScopeStabilizeSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					method = extraout_x1_02;
				}
				WVar96 = Wardraft_Dev_ScopeStabilizeSelfTest.Measure(pSVar48,method);
				this._twoOff_5__17 = WVar96;
				if (this.__8__1 != null) {
					iVar34 = this.__8__1.stabFrames;
					SStack_1a0._0_4_ = iVar34;
					pIVar23 = func_0x02600b74(int_TypeInfo,&SStack_1a0);
					if (this.__8__1 != null) {
						auStack_200._0_4_ = this.__8__1.frames;
						pIVar26 = func_0x02600b74(int_TypeInfo,auStack_200);
						pMVar32 = 0x0;
						pSVar31 = System_String.Format("2 hands, NOT scoped: no smoothing ({0}/{1} frames)",pIVar23,pIVar26);
						if (__this_02 != null) {
							Wardraft_Dev_ScopeStabilizeSelfTest.Check(__this_02,iVar34 == 0,pSVar31,pMVar32);
							if (this.__8__1 != null) {
								Wardraft_Dev_ScopeStabilizeSelfTest_<>c__DisplayClass38_0.<Test>g__EyeAtScope_0(this.__8__1,method_01);
								if (this.__8__1 != null) {
									pUVar43 = this.__8__1.eye;
									if ((Wardraft_Weapons_ScopeView_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									ppUVar46 = &Wardraft_Weapons_ScopeView.TestEye;
									*ppUVar46 = pUVar43;
									func_0x026009b8(ppUVar46,pUVar43);
									if (this.__8__1 != null) {
										pSVar14 = Wardraft_Dev_ScopeStabilizeSelfTest_<>c__DisplayClass38_0.<Test>g__Sample_2(this.__8__1,2.5,false,pSVar31);
										this.__2__current = pSVar14;
										func_0x026009b8(&this.__2__current,pSVar14);
										iVar34 = 0xc;
										goto code_r0x02af6480;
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
			if (this.__8__1 == null) break;
			pSVar48 = this.__8__1.dirs;
			if ((Wardraft_Dev_ScopeStabilizeSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				method = extraout_x1_03;
			}
			WVar96 = Wardraft_Dev_ScopeStabilizeSelfTest.Measure(pSVar48,method);
			fVar65 = WVar96.rms;
			pWVar37 = this.__8__1;
			if (pWVar37 == null) break;
			iVar34 = pWVar37.frames;
			iVar1 = pWVar37.stabFrames;
			SStack_1a0._0_4_ = iVar1;
			pIVar23 = func_0x02600b74(int_TypeInfo,&SStack_1a0);
			if (this.__8__1 == null) break;
			auStack_200._0_4_ = this.__8__1.frames;
			pIVar26 = func_0x02600b74(int_TypeInfo,auStack_200);
			pMVar32 = 0x0;
			pSVar31 = System_String.Format("2 hands, scoped: stabilizer on ({0}/{1} frames)",pIVar23,pIVar26);
			if (__this_02 == null) break;
			Wardraft_Dev_ScopeStabilizeSelfTest.Check(__this_02,iVar1 == iVar34 && 0 < iVar34,pSVar31,pMVar32);
			pSVar61 = __this_02.report;
			s = this._twoOff_5__17;
			pWVar15 = Wardraft_Dev_ScopeStabilizeSelfTest_TypeInfo;
			if ((Wardraft_Dev_ScopeStabilizeSelfTest_TypeInfo._2).cctor_finished == 0) {
				pWVar15 = func_0x02600b6c();
			}
			pSVar31 = Wardraft_Dev_ScopeStabilizeSelfTest.Fmt(s,pWVar15);
			fVar70 = (this._oneOff_5__15).rms;
			fVar88 = 1e-06;
			if (fVar70 <= 1e-06) {
				fVar70 = fVar88;
			}
			auStack_130._0_4_ = ((this._twoOff_5__17).rms * 100.0) / fVar70;
			pIVar23 = func_0x02600b74(float_TypeInfo,auStack_130);
			pSVar31 = System_String.Format("     2 hands WITHOUT: {0}  (the support hand alone = {1:F0}% of 1-hand raw)",pSVar31,pIVar23);
			if (pSVar61 == null) break;
			pSVar61 = System_Text_StringBuilder.AppendLine(pSVar61,pSVar31);
			pSVar49 = __this_02.report;
			pSVar31 = Wardraft_Dev_ScopeStabilizeSelfTest.Fmt(WVar96,pSVar61);
			fVar70 = (this._twoOff_5__17).rms;
			if (fVar70 <= 1e-06) {
				fVar70 = fVar88;
			}
			uStack_170 = CONCAT44(uStack_170._4_4_,(fVar65 * 100.0) / fVar70);
			pIVar23 = func_0x02600b74(float_TypeInfo,&uStack_170);
			fVar70 = (this._oneOff_5__15).rms;
			if (fVar70 <= 1e-06) {
				fVar70 = fVar88;
			}
			uStack_110 = CONCAT44(uStack_110._4_4_,(fVar65 * 100.0) / fVar70);
			pIVar26 = func_0x02600b74(float_TypeInfo,&uStack_110);
			pSVar31 = System_String.Format("     2 hands WITH   : {0}  = {1:F0}% of 2-hand raw, {2:F0}% of 1-hand raw",pSVar31,pIVar23,pIVar26);
			if (pSVar49 == null) break;
			System_Text_StringBuilder.AppendLine(pSVar49,pSVar31);
			Wardraft_Dev_ScopeStabilizeSelfTest.Check(__this_02,(this._twoOff_5__17).rms < (this._oneOff_5__15).rms, "2 hands steadier than 1 hand (raw)",pIVar26);
			if (fVar65 <= (this._oneOn_5__16).rms) {
				bVar10 = fVar65 <= (this._twoOff_5__17).rms * 0.6;
			}
			else {
				bVar10 = false;
			}
			Wardraft_Dev_ScopeStabilizeSelfTest.Check(__this_02,bVar10,"2 hands scoped: steadier than 1 hand scoped and at most 60% of 2-hand raw",pIVar26);
			pWVar50 = __this_02.left;
			SStack_1a0.hasValue = false;
			SStack_1a0._1_3_ = 0;
			SStack_1a0.value.grip = 0.0;
			SStack_1a0.value.trigger = 0.0;
			SStack_1a0.value.primary = false;
			SStack_1a0.value.secondary = false;
			SStack_1a0.value._10_2_ = 0;
			SStack_1a0.value.stick.x = 0.0;
			SStack_1a0.value.stick.y = 0.0;
			auStack_200._0_4_ = 0.0;
			auStack_200._4_4_ = 0.0;
			auStack_200._8_4_ = 0.0;
			fStack_1f4 = 0.0;
			fStack_1f0 = 0.0;
			System_Nullable<HandGrabber_SimulatedInput>.ctor(&SStack_1a0,auStack_200, Method_System_Nullable<HandGrabber_SimulatedInput>__ctor__);
			if (pWVar50 == null) break;
			UVar7.y = SStack_1a0.value.stick.y;
			UVar7.x = SStack_1a0.value.stick.x;
			(pWVar50._Simulated_k__BackingField).value.stick = UVar7;
			(pWVar50._Simulated_k__BackingField).value.trigger = SStack_1a0.value.trigger;
			(pWVar50._Simulated_k__BackingField).value.primary = (bool)SStack_1a0.value.primary;
			(pWVar50._Simulated_k__BackingField).value.secondary = (bool)SStack_1a0.value.secondary;
			*(short *)&(pWVar50._Simulated_k__BackingField).value.field_0xa = SStack_1a0.value._10_2_;
			(pWVar50._Simulated_k__BackingField).hasValue = SStack_1a0.hasValue;
			*(undefined3 *)&(pWVar50._Simulated_k__BackingField).field_0x1 = SStack_1a0._1_3_;
			(pWVar50._Simulated_k__BackingField).value.grip = SStack_1a0.value.grip;
			this.__2__current = 0x0;
			func_0x026009b8(&this.__2__current,0);
			iVar34 = 0xd;
			goto code_r0x02af5d68;
		case 0xd:
			this.__1__state = -1;
			if ((__this_02 == null) || (pWVar50 = __this_02.left, pWVar50 == null)) break;
			if (pWVar50._Held_k__BackingField != null) {
				Wardraft_Interaction_HandGrabber.DropHeld(pWVar50);
			}
			__this_02.twoHands = false;
			fVar65 = UnityEngine_Time.get_time();
			this._wait_5__18 = fVar65 + 0.5;
			goto code_r0x02af4d08;
		case 0xe:
			this.__1__state = -1;
		code_r0x02af4d08:
			fVar65 = UnityEngine_Time.get_time();
			if (this._wait_5__18 <= fVar65) {
				if ((__this_02 != null) && (__this_02.report != null)) {
					System_Text_StringBuilder.AppendLine(__this_02.report,"-- B) fast flick / slow pan (1 hand, stabilizer forced on, no tremor)");
					SStack_1a0._0_8_ = SStack_1a0._0_8_ & 0xffffffffffff0000;
					System_Nullable<bool>.ctor(&SStack_1a0,true, Method_System_Nullable<bool>__ctor__);
					uVar29 = SStack_1a0._0_8_;
					pSVar41 = &Wardraft_Weapons_GunRecoil.TestForceStabilize;
					pSVar41.hasValue = SStack_1a0.hasValue;
					pSVar41.value = (bool)SStack_1a0._1_1_;
					pUVar43 = this._far_5__13;
					SStack_1a0._0_8_ = uVar29;
					if ((Wardraft_Weapons_ScopeView_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					ppUVar46 = &Wardraft_Weapons_ScopeView.TestEye;
					*ppUVar46 = pUVar43;
					func_0x026009b8(ppUVar46,pUVar43);
					pSVar42 = func_0x02600adc(float___TypeInfo,2);
					if (pSVar42 != null) {
						iVar34 = (int)pSVar42.Length;
						if ((iVar34 == 0) || (pSVar42[0] = 180.0, iVar34 == 1)) {
		code_r0x02af6a80:
							ThrowIndexOutOfRangeException();
						}
						pSVar42[1] = 20.0;
						this.__7__wrap19 = pSVar42;
						func_0x026009b8(&this.__7__wrap19);
						uVar35 = 0;
						this.__7__wrap20 = 0;
						while( true ) {
							ppSVar28 = &this.__7__wrap19;
							pSVar42 = *ppSVar28;
							if (pSVar42 == null) break;
							uVar2 = (uint)pSVar42.Length;
							if ((int)uVar2 <= (int)uVar35) {
								*ppSVar28 = 0x0;
								func_0x026009b8(ppSVar28,0);
								pSVar41 = &Wardraft_Weapons_GunRecoil.TestForceStabilize;
								pSVar41.hasValue = false;
								pSVar41.value = false;
								if (__this_02.report != null) {
									System_Text_StringBuilder.AppendLine(__this_02.report,"-- C) real trigger pull, scoped + shaking");
									fVar65 = UnityEngine_Time.get_time();
									__this_02.t0 = fVar65;
									__this_02.tremorScale = 1.0;
									__this_02.flickRate = 0.0;
									this.__2__current = 0x0;
									func_0x026009b8(&this.__2__current,0);
									iVar34 = 0x11;
									goto code_r0x02af6480;
								}
								break;
							}
							if (uVar2 <= uVar35) goto code_r0x02af6a80;
							this._rate_5__22 = pSVar42[(int)uVar35];
							pWVar40 =  func_0x02600c80(Wardraft_Dev_ScopeStabilizeSelfTest_<>c__DisplayClass38_1_TypeInfo);
							System_Object.ctor(pWVar40);
							ppWVar54 = &this.__8__2;
							*ppWVar54 = pWVar40;
							func_0x026009b8(ppWVar54,pWVar40);
							if (*ppWVar54 == null) break;
							(*ppWVar54).CS___8__locals1 = this.__8__1;
							func_0x026009b8();
							__this_02.tremorScale = 0.0;
							__this_02.flickRate = 0.0;
							fVar65 = UnityEngine_Time.get_time();
							this._wait_5__18 = fVar65 + 0.4;
		code_r0x02af652c:
							fVar65 = UnityEngine_Time.get_time();
							if (fVar65 < this._wait_5__18) {
								this.__2__current = 0x0;
								func_0x026009b8(&this.__2__current,0);
								iVar34 = 0xf;
								goto code_r0x02af6480;
							}
							if (((__this_02 == null) || (__this_02.right == null)) || (pUVar43 = UnityEngine_Component.get_transform(__this_02.right), pUVar43 == null)) break;
							UVar95 = UnityEngine_Transform.get_rotation(pUVar43);
							(__this_02.rightBaseRot).x = UVar95.x;
							(__this_02.rightBaseRot).y = UVar95.y;
							(__this_02.rightBaseRot).z = UVar95.z;
							(__this_02.rightBaseRot).w = UVar95.w;
							fVar65 = UnityEngine_Time.get_time();
							__this_02.t0 = fVar65;
							fVar65 = this._rate_5__22;
							fVar70 = 0.3;
							__this_02.flickRate = fVar65;
							if (fVar65 <= 100.0) {
								fVar70 = 1.0;
							}
							__this_02.flickStart = 0.05;
							__this_02.flickDuration = fVar70;
							pWVar40 = this.__8__2;
							if (pWVar40 == null) break;
							pWVar40.maxLag = 0.0;
							pWVar40.settle = -1.0;
							pWVar40.endT = fVar70 + 0.05;
							if (pWVar40.CS___8__locals1 == null) break;
							pWVar16 = pWVar40.CS___8__locals1.late;
							pSVar19 = func_0x02600c80(System_Action_TypeInfo);
							System_Action.ctor(pSVar19,pWVar40, (longlong) Method_Wardraft_Dev_ScopeStabilizeSelfTest_<>c__DisplayClass38_1_<Test>b__5__);
							if (pWVar16 == null) break;
							ppSVar57 = &pWVar16.step;
							*ppSVar57 = pSVar19;
							func_0x026009b8(ppSVar57,pSVar19);
							fVar65 = UnityEngine_Time.get_time();
		code_r0x02af6618:
							ppWVar54 = &this.__8__2;
							pWVar40 = *ppWVar54;
							if (pWVar40 == null) break;
							if (fVar65 - __this_02.t0 < pWVar40.endT + 0.6) {
								this.__2__current = 0x0;
								func_0x026009b8(&this.__2__current,0);
								iVar34 = 0x10;
								goto code_r0x02af6480;
							}
							if ((pWVar40.CS___8__locals1 == null) || (pWVar16 = pWVar40.CS___8__locals1.late, pWVar16 == null)) break;
							ppSVar57 = &pWVar16.step;
							*ppSVar57 = 0x0;
							func_0x026009b8(ppSVar57,0);
							pSVar61 = __this_02.report;
							pSVar22 = func_0x02600adc(object___TypeInfo,4);
							SStack_1a0._0_4_ = this._rate_5__22;
							pIVar23 = func_0x02600b74(float_TypeInfo,&SStack_1a0);
							if (pSVar22 == null) break;
							if ((pIVar23 != null) && (lVar24 = func_0x02600b70(pIVar23,(((pSVar22.obj).klass)._1).element_class), lVar24 == 0)) goto code_r0x02af6a84;
							if ((int)pSVar22.Length == 0) goto code_r0x02af6a80;
							pSVar22[0] = pIVar23;
							func_0x026009b8(pSVar22.m_Items,pIVar23);
							if (*ppWVar54 == null) break;
							auStack_200._0_4_ = (*ppWVar54).maxLag;
							pIVar23 = func_0x02600b74(float_TypeInfo,auStack_200);
							if ((pIVar23 != null) && (lVar24 = func_0x02600b70(pIVar23,(((pSVar22.obj).klass)._1).element_class), lVar24 == 0)) goto code_r0x02af6a84;
							if ((uint)pSVar22.Length < 2) goto code_r0x02af6a80;
							pSVar22[1] = pIVar23;
							func_0x026009b8(pSVar22.m_Items + 1,pIVar23);
							if (*ppWVar54 == null) break;
							auStack_130._0_4_ = ((*ppWVar54).maxLag / this._rate_5__22) * 1000.0;
							pIVar23 = func_0x02600b74(float_TypeInfo,auStack_130);
							if ((pIVar23 != null) && (lVar24 = func_0x02600b70(pIVar23,(((pSVar22.obj).klass)._1).element_class), lVar24 == 0)) goto code_r0x02af6a84;
							if ((uint)pSVar22.Length < 3) goto code_r0x02af6a80;
							pSVar22[2] = pIVar23;
							func_0x026009b8(pSVar22.m_Items + 2,pIVar23);
							pSVar31 = "     {0:F0} deg/s: max lag while moving {1:F3} deg ({2:F1} ms behind the hand), settled < 0.05 deg {3} after stopping";
							if (*ppWVar54 == null) break;
							fVar65 = (*ppWVar54).settle;
							pSVar25 = "never";
							if (0.0 <= fVar65) {
								fStack_f4 = fVar65 * 1000.0;
								pSVar25 = System_Single.ToString(fStack_f4,&fStack_f4, "F0");
								pSVar25 = System_String.Concat(pSVar25," ms");
							}
							if ((pSVar25 != null) && (lVar24 = func_0x02600b70(pSVar25,(((pSVar22.obj).klass)._1).element_class), lVar24 == 0)) goto code_r0x02af6a84;
							if ((uint)pSVar22.Length < 4) goto code_r0x02af6a80;
							pSVar22[3] = pSVar25;
							func_0x026009b8(pSVar22.m_Items + 3,pSVar25);
							pSVar31 = System_String.Format(pSVar31,pSVar22);
							if (pSVar61 == null) break;
							System_Text_StringBuilder.AppendLine(pSVar61,pSVar31);
							pWVar40 = this.__8__2;
							if ((pWVar40 == null) || (this._data_5__8 == null)) break;
							fVar65 = *(float *)(&UNK_01156f70 /* constant table: float[] {0.35, 0.2, 0.35, 0.1} or int[] {1051931443, 1045220557, 1051931443, 1036831949} */ + (ulong)(100.0 < this._rate_5__22) * 4);
							if ((this._data_5__8.scopeMaxLagDegrees + 0.05 < pWVar40.maxLag) || (pWVar40.settle < 0.0)) {
								bVar10 = false;
							}
							else {
								bVar10 = pWVar40.settle <= fVar65;
							}
							SStack_1a0._0_4_ = this._rate_5__22;
							pIVar23 = func_0x02600b74(float_TypeInfo,&SStack_1a0);
							if (this._data_5__8 == null) break;
							auStack_200._0_4_ = this._data_5__8.scopeMaxLagDegrees + 0.05;
							pIVar26 = func_0x02600b74(float_TypeInfo,auStack_200);
							auStack_130._0_4_ = fVar65 * 1000.0;
							pIVar27 = func_0x02600b74(float_TypeInfo,auStack_130);
							pSVar31 = System_String.Format("{0:F0} deg/s follows (lag <= {1:F2} deg, settles within {2:F0} ms)",pIVar23,pIVar26,pIVar27);
							Wardraft_Dev_ScopeStabilizeSelfTest.Check(__this_02,bVar10,pSVar31,pIVar27);
							__this_02.flickRate = 0.0;
							if ((__this_02.right == null) || (pUVar43 = UnityEngine_Component.get_transform(__this_02.right), pUVar43 == null)) break;
							UVar94 = UnityEngine_Transform.get_position(pUVar43);
							pWVar50 = __this_02.right;
							(__this_02.rightBasePos).x = UVar94.x;
							(__this_02.rightBasePos).y = UVar94.y;
							(__this_02.rightBasePos).z = UVar94.z;
							if ((pWVar50 == null) || (pUVar43 = UnityEngine_Component.get_transform(pWVar50), pUVar43 == null)) break;
							UVar95 = UnityEngine_Transform.get_rotation(pUVar43);
							(__this_02.rightBaseRot).x = UVar95.x;
							(__this_02.rightBaseRot).y = UVar95.y;
							(__this_02.rightBaseRot).z = UVar95.z;
							(__this_02.rightBaseRot).w = UVar95.w;
							this.__8__2 = 0x0;
							func_0x026009b8(ppWVar54,0);
							uVar35 = this.__7__wrap20 + 1;
							this.__7__wrap20 = uVar35;
						}
					}
				}
				break;
			}
			this.__2__current = 0x0;
			func_0x026009b8(&this.__2__current,0);
			iVar34 = 0xe;
			goto code_r0x02af6480;
		case 0xf:
			this.__1__state = -1;
			goto code_r0x02af652c;
		case 0x10:
			this.__1__state = -1;
			fVar65 = UnityEngine_Time.get_time();
			if (__this_02 != null) goto code_r0x02af6618;
			break;
		case 0x11:
			this.__1__state = -1;
			if (this.__8__1 == null) break;
			Wardraft_Dev_ScopeStabilizeSelfTest_<>c__DisplayClass38_0.<Test>g__EyeAtScope_0(this.__8__1,method);
			if (this.__8__1 == null) break;
			pUVar43 = this.__8__1.eye;
			if ((Wardraft_Weapons_ScopeView_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			ppUVar46 = &Wardraft_Weapons_ScopeView.TestEye;
			*ppUVar46 = pUVar43;
			func_0x026009b8(ppUVar46,pUVar43);
			fVar65 = UnityEngine_Time.get_time();
			this._wait_5__18 = fVar65 + 0.6;
			goto code_r0x02af4dc4;
		case 0x12:
			this.__1__state = -1;
		code_r0x02af4dc4:
			fVar65 = UnityEngine_Time.get_time();
			if (this._wait_5__18 <= fVar65) {
				pWVar37 = this.__8__1;
				if (pWVar37 != null) {
					pUVar39 = UnityEngine_Vector3_TypeInfo.static_fields;
					fVar65 = (pUVar39.zeroVector).y;
					fVar70 = (pUVar39.zeroVector).z;
					(pWVar37.displayed).x = (pUVar39.zeroVector).x;
					(pWVar37.displayed).y = fVar65;
					(pWVar37.displayed).z = fVar70;
					pWVar37 = this.__8__1;
					if (pWVar37 != null) {
						pWVar16 = pWVar37.late;
						pSVar19 = func_0x02600c80(System_Action_TypeInfo);
						System_Action.ctor(pSVar19,pWVar37, (longlong) Method_Wardraft_Dev_ScopeStabilizeSelfTest_<>c__DisplayClass38_0_<Test>b__3__);
						if (pWVar16 != null) {
							ppSVar57 = &pWVar16.step;
							*ppSVar57 = pSVar19;
							func_0x026009b8(ppSVar57,pSVar19);
							pWVar37 = this.__8__1;
							if (pWVar37 != null) {
								uVar29 = NEON_fmov(0xbf800000,4);
								pWVar37.fired = false;
								pWVar37.wasStab = false;
								pWVar37.shotErr = (float)(int)uVar29;
								pWVar37.rawErr = (float)(int)((ulong)uVar29 >> 0x20);
								__this_00 =  func_0x02600c80(System_Action<ShotInfo>_TypeInfo);
								System_Action<ShotInfo>.ctor(__this_00,pWVar37, (longlong) Method_Wardraft_Dev_ScopeStabilizeSelfTest_<>c__DisplayClass38_0_<Test>b__4__,null);
								this._onFired_5__19 = __this_00;
								func_0x026009b8(&this._onFired_5__19,__this_00);
								if ((this.__8__1 != null) && (pWVar38 = this.__8__1.gun, pWVar38 != null)) {
									Wardraft_Weapons_Gun.add_Fired(pWVar38,this._onFired_5__19);
									this.__2__current = 0x0;
									func_0x026009b8(&this.__2__current,0);
									iVar34 = 0x13;
									goto code_r0x02af6480;
								}
							}
						}
					}
				}
				break;
			}
			this.__2__current = 0x0;
			func_0x026009b8(&this.__2__current,0);
			iVar34 = 0x12;
			goto code_r0x02af6480;
		case 0x13:
			this.__1__state = -1;
			this.__7__wrap20 = 0;
		code_r0x02af4e1c:
			if (this.__8__1 == null) break;
			if (this.__8__1.fired == false) {
				if (__this_02 != null) {
					pWVar50 = __this_02.right;
					SStack_1a0.hasValue = false;
					SStack_1a0._1_3_ = 0;
					SStack_1a0.value.grip = 0.0;
					SStack_1a0.value.trigger = 0.0;
					SStack_1a0.value.primary = false;
					SStack_1a0.value.secondary = false;
					SStack_1a0.value._10_2_ = 0;
					SStack_1a0.value.stick.x = 0.0;
					SStack_1a0.value.stick.y = 0.0;
					uVar29 = NEON_fmov(0x3f800000,4);
					auStack_200._0_4_ = (undefined4)uVar29;
					auStack_200._4_4_ = (undefined4)((ulong)uVar29 >> 0x20);
					auStack_200._8_4_ = 0.0;
					fStack_1f4 = 0.0;
					fStack_1f0 = 0.0;
					System_Nullable<HandGrabber_SimulatedInput>.ctor(&SStack_1a0,auStack_200, Method_System_Nullable<HandGrabber_SimulatedInput>__ctor__);
					if (pWVar50 != null) {
						UVar6.y = SStack_1a0.value.stick.y;
						UVar6.x = SStack_1a0.value.stick.x;
						(pWVar50._Simulated_k__BackingField).value.stick = UVar6;
						(pWVar50._Simulated_k__BackingField).value.trigger = SStack_1a0.value.trigger;
						(pWVar50._Simulated_k__BackingField).value.primary = (bool)SStack_1a0.value.primary;
						(pWVar50._Simulated_k__BackingField).value.secondary = (bool)SStack_1a0.value.secondary;
						*(short *)&(pWVar50._Simulated_k__BackingField).value.field_0xa = SStack_1a0.value._10_2_;
						(pWVar50._Simulated_k__BackingField).hasValue = SStack_1a0.hasValue;
						*(undefined3 *)&(pWVar50._Simulated_k__BackingField).field_0x1 = SStack_1a0._1_3_;
						(pWVar50._Simulated_k__BackingField).value.grip = SStack_1a0.value.grip;
						this.__2__current = 0x0;
						func_0x026009b8(&this.__2__current,0);
						iVar34 = 0x14;
						goto code_r0x02af6480;
					}
				}
				break;
			}
			goto code_r0x02af4e2c;
		case 0x14:
			this.__1__state = -1;
			iVar34 = this.__7__wrap20 + 1;
			this.__7__wrap20 = iVar34;
			if (iVar34 < 6) goto code_r0x02af4e1c;
		code_r0x02af4e2c:
			this.__2__current = 0x0;
			func_0x026009b8(&this.__2__current,0);
			iVar34 = 0x15;
			goto code_r0x02af6480;
		case 0x15:
			this.__1__state = -1;
			if ((this.__8__1 != null) && (pWVar16 = this.__8__1.late, pWVar16 != null)) {
				ppSVar57 = &pWVar16.step;
				*ppSVar57 = 0x0;
				func_0x026009b8(ppSVar57,0);
				if ((this.__8__1 != null) && ((pWVar38 = this.__8__1.gun, pWVar38 != 0x0 && (Wardraft_Weapons_Gun.remove_Fired(pWVar38,this._onFired_5__19), __this_02 != null)))) {
					pWVar50 = __this_02.right;
					SStack_1a0.hasValue = false;
					SStack_1a0._1_3_ = 0;
					SStack_1a0.value.grip = 0.0;
					SStack_1a0.value.trigger = 0.0;
					SStack_1a0.value.primary = false;
					SStack_1a0.value.secondary = false;
					SStack_1a0.value._10_2_ = 0;
					SStack_1a0.value.stick.x = 0.0;
					SStack_1a0.value.stick.y = 0.0;
					auStack_200._0_4_ = 1.0;
					fStack_1f4 = 0.0;
					fStack_1f0 = 0.0;
					auStack_200._4_4_ = 0.0;
					auStack_200._8_4_ = 0.0;
					System_Nullable<HandGrabber_SimulatedInput>.ctor(&SStack_1a0,auStack_200, Method_System_Nullable<HandGrabber_SimulatedInput>__ctor__);
					if (pWVar50 != null) {
						UVar5.y = SStack_1a0.value.stick.y;
						UVar5.x = SStack_1a0.value.stick.x;
						(pWVar50._Simulated_k__BackingField).value.stick = UVar5;
						(pWVar50._Simulated_k__BackingField).value.trigger = SStack_1a0.value.trigger;
						(pWVar50._Simulated_k__BackingField).value.primary = (bool)SStack_1a0.value.primary;
						(pWVar50._Simulated_k__BackingField).value.secondary = (bool)SStack_1a0.value.secondary;
						*(short *)&(pWVar50._Simulated_k__BackingField).value.field_0xa = SStack_1a0.value._10_2_;
						(pWVar50._Simulated_k__BackingField).hasValue = SStack_1a0.hasValue;
						*(undefined3 *)&(pWVar50._Simulated_k__BackingField).field_0x1 = SStack_1a0._1_3_;
						(pWVar50._Simulated_k__BackingField).value.grip = SStack_1a0.value.grip;
						pWVar37 = this.__8__1;
						if (pWVar37 != null) {
							if (((pWVar37.wasStab & pWVar37.fired) == 0) || (pWVar37.shotErr < 0.0)) {
								bVar10 = false;
							}
							else {
								bVar10 = pWVar37.shotErr < 0.01;
							}
							pSVar22 = func_0x02600adc(object___TypeInfo,4);
							if (this.__8__1 != null) {
								uStack_110 = CONCAT71(uStack_110._1_7_,this.__8__1.fired);
								pIVar23 = func_0x02600b74(bool_TypeInfo,&uStack_110);
								if (pSVar22 != null) {
									if ((pIVar23 != null) && (lVar24 = func_0x02600b70(pIVar23,(((pSVar22.obj).klass)._1).element_class), lVar24 == 0)) goto code_r0x02af6a84;
									if ((int)pSVar22.Length == 0) goto code_r0x02af6a80;
									pSVar22[0] = pIVar23;
									func_0x026009b8(pSVar22.m_Items,pIVar23);
									if (this.__8__1 != null) {
										uStack_150 = CONCAT71(uStack_150._1_7_,this.__8__1.wasStab);
										pIVar23 = func_0x02600b74(bool_TypeInfo,&uStack_150);
										if ((pIVar23 != null) && (lVar24 = func_0x02600b70(pIVar23,(((pSVar22.obj).klass)._1).element_class), lVar24 == 0)) goto code_r0x02af6a84;
										if ((uint)pSVar22.Length < 2) goto code_r0x02af6a80;
										pSVar22[1] = pIVar23;
										func_0x026009b8(pSVar22.m_Items + 1,pIVar23);
										if (this.__8__1 != null) {
											auStack_130._0_4_ = this.__8__1.shotErr;
											pIVar23 = func_0x02600b74(float_TypeInfo,auStack_130);
											if ((pIVar23 != null) && (lVar24 = func_0x02600b70(pIVar23,(((pSVar22.obj).klass)._1).element_class), lVar24 == 0)) goto code_r0x02af6a84;
											if ((uint)pSVar22.Length < 3) goto code_r0x02af6a80;
											pSVar22[2] = pIVar23;
											func_0x026009b8(pSVar22.m_Items + 2,pIVar23);
											if (this.__8__1 != null) {
												uStack_170 = CONCAT44(uStack_170._4_4_,this.__8__1.rawErr);
												pIVar23 = func_0x02600b74(float_TypeInfo,&uStack_170);
												if ((pIVar23 != null) && (lVar24 = func_0x02600b70(pIVar23,(((pSVar22.obj).klass)._1). element_class), lVar24 == 0)) goto code_r0x02af6a84;
												if ((uint)pSVar22.Length < 4) goto code_r0x02af6a80;
												pSVar22[3] = pIVar23;
												func_0x026009b8(pSVar22.m_Items + 3,pIVar23);
												pSVar31 = System_String.Format("shot fired {0} while stabilized {1}: shot = the crosshair the player saw ({2:F4} deg; the raw hand pointed {3:F3} deg away)",pSVar22);
												Wardraft_Dev_ScopeStabilizeSelfTest.Check(__this_02,bVar10,pSVar31,in_x3);
												if ((Wardraft_Weapons_ScopeView_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
												}
												ppUVar46 = &Wardraft_Weapons_ScopeView.TestEye;
												*ppUVar46 = 0x0;
												func_0x026009b8(ppUVar46,0);
												if (this._driver_5__14 != null) {
													ppSVar57 = &this._driver_5__14.step;
													*ppSVar57 = 0x0;
													func_0x026009b8(ppSVar57,0);
													pWVar53 = this._driver_5__14;
													if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
														func_0x02600b6c();
													}
													UnityEngine_Object.Destroy(pWVar53);
													if (this.__8__1 != null) {
														UnityEngine_Object.Destroy(this.__8__1.late);
														UnityEngine_Object.Destroy(this._eyeGo_5__12);
														if (this._far_5__13 != null) {
															obj =  UnityEngine_Component.get_gameObject(this._far_5__13);
															UnityEngine_Object.Destroy(obj);
															pWVar50 = __this_02.right;
															SStack_1a0.hasValue = false;
															SStack_1a0._1_3_ = 0;
															SStack_1a0.value.grip = 0.0;
															SStack_1a0.value.trigger = 0.0;
															SStack_1a0.value.primary = false;
															SStack_1a0.value.secondary = false;
															SStack_1a0.value._10_2_ = 0;
															SStack_1a0.value.stick.x = 0.0;
															SStack_1a0.value.stick.y = 0.0;
															auStack_200._0_4_ = 0.0;
															auStack_200._4_4_ = 0.0;
															auStack_200._8_4_ = 0.0;
															fStack_1f4 = 0.0;
															fStack_1f0 = 0.0;
															System_Nullable<HandGrabber_SimulatedInput>.ctor(&SStack_1a0,  auStack_200,  Method_System_Nullable<HandGrabber_SimulatedInput>__ctor__);
															if (pWVar50 != null) {
																UVar8.y = SStack_1a0.value.stick.y;
																UVar8.x = SStack_1a0.value.stick.x;
																(pWVar50._Simulated_k__BackingField).value.stick = UVar8;
																(pWVar50._Simulated_k__BackingField).value.trigger = SStack_1a0.value.trigger;
																(pWVar50._Simulated_k__BackingField).value.primary = (bool)SStack_1a0.value.primary;
																(pWVar50._Simulated_k__BackingField).value.secondary = (bool)SStack_1a0.value.secondary;
																*(short *)&(pWVar50._Simulated_k__BackingField).value.field_0xa = SStack_1a0.value._10_2_;
																(pWVar50._Simulated_k__BackingField).hasValue = SStack_1a0.hasValue;
																*(undefined3 *)&(pWVar50._Simulated_k__BackingField).field_0x1 = SStack_1a0._1_3_;
																(pWVar50._Simulated_k__BackingField).value.grip = SStack_1a0.value.grip;
																if (__this_02.right != null) {
																	Wardraft_Interaction_HandGrabber.DropHeld(__this_02.right);
																	this.__2__current = 0x0;
																	func_0x026009b8(&this.__2__current,0);
																	iVar34 = 0x16;
																	goto code_r0x02af5d68;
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
		case 0x16:
			this.__2__current = 0x0;
			this.__1__state = -1;
			func_0x026009b8(&this.__2__current,0);
			iVar34 = 0x17;
		code_r0x02af6480:
			this.__1__state = iVar34;
			return true;
		case 0x17:
			this.__1__state = -1;
			if (this._net_5__2 == null) break;
			Wardraft_Network_Items_ItemNetwork.Despawn(this._net_5__2,this._g_5__7);
			if ((this.__8__1 == null) || (pWVar38 = this.__8__1.gun, pWVar38 == null)) break;
			pWVar51 = pWVar38.magazineWell;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar10 = UnityEngine_Object.op_Inequality(pWVar51,null);
			if (bVar10) {
				if (((this.__8__1 == null) || (pWVar38 = this.__8__1.gun, pWVar38 == null)) || (pWVar51 = pWVar38.magazineWell, pWVar51 == null)) break;
				pWVar52 = pWVar51._Current_k__BackingField;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar10 = UnityEngine_Object.op_Inequality(pWVar52,null);
				if (!bVar10) goto code_r0x02af521c;
				if (((this.__8__1 == null) || (pWVar38 = this.__8__1.gun, pWVar38 == null)) || ((pWVar51 = pWVar38.magazineWell, pWVar51 == 0x0 || (pWVar52 = pWVar51._Current_k__BackingField, pWVar52 == null)))) break;
				pWVar17 =  UnityEngine_Component.GetComponent<object>(pWVar52,  Method_UnityEngine_Component_GetComponent<NetworkedGrabbable>__);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				pSVar31 = 0x0;
				bVar10 = UnityEngine_Object.op_Inequality(pWVar17,null);
				if (bVar10) {
					pWVar18 = this._net_5__2;
					if (pWVar18 == null) break;
					goto code_r0x02af5250;
				}
			}
			else {
		code_r0x02af521c:
				pWVar17 = this._mag_5__6;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar31 = 0x0;
				bVar10 = UnityEngine_Object.op_Inequality(pWVar17,null);
				if (bVar10) {
					pWVar18 = this._net_5__2;
					if (pWVar18 == null) break;
					pWVar17 = this._mag_5__6;
		code_r0x02af5250:
					pSVar31 = 0x0;
					Wardraft_Network_Items_ItemNetwork.Despawn(pWVar18,pWVar17);
				}
			}
			if (__this_02 != null) {
				pWVar30 = this._demo_5__3;
		code_r0x02af60c4:
				Wardraft_Dev_ScopeStabilizeSelfTest.Finish(__this_02,pWVar30,pSVar31);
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_ScopeStabilizeSelfTest_<Test>d__38_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: Wardraft.Dev
public class ScopeStabilizeSelfTest : MonoBehaviour // TypeDefIndex: 1424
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
	private HandGrabber left; // 0x30
	private HandGrabber right; // 0x38
	private Vector3 rightBasePos; // 0x40
	private Vector3 leftBasePos; // 0x4C
	private Quaternion rightBaseRot; // 0x58
	private Quaternion leftBaseRot; // 0x68
	private float t0; // 0x78
	private float tremorScale; // 0x7C
	private float flickRate; // 0x80
	private float flickStart; // 0x84
	private float flickDuration; // 0x88
	private bool twoHands; // 0x8C
	private Nullable<ValueTuple<Vector3, Quaternion>> leftKeep; // 0x90
	private Nullable<ValueTuple<Vector3, Quaternion>> rightKeep; // 0xB0

	// Properties
	public static string LastReport { get; set; }
	public static bool Running { get; set; }
	public static int Failures { get; set; }

	// Methods

	[CompilerGenerated]
	public static string get_LastReport()
	{
		if ((Wardraft_Dev_ScopeStabilizeSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_ScopeStabilizeSelfTest._LastReport_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_LastReport(string value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Dev_ScopeStabilizeSelfTest_StaticFields *pWVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_ScopeStabilizeSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_ScopeStabilizeSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_ScopeStabilizeSelfTest._LastReport_k__BackingField = value;
		pWVar4 = Wardraft_Dev_ScopeStabilizeSelfTest_TypeInfo.static_fields;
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
		if ((Wardraft_Dev_ScopeStabilizeSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_ScopeStabilizeSelfTest._Running_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Running(bool value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_ScopeStabilizeSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_ScopeStabilizeSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_ScopeStabilizeSelfTest._Running_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static int get_Failures()
	{
		if ((Wardraft_Dev_ScopeStabilizeSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_ScopeStabilizeSelfTest._Failures_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Failures(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_ScopeStabilizeSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_ScopeStabilizeSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_ScopeStabilizeSelfTest._Failures_k__BackingField = value;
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

		if ((Wardraft_Dev_ScopeStabilizeSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_00;
		}
		if ((Wardraft_Dev_ScopeStabilizeSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_02;
		}
		if (Wardraft_Dev_ScopeStabilizeSelfTest._Running_k__BackingField != false) {
			return;
		}
		pSVar1 = Wardraft_Dev_ScopeStabilizeSelfTest.Test(this,method);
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
		Wardraft_Dev_ScopeStabilizeSelfTest_StaticFields *pWVar6;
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
				if ((Wardraft_Dev_ScopeStabilizeSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_ScopeStabilizeSelfTest_TypeInfo);
				}
				if ((Wardraft_Dev_ScopeStabilizeSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Dev_ScopeStabilizeSelfTest._LastReport_k__BackingField = pSVar5;
				pWVar6 = Wardraft_Dev_ScopeStabilizeSelfTest_TypeInfo.static_fields;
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

	private static Quaternion TremorRot(float t, float scale)
	{
		func_0x05699af0(t * 45.867256);
		func_0x05699af0(t * 19.477875 + 1.1);
		func_0x05699af0(t * 57.17699 + 0.7);
		func_0x05699af0(t * 29.53097 + 2.3);
		func_0x05699af0(t * 51.52212 + 0.3);
		if (pcRam0000000005e1ab08 == (code *)0x0) {
			pcRam0000000005e1ab08 = (code *)func_0x026009d0(&UNK_0118a4f9 /* constant table: int[] {1953066581, 1735279993, 778399337, 1952544081} */);
		}
		(*pcRam0000000005e1ab08)(&stack0xffffffffffffffe0,&stack0xffffffffffffffd0);
		return (UnityEngine_Quaternion_o)ZEXT816(0);
	}

	private static Vector3 TremorPos(float t, float phase, float scale)
	{
		float fVar1;
		float fVar2;
		float fVar3;
		float fVar4;
		float fVar5;
		UnityEngine_Vector3_o UVar6;

		fVar1 = (float)func_0x05699af0(t * 51.52212 + phase);
		fVar2 = (float)func_0x05699af0(t * 33.300884 + phase + phase);
		fVar3 = (float)func_0x05699af0(t * 48.380527 + 1.3 + phase);
		fVar4 = (float)func_0x05699af0(t * 30.78761 + phase);
		fVar5 = (float)func_0x05699af0(t * 38.32743 + 0.4 + phase);
		UVar6.x = (fVar1 * 0.00035 + fVar2 * 0.0002) * scale;
		UVar6.y = (fVar4 * 0.0002 + fVar3 * 0.00035) * scale;
		UVar6.z = fVar5 * 0.0002 * scale;
		return UVar6;
	}

	private static Vector3 ClearDirection(Vector3 from, Vector3 preferred)
	{
		bool bVar1;
		System_Array_o *array;
		ulong uVar2;
		UnityEngine_Vector3_StaticFields *pUVar3;
		ulong uVar4;
		int iVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		UnityEngine_Quaternion_o UVar13;
		UnityEngine_Vector3_o UVar14;
		UnityEngine_Vector3_o origin;
		UnityEngine_Vector3_o axis;
		UnityEngine_RaycastHit_o UStack_b0;

		fVar8 = preferred.z;
		fVar12 = preferred.y;
		fVar11 = preferred.x;
		UStack_b0.m_UV.y = 0.0;
		UStack_b0.m_Collider = 0;
		UStack_b0.m_UV.x = 0.0;
		UStack_b0.m_Point.z = 0.0;
		UStack_b0.m_Normal.x = 0.0;
		UStack_b0.m_Point.x = 0.0;
		UStack_b0.m_Point.y = 0.0;
		UStack_b0.m_FaceID = 0;
		UStack_b0.m_Distance = 0.0;
		UStack_b0.m_Normal.y = 0.0;
		UStack_b0.m_Normal.z = 0.0;
		array = func_0x02600adc(float___TypeInfo,4);
		System_Runtime_CompilerServices_RuntimeHelpers.InitializeArray(array, _Field_<PrivateImplementationDetails>_1A493D3C1FF7ECB5936448815566E225B34E374A0717DF4D781C0BF0ACA09FBA);
		if (0 < (int)*(ulong *)(array + 0x18)) {
			uVar4 = 0;
			uVar2 = *(ulong *)(array + 0x18) & 0xffffffff;
			do {
				fVar6 = *(float *)(array + uVar4 * 4 + 0x20);
				iVar5 = 0;
				do {
					UVar13 = UnityEngine_Quaternion.AngleAxis((float)iVar5 * 30.0, UnityEngine_Vector3.upVector);
					UVar14 = UnityEngine_Quaternion.op_Multiply(UVar13,preferred);
					pUVar3 = UnityEngine_Vector3_TypeInfo.static_fields;
					fVar7 = (pUVar3.upVector).y;
					fVar9 = (pUVar3.upVector).z;
					fVar10 = (pUVar3.upVector).x;
					axis.x = UVar14.z * fVar7 - UVar14.y * fVar9;
					axis.y = UVar14.x * fVar9 - UVar14.z * fVar10;
					axis.z = UVar14.y * fVar10 - UVar14.x * fVar7;
					UVar13 = UnityEngine_Quaternion.AngleAxis(-fVar6,axis);
					UVar14 = UnityEngine_Quaternion.op_Multiply(UVar13,UVar14);
					fVar10 = UVar14.z;
					fVar9 = UVar14.y;
					fVar7 = UVar14.x;
					if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					origin.x = from.x + fVar7 * 0.05;
					origin.y = from.y + fVar9 * 0.05;
					origin.z = from.z + fVar10 * 0.05;
					bVar1 = UnityEngine_Physics.SphereCast(origin,0.6,UVar14,&UStack_b0,20.0,-0x6305,1);
					if (!bVar1) {
						if ((System_Math_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						fVar8 = SQRT(fVar10 * fVar10 + fVar7 * fVar7 + fVar9 * fVar9);
						if (fVar8 <= 1e-05) {
							pUVar3 = UnityEngine_Vector3_TypeInfo.static_fields;
							fVar11 = (pUVar3.zeroVector).x;
							fVar12 = (pUVar3.zeroVector).y;
							fVar8 = (pUVar3.zeroVector).z;
						}
						else {
							fVar11 = fVar7 / fVar8;
							fVar12 = fVar9 / fVar8;
							fVar8 = fVar10 / fVar8;
						}
						goto LAB_02af1740;
					}
					iVar5 = iVar5 + 1;
				} while (iVar5 != 0xc);
				uVar2 = (ulong)*(uint *)(array + 0x18);
				uVar4 = uVar4 + 1;
			} while ((long)uVar4 < (long)(int)*(uint *)(array + 0x18));
		}
		LAB_02af1740:
		UVar14.y = fVar12;
		UVar14.x = fVar11;
		UVar14.z = fVar8;
		return UVar14;
	}

	private static ScopeStabilizeSelfTest.Stats Measure(List<Vector3> dirs)
	{
		int iVar1;
		float fVar2;
		float fVar3;
		float fVar4;
		bool bVar5;
		MethodInfo *extraout_x1;
		UnityEngine_Vector3_StaticFields *pUVar6;
		float fVar7;
		float fVar8;
		double dVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		float fVar13;
		float fVar14;
		Wardraft_Dev_ScopeStabilizeSelfTest_Stats_o WVar15;
		System_Collections_Generic_List_Enumerator_T__o SStack_d0;
		undefined8 uStack_b8;
		undefined1 auStack_b0 [16];
		undefined8 uStack_a0;
		undefined8 uStack_98;

		auStack_b0._8_4_ = 0;
		auStack_b0._12_4_ = 0;
		auStack_b0._0_8_ = 0x0;
		uStack_98 = 0;
		uStack_a0 = 0x0;
		pUVar6 = UnityEngine_Vector3_TypeInfo.static_fields;
		fVar12 = (pUVar6.zeroVector).y;
		fVar11 = (pUVar6.zeroVector).z;
		fVar14 = (pUVar6.zeroVector).x;
		System_Collections_Generic_List<Vector3>.GetEnumerator(&SStack_d0,dirs, Method_System_Collections_Generic_List<Vector3>_GetEnumerator__);
		auStack_b0._8_4_ = SStack_d0._index;
		auStack_b0._12_4_ = SStack_d0._version;
		auStack_b0._0_8_ = SStack_d0._list;
		uStack_98 = uStack_b8;
		uStack_a0 = SStack_d0._current;
		while (bVar5 = System_Collections_Generic_List_Enumerator<Vector3>.MoveNext(auStack_b0,  Method_System_Collections_Generic_List_Enumerator<Vector3>_MoveNext__), bVar5) {
			fVar14 = fVar14 + (float)uStack_a0;
			fVar12 = fVar12 + uStack_a0._4_4_;
			fVar11 = fVar11 + (float)uStack_98;
		}
		System_Collections_Generic_List_Enumerator<Vector3>.Dispose(auStack_b0,  Method_System_Collections_Generic_List_Enumerator<Vector3>_Dispose__);
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		fVar7 = SQRT(fVar11 * fVar11 + fVar12 * fVar12 + fVar14 * fVar14);
		if (fVar7 <= 1e-05) {
			pUVar6 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar14 = (pUVar6.zeroVector).x;
			fVar12 = (pUVar6.zeroVector).y;
			fVar11 = (pUVar6.zeroVector).z;
		}
		else {
			fVar14 = fVar14 / fVar7;
			fVar12 = fVar12 / fVar7;
			fVar11 = fVar11 / fVar7;
		}
		System_Collections_Generic_List<Vector3>.GetEnumerator(&SStack_d0,dirs, Method_System_Collections_Generic_List<Vector3>_GetEnumerator__);
		auStack_b0._8_4_ = SStack_d0._index;
		auStack_b0._12_4_ = SStack_d0._version;
		auStack_b0._0_8_ = SStack_d0._list;
		uStack_98 = uStack_b8;
		uStack_a0 = SStack_d0._current;
		fVar13 = 0.0;
		fVar7 = 0.0;
		while (bVar5 = System_Collections_Generic_List_Enumerator<Vector3>.MoveNext(auStack_b0,  Method_System_Collections_Generic_List_Enumerator<Vector3>_MoveNext__), bVar5) {
			fVar2 = (float)uStack_a0;
			fVar3 = uStack_a0._4_4_;
			fVar4 = (float)uStack_98;
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar8 = SQRT((fVar11 * fVar11 + fVar14 * fVar14 + fVar12 * fVar12) * (fVar4 * fVar4 + fVar2 * fVar2 + fVar3 * fVar3));
			fVar10 = 0.0;
			if (1e-15 <= fVar8) {
				fVar8 = (fVar11 * fVar4 + fVar14 * fVar2 + fVar12 * fVar3) / fVar8;
				if (fVar8 < -1.0) {
					fVar8 = -1.0;
				}
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				dVar9 = (double)FUN_05699c10((double)fVar8);
				fVar10 = (float)dVar9 * 57.29578;
			}
			fVar13 = fVar13 + fVar10 * fVar10;
			if (fVar7 <= fVar10) {
				fVar7 = fVar10;
			}
		}
		System_Collections_Generic_List_Enumerator<Vector3>.Dispose(auStack_b0,  Method_System_Collections_Generic_List_Enumerator<Vector3>_Dispose__);
		iVar1 = dirs._size;
		if (iVar1 < 2) {
			iVar1 = 1;
		}
		WVar15.rms = SQRT(fVar13 / (float)iVar1);
		WVar15.peak = fVar7;
		return WVar15;
	}

	private static string Fmt(ScopeStabilizeSelfTest.Stats s)
	{
		System_Object_array *args;
		Il2CppObject *pIVar1;
		long lVar2;
		System_String_o *pSVar3;
		undefined8 uVar4;
		float fStack_48;
		float fStack_44;
		float fStack_38;
		float fStack_34;

		args = func_0x02600adc(object___TypeInfo,4);
		fStack_34 = s.rms;
		pIVar1 = func_0x02600b74(float_TypeInfo,&fStack_34);
		if ((pIVar1 != null) && (lVar2 = func_0x02600b70(pIVar1,(((args.obj).klass)._1).element_class), lVar2 == 0)) {
		LAB_02af1d60:
			uVar4 = func_0x02600cac();
			FUN_02600b5c(uVar4,0);
		}
		if ((int)args.Length != 0) {
			args[0] = pIVar1;
			func_0x026009b8(args.m_Items,pIVar1);
			fStack_38 = (float)func_0x05699b60(s.rms * 0.017453292);
			fStack_38 = fStack_38 * 10000.0;
			pIVar1 = func_0x02600b74(float_TypeInfo,&fStack_38);
			if ((pIVar1 != null) && (lVar2 = func_0x02600b70(pIVar1,(((args.obj).klass)._1).element_class), lVar2 == 0)) goto LAB_02af1d60;
			if (1 < (uint)args.Length) {
				args[1] = pIVar1;
				func_0x026009b8(args.m_Items + 1,pIVar1);
				fStack_44 = s.peak;
				pIVar1 = func_0x02600b74(float_TypeInfo,&fStack_44);
				if ((pIVar1 != null) && (lVar2 = func_0x02600b70(pIVar1,(((args.obj).klass)._1).element_class), lVar2 == 0)) goto LAB_02af1d60;
				if (2 < (uint)args.Length) {
					args[2] = pIVar1;
					func_0x026009b8(args.m_Items + 2,pIVar1);
					fStack_48 = (float)func_0x05699b60(s.peak * 0.017453292);
					fStack_48 = fStack_48 * 10000.0;
					pIVar1 = func_0x02600b74(float_TypeInfo,&fStack_48);
					if ((pIVar1 != null) && (lVar2 = func_0x02600b70(pIVar1,(((args.obj).klass)._1).element_class), lVar2 == 0)) goto LAB_02af1d60;
					if (3 < (uint)args.Length) {
						args[3] = pIVar1;
						func_0x026009b8(args.m_Items + 3,pIVar1);
						pSVar3 = System_String.Format("RMS {0:F3} deg ({1:F1} cm @100 m), peak {2:F3} deg ({3:F1} cm @100 m)",args);
						return pSVar3;
					}
				}
			}
		}
		ThrowIndexOutOfRangeException();
	}

	private float FlickAngle(float t)
	{
		float fVar1;
		float fVar2;

		fVar2 = 0.0;
		if (this.flickRate != 0.0) {
			fVar1 = t - this.flickStart;
			fVar2 = this.flickDuration;
			if (fVar1 <= this.flickDuration) {
				fVar2 = fVar1;
			}
			if (fVar1 < 0.0) {
				fVar2 = 0.0;
			}
			fVar2 = this.flickRate * fVar2;
		}
		return fVar2;
	}

	private void DriveHands()
	{
		bool bVar1;
		UnityEngine_Transform_o *pUVar2;
		Wardraft_Dev_ScopeStabilizeSelfTest_c *pWVar3;
		MethodInfo *method_00;
		Wardraft_Interaction_HandGrabber_o *x;
		float fVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		float fVar13;
		float fVar14;
		float fVar15;
		float fVar16;
		float fVar17;
		float fVar18;
		float fVar19;
		float fVar20;
		float fVar21;
		float fVar22;
		UnityEngine_Quaternion_o rotation;
		UnityEngine_Quaternion_o UVar23;
		UnityEngine_Vector3_o UVar24;
		UnityEngine_Vector3_o position;

		fVar4 = UnityEngine_Time.get_time();
		fVar17 = 0.0;
		fVar4 = fVar4 - this.t0;
		if (this.flickRate != 0.0) {
			fVar5 = fVar4 - this.flickStart;
			fVar17 = this.flickDuration;
			if (fVar5 <= this.flickDuration) {
				fVar17 = fVar5;
			}
			if (fVar5 < 0.0) {
				fVar17 = 0.0;
			}
			fVar17 = this.flickRate * fVar17;
		}
		rotation = UnityEngine_Quaternion.AngleAxis(fVar17,UnityEngine_Vector3.upVector);
		fVar11 = rotation.w;
		fVar9 = rotation.z;
		fVar5 = rotation.y;
		fVar17 = rotation.x;
		if (this.right != null) {
			fVar14 = (this.rightBasePos).x;
			fVar6 = (this.rightBasePos).y;
			fVar7 = (this.rightBasePos).z;
			pUVar2 = UnityEngine_Component.get_transform(this.right);
			fVar19 = this.tremorScale;
			pWVar3 = Wardraft_Dev_ScopeStabilizeSelfTest_TypeInfo;
			fVar18 = fVar19;
			if ((Wardraft_Dev_ScopeStabilizeSelfTest_TypeInfo._2).cctor_finished == 0) {
				pWVar3 = func_0x02600b6c();
				fVar18 = this.tremorScale;
			}
			UVar24 = Wardraft_Dev_ScopeStabilizeSelfTest.TremorPos(fVar4,0.0,fVar19,pWVar3);
			UVar23 = Wardraft_Dev_ScopeStabilizeSelfTest.TremorRot(fVar4,fVar18,method_00);
			fVar12 = UVar23.w;
			fVar10 = UVar23.z;
			fVar19 = UVar23.y;
			fVar18 = UVar23.x;
			if (pUVar2 != null) {
				fVar16 = (this.rightBaseRot).x;
				fVar22 = (this.rightBaseRot).y;
				fVar20 = (this.rightBaseRot).z;
				fVar21 = (this.rightBaseRot).w;
				fVar8 = (fVar5 * fVar10 + fVar11 * fVar18 + fVar17 * fVar12) - fVar9 * fVar19;
				fVar13 = (fVar9 * fVar18 + fVar11 * fVar19 + fVar5 * fVar12) - fVar17 * fVar10;
				fVar15 = (fVar17 * fVar19 + fVar11 * fVar10 + fVar9 * fVar12) - fVar5 * fVar18;
				fVar17 = ((fVar11 * fVar12 - fVar17 * fVar18) - fVar5 * fVar19) - fVar9 * fVar10;
				position.z = fVar7 + UVar24.z;
				UVar23.w = ((fVar21 * fVar17 - fVar16 * fVar8) - fVar22 * fVar13) - fVar20 * fVar15;
				UVar23.y = (fVar16 * fVar15 + fVar22 * fVar17 + fVar21 * fVar13) - fVar20 * fVar8;
				position.y = fVar6 + UVar24.y;
				UVar23.z = (fVar22 * fVar8 + fVar20 * fVar17 + fVar21 * fVar15) - fVar16 * fVar13;
				UVar23.x = (fVar20 * fVar13 + fVar16 * fVar17 + fVar21 * fVar8) - fVar22 * fVar15;
				position.x = fVar14 + UVar24.x;
				UnityEngine_Transform.SetPositionAndRotation(pUVar2,position,UVar23);
				if (this.twoHands != false) {
					x = this.left;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar1 = UnityEngine_Object.op_Inequality(x,null);
					if (bVar1) {
						if (this.left != null) {
							pUVar2 = UnityEngine_Component.get_transform(this.left);
							UVar24.x = (this.leftBasePos).x - fVar14;
							UVar24.y = (this.leftBasePos).y - fVar6;
							UVar24.z = (this.leftBasePos).z - fVar7;
							UnityEngine_Quaternion.op_Multiply(rotation,UVar24);
							fVar17 = this.tremorScale;
							pWVar3 = Wardraft_Dev_ScopeStabilizeSelfTest_TypeInfo;
							if ((Wardraft_Dev_ScopeStabilizeSelfTest_TypeInfo._2).cctor_finished == 0) {
								pWVar3 = func_0x02600b6c();
							}
							Wardraft_Dev_ScopeStabilizeSelfTest.TremorPos(fVar4,1.7,fVar17,pWVar3);
							if (pUVar2 != null) {
								if (pcRam0000000005e1b380 == (code *)0x0) {
									pcRam0000000005e1b380 = (code *)func_0x026009d0(&UNK_011749d7 /* constant table: int[] {1953066581, 1735279993, 778399337, 1851880020} */,0);
								}
								(*pcRam0000000005e1b380)(pUVar2,&stack0xffffffffffffffd0,&stack0xffffffffffffffc0);
								return;
							}
						}
						goto LAB_02af21ac;
					}
				}
				return;
			}
		}
		LAB_02af21ac:
		ThrowNullReferenceException();
	}

	[IteratorStateMachine(typeof(ScopeStabilizeSelfTest.<Test>d__38))]
	private IEnumerator Test()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Dev_ScopeStabilizeSelfTest_<Test>d__38_TypeInfo,method);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		return __this_00;
	}

	private void Finish(NetworkDemoDriver demo)
	{
		int iVar1;
		UnityEngine_Vector3_o value;
		UnityEngine_Vector3_o value_00;
		UnityEngine_Quaternion_o value_01;
		UnityEngine_Quaternion_o value_02;
		bool bVar2;
		UnityEngine_Transform_o *pUVar3;
		UnityEngine_Transform_o **ppUVar4;
		Il2CppObject *arg0;
		System_String_o *pSVar5;
		System_Nullable_bool__o *pSVar6;
		System_Text_StringBuilder_o *pSVar7;
		Wardraft_Interaction_HandGrabber_o *pWVar8;
		System_Nullable_ValueTuple_Vector3__Quaternion___o *pSVar9;
		System_ValueTuple_Vector3__Quaternion__o SStack_60;

		pWVar8 = this.right;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Inequality(pWVar8,null);
		if (bVar2) {
			pWVar8 = this.right;
			SStack_60.Item1.x = 0.0;
			SStack_60.Item1.y = 0.0;
			SStack_60.Item1.z = 0.0;
			SStack_60.Item2.x = 0.0;
			SStack_60.Item2.y = 0.0;
			SStack_60.Item2.z = 0.0;
			if (pWVar8 == null) goto LAB_02af26f4;
			(pWVar8._Simulated_k__BackingField).value.stick.x = 0.0;
			(pWVar8._Simulated_k__BackingField).value.stick.y = 0.0;
			(pWVar8._Simulated_k__BackingField).value.trigger = 0.0;
			(pWVar8._Simulated_k__BackingField).value.primary = false;
			(pWVar8._Simulated_k__BackingField).value.secondary = false;
			*(undefined2 *)&(pWVar8._Simulated_k__BackingField).value.field_0xa = 0;
			(pWVar8._Simulated_k__BackingField).hasValue = false;
			*(undefined3 *)&(pWVar8._Simulated_k__BackingField).field_0x1 = 0;
			(pWVar8._Simulated_k__BackingField).value.grip = 0.0;
		}
		pWVar8 = this.left;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Inequality(pWVar8,null);
		if (bVar2) {
			pWVar8 = this.left;
			SStack_60.Item1.x = 0.0;
			SStack_60.Item1.y = 0.0;
			SStack_60.Item1.z = 0.0;
			SStack_60.Item2.x = 0.0;
			SStack_60.Item2.y = 0.0;
			SStack_60.Item2.z = 0.0;
			if (pWVar8 == null) goto LAB_02af26f4;
			(pWVar8._Simulated_k__BackingField).value.stick.x = 0.0;
			(pWVar8._Simulated_k__BackingField).value.stick.y = 0.0;
			(pWVar8._Simulated_k__BackingField).value.trigger = 0.0;
			(pWVar8._Simulated_k__BackingField).value.primary = false;
			(pWVar8._Simulated_k__BackingField).value.secondary = false;
			*(undefined2 *)&(pWVar8._Simulated_k__BackingField).value.field_0xa = 0;
			(pWVar8._Simulated_k__BackingField).hasValue = false;
			*(undefined3 *)&(pWVar8._Simulated_k__BackingField).field_0x1 = 0;
			(pWVar8._Simulated_k__BackingField).value.grip = 0.0;
		}
		pWVar8 = this.left;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Inequality(pWVar8,null);
		if ((bVar2) && (pSVar9 = &this.leftKeep, pSVar9.hasValue != false)) {
			if (this.left == null) goto LAB_02af26f4;
			pUVar3 = UnityEngine_Component.get_transform(this.left);
			System_Nullable<ValueTuple<Vector3,_Quaternion>>.get_Value(&SStack_60,pSVar9,  Method_System_Nullable<ValueTuple<Vector3,_Quaternion>>_get_Value__);
			if (pUVar3 == null) goto LAB_02af26f4;
			value.y = SStack_60.Item1.y;
			value.x = SStack_60.Item1.x;
			value.z = SStack_60.Item1.z;
			UnityEngine_Transform.set_localPosition(pUVar3,value);
			if (this.left == null) goto LAB_02af26f4;
			pUVar3 = UnityEngine_Component.get_transform(this.left);
			System_Nullable<ValueTuple<Vector3,_Quaternion>>.get_Value(&SStack_60,pSVar9,  Method_System_Nullable<ValueTuple<Vector3,_Quaternion>>_get_Value__);
			if (pUVar3 == null) goto LAB_02af26f4;
			value_01.y = SStack_60.Item2.y;
			value_01.z = SStack_60.Item2.z;
			value_01.x = SStack_60.Item2.x;
			value_01.w = SStack_60.Item2.w;
			UnityEngine_Transform.set_localRotation(pUVar3,value_01);
		}
		pWVar8 = this.right;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Inequality(pWVar8,null);
		if ((bVar2) && (pSVar9 = &this.rightKeep, pSVar9.hasValue != false)) {
			if (this.right == null) goto LAB_02af26f4;
			pUVar3 = UnityEngine_Component.get_transform(this.right);
			System_Nullable<ValueTuple<Vector3,_Quaternion>>.get_Value(&SStack_60,pSVar9,  Method_System_Nullable<ValueTuple<Vector3,_Quaternion>>_get_Value__);
			if (pUVar3 == null) goto LAB_02af26f4;
			value_00.y = SStack_60.Item1.y;
			value_00.x = SStack_60.Item1.x;
			value_00.z = SStack_60.Item1.z;
			UnityEngine_Transform.set_localPosition(pUVar3,value_00);
			if (this.right == null) goto LAB_02af26f4;
			pUVar3 = UnityEngine_Component.get_transform(this.right);
			System_Nullable<ValueTuple<Vector3,_Quaternion>>.get_Value(&SStack_60,pSVar9,  Method_System_Nullable<ValueTuple<Vector3,_Quaternion>>_get_Value__);
			if (pUVar3 == null) goto LAB_02af26f4;
			value_02.y = SStack_60.Item2.y;
			value_02.z = SStack_60.Item2.z;
			value_02.x = SStack_60.Item2.x;
			value_02.w = SStack_60.Item2.w;
			UnityEngine_Transform.set_localRotation(pUVar3,value_02);
		}
		(this.rightKeep).value.Item1.y = 0.0;
		(this.rightKeep).value.Item1.z = 0.0;
		(this.rightKeep).hasValue = false;
		*(undefined3 *)&(this.rightKeep).field_0x1 = 0;
		(this.rightKeep).value.Item1.x = 0.0;
		(this.rightKeep).value.Item2.z = 0.0;
		(this.rightKeep).value.Item2.w = 0.0;
		(this.rightKeep).value.Item2.x = 0.0;
		(this.rightKeep).value.Item2.y = 0.0;
		(this.leftKeep).value.Item1.y = 0.0;
		(this.leftKeep).value.Item1.z = 0.0;
		(this.leftKeep).hasValue = false;
		*(undefined3 *)&(this.leftKeep).field_0x1 = 0;
		(this.leftKeep).value.Item1.x = 0.0;
		(this.leftKeep).value.Item2.z = 0.0;
		(this.leftKeep).value.Item2.w = 0.0;
		(this.leftKeep).value.Item2.x = 0.0;
		(this.leftKeep).value.Item2.y = 0.0;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Inequality(demo,null);
		if (bVar2) {
			if (demo == null) goto LAB_02af26f4;
			UnityEngine_Behaviour.set_enabled(demo,true);
		}
		if ((Wardraft_Weapons_ScopeView_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		ppUVar4 = &Wardraft_Weapons_ScopeView.TestEye;
		*ppUVar4 = 0x0;
		func_0x026009b8(ppUVar4,0);
		pSVar6 = &Wardraft_Weapons_GunRecoil.TestForceStabilize;
		pSVar6.hasValue = false;
		pSVar6.value = false;
		iVar1 = this.failures;
		if ((Wardraft_Dev_ScopeStabilizeSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Dev_ScopeStabilizeSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Dev_ScopeStabilizeSelfTest._Failures_k__BackingField = iVar1;
		pSVar7 = this.report;
		pSVar5 = "ALL PASSED";
		if ((float)this.failures != 0.0) {
			SStack_60.Item1.x = (float)this.failures;
			arg0 = func_0x02600b74(int_TypeInfo,&SStack_60);
			pSVar5 = System_String.Format("{0} FAILED",arg0);
		}
		if (pSVar7 != null) {
			System_Text_StringBuilder.AppendLine(pSVar7,pSVar5);
			pSVar7 = this.report;
			if (pSVar7 != null) {
				pSVar5 =  (*(pSVar7.klass.vtable)._3_ToString.methodPtr) (pSVar7,(pSVar7.klass.vtable)._3_ToString.method);
				if ((Wardraft_Dev_ScopeStabilizeSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_ScopeStabilizeSelfTest_TypeInfo);
				}
				if ((Wardraft_Dev_ScopeStabilizeSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Dev_ScopeStabilizeSelfTest._LastReport_k__BackingField = pSVar5;
				func_0x026009b8(Wardraft_Dev_ScopeStabilizeSelfTest_TypeInfo.static_fields,pSVar5);
				if ((Wardraft_Dev_ScopeStabilizeSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar5 = Wardraft_Dev_ScopeStabilizeSelfTest. _LastReport_k__BackingField;
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Debug_TypeInfo);
				}
				UnityEngine_Debug.Log(pSVar5);
				if ((Wardraft_Dev_ScopeStabilizeSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Dev_ScopeStabilizeSelfTest._Running_k__BackingField = false;
				return;
			}
		}
		LAB_02af26f4:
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
		Wardraft_Dev_ScopeStabilizeSelfTest_StaticFields *pWVar4;

		Wardraft_Dev_ScopeStabilizeSelfTest._LastReport_k__BackingField = "";
		pWVar4 = Wardraft_Dev_ScopeStabilizeSelfTest_TypeInfo.static_fields;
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

