// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
private class PhysicsEditProbe.Entry // TypeDefIndex: 1363
{
	// Fields
	public Rigidbody body; // 0x10
	public Vector3 p; // 0x18
	public Vector3 v; // 0x24
	public Vector3 w; // 0x30
	public Quaternion r; // 0x3C
	public bool has; // 0x4C
	public int edits; // 0x50
	public string last; // 0x58

	// Methods

	public void .ctor()
	{
		return;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class PhysicsEditProbe.<AfterSteps>d__6 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1364
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public PhysicsEditProbe <>4__this; // 0x20
	private WaitForFixedUpdate <wait>5__2; // 0x28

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
		bool bVar2;
		UnityEngine_WaitForFixedUpdate_o *__this_00;
		System_Collections_Generic_List_PhysicsEditProbe_Entry__o *__this_01;
		undefined8 uVar3;
		undefined1 uVar4;
		Il2CppClass *pIVar5;
		UnityEngine_Vector3_o UVar6;
		UnityEngine_Quaternion_o UVar7;
		undefined1 auVar8 [16];
		System_Collections_Generic_List_Enumerator_T__o SStack_68;
		System_Collections_Generic_List_Enumerator_T__o SStack_50;

		auVar8._8_8_ = method;
		auVar8._0_8_ = this;
		uVar3 = auVar8._0_8_;
		SStack_50._list = 0x0;
		SStack_50._index = 0;
		SStack_50._version = 0;
		SStack_50._current = 0x0;
		if (this.__1__state != 1) {
			if (this.__1__state != 0) {
				return false;
			}
			this.__1__state = -1;
			__this_00 =  func_0x02600c80(UnityEngine_WaitForFixedUpdate_TypeInfo);
			UnityEngine_WaitForFixedUpdate.ctor(__this_00);
			this._wait_5__2 = __this_00;
			func_0x026009b8(&this._wait_5__2,__this_00);
		LAB_02ac13dc:
			this.__2__current = this._wait_5__2;
			func_0x026009b8(&this.__2__current);
			this.__1__state = 1;
			return true;
		}
		this.__1__state = -1;
		if (this.__4__this != null) {
			__this_01 = this.__4__this.entries;
			uVar3 = 0;
			if (__this_01 != null) {
				System_Collections_Generic_List<object>.GetEnumerator(&SStack_68,__this_01,  Method_System_Collections_Generic_List<PhysicsEditProbe_Entry>_GetEnumerator__);
				SStack_50._index = SStack_68._index;
				SStack_50._version = SStack_68._version;
				SStack_50._list = SStack_68._list;
				SStack_50._current = SStack_68._current;
				while (bVar2 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_50,  Method_System_Collections_Generic_List_Enumerator<PhysicsEditProbe_Entry>_MoveNext__), pIVar1 = SStack_50._current, bVar2) {
					pIVar5 = SStack_50._current[1].klass;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar2 = UnityEngine_Object.op_Equality(pIVar5,null);
					if (bVar2) {
		LAB_02ac134c:
						uVar4 = 0;
					}
					else {
						bVar2 = UnityEngine_Rigidbody.get_isKinematic(pIVar1[1].klass);
						if (bVar2) goto LAB_02ac134c;
						UVar6 = UnityEngine_Rigidbody.get_position(pIVar1[1].klass);
						pIVar5 = pIVar1[1].klass;
						*(float *)&pIVar1[1].monitor = UVar6.x;
						*(float *)((long)&pIVar1[1].monitor + 4) = UVar6.y;
						*(float *)&pIVar1[2].klass = UVar6.z;
						UVar7 = UnityEngine_Rigidbody.get_rotation(pIVar5);
						pIVar5 = pIVar1[1].klass;
						*(float *)((long)&pIVar1[3].monitor + 4) = UVar7.x;
						*(float *)&pIVar1[4].klass = UVar7.y;
						*(float *)((long)&pIVar1[4].klass + 4) = UVar7.z;
						*(float *)&pIVar1[4].monitor = UVar7.w;
						UVar6 = UnityEngine_Rigidbody.get_velocity(pIVar5);
						pIVar5 = pIVar1[1].klass;
						*(float *)((long)&pIVar1[2].klass + 4) = UVar6.x;
						*(float *)&pIVar1[2].monitor = UVar6.y;
						*(float *)((long)&pIVar1[2].monitor + 4) = UVar6.z;
						UVar6 = UnityEngine_Rigidbody.get_angularVelocity(pIVar5);
						uVar4 = 1;
						*(float *)&pIVar1[3].klass = UVar6.x;
						*(float *)((long)&pIVar1[3].klass + 4) = UVar6.y;
						*(float *)&pIVar1[3].monitor = UVar6.z;
					}
					*(undefined1 *)((long)&pIVar1[4].monitor + 4) = uVar4;
				}
				System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_50,  Method_System_Collections_Generic_List_Enumerator<PhysicsEditProbe_Entry>_Dispose__);
				goto LAB_02ac13dc;
			}
		}
		ThrowNullReferenceException(uVar3,auVar8._8_8_);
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_PhysicsEditProbe_<AfterSteps>d__6_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: Wardraft.Dev
[DefaultExecutionOrder(32000)]
public class PhysicsEditProbe : MonoBehaviour // TypeDefIndex: 1365
{
	// Fields
	private readonly List<PhysicsEditProbe.Entry> entries; // 0x20

	// Methods

	public void Watch(Rigidbody body)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Il2CppObject *pIVar4;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Inequality(body,null);
		if (bVar3) {
			pIVar4 = func_0x02600c80(Wardraft_Dev_PhysicsEditProbe_Entry_TypeInfo);
			System_Object.ctor(pIVar4);
			if (pIVar4 != null) {
				pIVar4 = pIVar4 + 1;
				pIVar4.klass = body;
				if (iRam0000000006032b30 != 0) {
					puVar1 = (ulong *)(((ulong)pIVar4 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
					do {
						cVar2 = '\x01';
						bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
						if (bVar3) {
							*puVar1 = *puVar1 | 1L << ((ulong)pIVar4 >> 0xc & 0x3f);
							cVar2 = ExclusiveMonitorsStatus();
						}
					} while (cVar2 != '\0');
				}
				return;
			}
			ThrowNullReferenceException();
		}
		return;
	}

	public int Edits(Rigidbody body)
	{
		Il2CppObject *pIVar1;
		bool bVar2;
		int iVar3;
		Il2CppClass *x;
		System_Collections_Generic_List_Enumerator_T__o SStack_58;

		SStack_58._list = 0x0;
		SStack_58._index = 0;
		SStack_58._version = 0;
		SStack_58._current = 0x0;
		System_Collections_Generic_List<object>.GetEnumerator(&SStack_58,this.entries,  Method_System_Collections_Generic_List<PhysicsEditProbe_Entry>_GetEnumerator__);
		do {
			bVar2 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_58,  Method_System_Collections_Generic_List_Enumerator<PhysicsEditProbe_Entry>_MoveNext__);
			pIVar1 = SStack_58._current;
			if (!bVar2) {
				iVar3 = 0;
				goto LAB_02ac09a0;
			}
			x = SStack_58._current[1].klass;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Equality(x,body);
		} while (!bVar2);
		iVar3 = *(int *)&pIVar1[5].klass;
		LAB_02ac09a0:
		System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_58,  Method_System_Collections_Generic_List_Enumerator<PhysicsEditProbe_Entry>_Dispose__);
		return iVar3;
	}

	public string LastEdit(Rigidbody body)
	{
		Il2CppObject *pIVar1;
		bool bVar2;
		System_String_o *pSVar3;
		Il2CppClass *x;
		System_Collections_Generic_List_Enumerator_T__o SStack_58;

		SStack_58._list = 0x0;
		SStack_58._index = 0;
		SStack_58._version = 0;
		SStack_58._current = 0x0;
		System_Collections_Generic_List<object>.GetEnumerator(&SStack_58,this.entries,  Method_System_Collections_Generic_List<PhysicsEditProbe_Entry>_GetEnumerator__);
		do {
			bVar2 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_58,  Method_System_Collections_Generic_List_Enumerator<PhysicsEditProbe_Entry>_MoveNext__);
			pIVar1 = SStack_58._current;
			if (!bVar2) {
				pSVar3 = 0x0;
				goto LAB_02ac0b3c;
			}
			x = SStack_58._current[1].klass;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Equality(x,body);
		} while (!bVar2);
		pSVar3 = pIVar1[5].monitor;
		LAB_02ac0b3c:
		System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_58,  Method_System_Collections_Generic_List_Enumerator<PhysicsEditProbe_Entry>_Dispose__);
		return pSVar3;
	}

	private void OnEnable()
	{
		System_Collections_IEnumerator_o *pSVar1;
		ulong uVar2;
		undefined8 uVar3;
		undefined8 uVar4;

		pSVar1 = Wardraft_Dev_PhysicsEditProbe.AfterSteps(this,method);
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

	[IteratorStateMachine(typeof(PhysicsEditProbe.<AfterSteps>d__6))]
	private IEnumerator AfterSteps()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Dev_PhysicsEditProbe_<AfterSteps>d__6_TypeInfo,method);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		return __this_00;
	}

	private void FixedUpdate()
	{
		Il2CppObject *pIVar1;
		bool bVar2;
		Il2CppObject *arg0;
		Il2CppObject *arg1;
		Il2CppObject *arg2;
		System_String_o *pSVar3;
		MethodInfo *extraout_x1;
		Il2CppClass *pIVar4;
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
		UnityEngine_Vector3_o UVar15;
		UnityEngine_Vector3_o UVar16;
		UnityEngine_Vector3_o UVar17;
		UnityEngine_Quaternion_o UVar18;
		float fStack_f8;
		float fStack_f4;
		float fStack_f0;
		float fStack_e8;
		float fStack_e4;
		float fStack_e0;
		undefined1 auStack_d8 [8];
		float fStack_d0;
		Il2CppObject *pIStack_c8;
		System_Collections_Generic_List_Enumerator_T__o SStack_c0;

		SStack_c0._list = 0x0;
		SStack_c0._index = 0;
		SStack_c0._version = 0;
		SStack_c0._current = 0x0;
		if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Physics_TypeInfo,method);
		}
		UnityEngine_Physics.SyncTransforms();
		System_Collections_Generic_List<object>.GetEnumerator(auStack_d8, this.entries,  Method_System_Collections_Generic_List<PhysicsEditProbe_Entry>_GetEnumerator__);
		SStack_c0._current = pIStack_c8;
		LAB_02ac0df8:
		do {
			do {
				do {
					bVar2 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_c0,  Method_System_Collections_Generic_List_Enumerator<PhysicsEditProbe_Entry>_MoveNext__);
					pIVar1 = SStack_c0._current;
					if (!bVar2) {
						System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_c0,  Method_System_Collections_Generic_List_Enumerator<PhysicsEditProbe_Entry>_Dispose__);
						return;
					}
				} while (*(char *)((long)&SStack_c0._current[4].monitor + 4) == '\0');
				pIVar4 = SStack_c0._current[1].klass;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Object.op_Equality(pIVar4,null);
			} while (bVar2);
			bVar2 = UnityEngine_Rigidbody.get_isKinematic(pIVar1[1].klass);
		} while (bVar2);
		pIVar4 = pIVar1[1].klass;
		*(undefined1 *)((long)&pIVar1[4].monitor + 4) = 0;
		UVar15 = UnityEngine_Rigidbody.get_position(pIVar4);
		fVar9 = *(float *)&pIVar1[1].monitor;
		fVar5 = *(float *)((long)&pIVar1[1].monitor + 4);
		fVar6 = *(float *)&pIVar1[2].klass;
		UVar16 = UnityEngine_Rigidbody.get_velocity(pIVar1[1].klass);
		fVar11 = *(float *)((long)&pIVar1[2].klass + 4);
		fVar13 = *(float *)&pIVar1[2].monitor;
		fVar10 = *(float *)((long)&pIVar1[2].monitor + 4);
		UVar17 = UnityEngine_Rigidbody.get_angularVelocity(pIVar1[1].klass);
		fVar9 = UVar15.x - fVar9;
		fVar5 = UVar15.y - fVar5;
		fVar6 = UVar15.z - fVar6;
		fVar11 = UVar16.x - fVar11;
		fVar13 = UVar16.y - fVar13;
		fVar10 = UVar16.z - fVar10;
		fVar12 = UVar17.x - *(float *)&pIVar1[3].klass;
		fVar7 = UVar17.y - *(float *)((long)&pIVar1[3].klass + 4);
		fVar14 = UVar17.z - *(float *)&pIVar1[3].monitor;
		if (((fVar9 * fVar9 + fVar5 * fVar5 + fVar6 * fVar6 <= 1e-10) && (fVar11 * fVar11 + fVar13 * fVar13 + fVar10 * fVar10 <= 1e-08)) && (fVar12 * fVar12 + fVar7 * fVar7 + fVar14 * fVar14 <= 1e-08)) goto LAB_02ac0ff4;
		goto LAB_02ac0f64;
		LAB_02ac0ff4:
		UVar18 = UnityEngine_Rigidbody.get_rotation(pIVar1[1].klass);
		fVar8 = (float)NEON_fminnm(ABS(UVar18.w * *(float *)&pIVar1[4].monitor + UVar18.z * *(float *)((long)&pIVar1[4].klass + 4) + UVar18.x * *(float *)((long)&pIVar1[3].monitor + 4) + UVar18.y * *(float *)&pIVar1[4].klass),0x3f800000);
		if ((fVar8 <= 0.999999) && (fVar8 = (float)func_0x05699b20(), 0.01 < (fVar8 + fVar8) * 57.29578))
		{
		LAB_02ac0f64:
			auStack_d8._0_4_ = fVar9 * 100.0;
			auStack_d8._4_4_ = fVar5 * 100.0;
			*(int *)&pIVar1[5].klass = *(int *)&pIVar1[5].klass + 1;
			fStack_d0 = fVar6 * 100.0;
			arg0 = func_0x02600b74(UnityEngine_Vector3_TypeInfo,auStack_d8);
			fStack_e8 = fVar11;
			fStack_e4 = fVar13;
			fStack_e0 = fVar10;
			arg1 = func_0x02600b74(UnityEngine_Vector3_TypeInfo,&fStack_e8);
			fStack_f8 = fVar12;
			fStack_f4 = fVar7;
			fStack_f0 = fVar14;
			arg2 = func_0x02600b74(UnityEngine_Vector3_TypeInfo,&fStack_f8);
			pSVar3 = System_String.Format("dp {0} cm, dv {1}, dw {2}",arg0,arg1,arg2);
			pIVar1[5].monitor = pSVar3;
			func_0x026009b8(&pIVar1[5].monitor);
		}
		goto LAB_02ac0df8;
	}

	public void .ctor()
	{
		System_Collections_Generic_List_PhysicsEditProbe_Entry__o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(System_Collections_Generic_List<PhysicsEditProbe_Entry>_TypeInfo, method);
		System_Collections_Generic_List<object>.ctor(__this_00,  Method_System_Collections_Generic_List<PhysicsEditProbe_Entry>__ctor__);
		this.entries = __this_00;
		func_0x026009b8(&this.entries,__this_00);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}
}

