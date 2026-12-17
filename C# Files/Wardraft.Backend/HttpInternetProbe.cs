// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
[CompilerGenerated]
private sealed class HttpInternetProbe.<Run>d__4 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1792
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public Action<bool> done; // 0x20
	private string[] <>7__wrap1; // 0x28
	private int <>7__wrap2; // 0x30
	private UnityWebRequest <r>5__4; // 0x38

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
		ushort uVar1;
		VirtualInvokeData *pVVar2;
		UnityEngine_Networking_UnityWebRequest_c *pUVar3;
		ulong uVar4;
		int *piVar5;
		UnityEngine_Networking_UnityWebRequest_o *pUVar6;

		if ((this.__1__state != 1) && (this.__1__state != -3)) {
			return;
		}
		pUVar6 = this._r_5__4;
		this.__1__state = -1;
		if (pUVar6 == null) {
			return;
		}
		pUVar3 = pUVar6.klass;
		uVar1._0_1_ = (pUVar3._2).rank;
		uVar1._1_1_ = (pUVar3._2).minimumAlignment;
		uVar4 = (ulong)uVar1;
		if (uVar4 != 0) {
			piVar5 = &((pUVar3._1).interfaceOffsets).offset;
			do {
				if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar5 + -2)).interfaceType == System_IDisposable_TypeInfo) {
					pVVar2 = &(pUVar3.vtable)._0_Equals + *piVar5;
					goto LAB_02c5be0c;
				}
				uVar4 = uVar4 - 1;
				piVar5 = piVar5 + 4;
			} while (uVar4 != 0);
		}
		pVVar2 = (VirtualInvokeData *)func_0x025e35b8(pUVar6,System_IDisposable_TypeInfo,0);
		LAB_02c5be0c:
		(*pVVar2.methodPtr)(pUVar6,pVVar2.method);
		return;
	}

	private bool MoveNext()
	{
		uint uVar1;
		bool bVar2;
		int iVar3;
		longlong lVar4;
		UnityEngine_Networking_UnityWebRequest_o *pUVar5;
		Il2CppObject *pIVar6;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		MethodInfo *method_01;
		System_String_array **ppSVar7;
		System_Action_bool__o *pSVar8;
		uint uVar9;
		System_String_array *pSVar10;

		if (this.__1__state == 1) {
			this.__1__state = -3;
			if (this._r_5__4 == null) {
				ThrowNullReferenceException(0,method);
			}
			lVar4 = UnityEngine_Networking_UnityWebRequest.get_responseCode(this._r_5__4);
			if (0 < lVar4) {
				pSVar8 = this.done;
				if (pSVar8 != null) {
					(*(code *)pSVar8.invoke_impl)(pSVar8.method_code,1,pSVar8.method);
					Wardraft_Backend_HttpInternetProbe_<Run>d__4.<>m__Finally1(this,method_01);
					return false;
				}
				ThrowNullReferenceException();
			}
			Wardraft_Backend_HttpInternetProbe_<Run>d__4.<>m__Finally1(this,method_00);
			this._r_5__4 = 0x0;
			func_0x026009b8(&this._r_5__4,0);
			uVar9 = this.__7__wrap2 + 1;
			this.__7__wrap2 = uVar9;
		}
		else {
			if (this.__1__state != 0) {
				return false;
			}
			this.__1__state = -1;
			if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iVar3 = UnityEngine_Application.get_internetReachability();
			if (iVar3 == 0) {
				pSVar8 = this.done;
				(*(code *)pSVar8.invoke_impl)(pSVar8.method_code,0,pSVar8.method);
				return false;
			}
			if ((Wardraft_Backend_HttpInternetProbe_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			this.__7__wrap1 = Wardraft_Backend_HttpInternetProbe.Hosts;
			func_0x026009b8();
			uVar9 = 0;
			this.__7__wrap2 = 0;
		}
		ppSVar7 = &this.__7__wrap1;
		pSVar10 = *ppSVar7;
		uVar1 = (uint)pSVar10.Length;
		if ((int)uVar9 < (int)uVar1) {
			pUVar5 = UnityEngine_Networking_UnityWebRequest.Head(pSVar10[(int)uVar9]);
			this._r_5__4 = pUVar5;
			func_0x026009b8();
			this.__1__state = -3;
			UnityEngine_Networking_UnityWebRequest.set_timeout(this._r_5__4,6);
			pIVar6 =  UnityEngine_Networking_UnityWebRequest.SendWebRequest(this._r_5__4);
			this.__2__current = pIVar6;
			func_0x026009b8();
			bVar2 = true;
			this.__1__state = 1;
		}
		else {
			*ppSVar7 = 0x0;
			func_0x026009b8(ppSVar7,0);
			pSVar8 = this.done;
			(*(code *)pSVar8.invoke_impl)(pSVar8.method_code,0,pSVar8.method);
			bVar2 = false;
		}
		return bVar2;
	}

	private void <>m__Finally1()
	{
		ushort uVar1;
		VirtualInvokeData *pVVar2;
		UnityEngine_Networking_UnityWebRequest_c *pUVar3;
		ulong uVar4;
		int *piVar5;
		UnityEngine_Networking_UnityWebRequest_o *pUVar6;

		pUVar6 = this._r_5__4;
		this.__1__state = -1;
		if (pUVar6 == null) {
			return;
		}
		pUVar3 = pUVar6.klass;
		uVar1._0_1_ = (pUVar3._2).rank;
		uVar1._1_1_ = (pUVar3._2).minimumAlignment;
		uVar4 = (ulong)uVar1;
		if (uVar4 != 0) {
			piVar5 = &((pUVar3._1).interfaceOffsets).offset;
			do {
				if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar5 + -2)).interfaceType == System_IDisposable_TypeInfo) {
					pVVar2 = &(pUVar3.vtable)._0_Equals + *piVar5;
					goto LAB_02c5be0c;
				}
				uVar4 = uVar4 - 1;
				piVar5 = piVar5 + 4;
			} while (uVar4 != 0);
		}
		pVVar2 = (VirtualInvokeData *)func_0x025e35b8(pUVar6,System_IDisposable_TypeInfo,0);
		LAB_02c5be0c:
		(*pVVar2.methodPtr)(pUVar6,pVVar2.method);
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Backend_HttpInternetProbe_<Run>d__4_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: Wardraft.Backend
public sealed class HttpInternetProbe : IInternetProbe // TypeDefIndex: 1793
{
	// Fields
	private readonly MonoBehaviour host; // 0x10
	private static readonly string[] Hosts; // 0x0

	// Methods

	public void .ctor(MonoBehaviour host)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		UnityEngine_MonoBehaviour_o **ppUVar4;

		System_Object.ctor(this);
		ppUVar4 = &this.host;
		*ppUVar4 = host;
		if (iRam0000000006032b30 != 0) {
			puVar1 = (ulong *)(((ulong)ppUVar4 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
			do {
				cVar2 = '\x01';
				bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
				if (bVar3) {
					*puVar1 = *puVar1 | 1L << ((ulong)ppUVar4 >> 0xc & 0x3f);
					cVar2 = ExclusiveMonitorsStatus();
				}
			} while (cVar2 != '\0');
		}
		return;
	}

	public void Probe(Action<bool> done)
	{
		System_Collections_IEnumerator_o *pSVar1;
		ulong uVar2;
		undefined8 uVar3;
		undefined8 uVar4;
		UnityEngine_MonoBehaviour_o *pUVar5;

		pUVar5 = this.host;
		pSVar1 = Wardraft_Backend_HttpInternetProbe.Run(this,done,method);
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
			uVar2 = (*pcRam0000000005e1aed0)(pUVar5);
			if ((uVar2 & 1) != 0) {
				if (pcRam0000000005e1aee0 == (code *)0x0) {
					pcRam0000000005e1aee0 = (code *)func_0x026009d0(&UNK_01178275 /* constant table: int[] {1953066581, 1735279993, 778399337, 1869508429} */);
				}
				(*pcRam0000000005e1aee0)(pUVar5,pSVar1);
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

	[IteratorStateMachine(typeof(HttpInternetProbe.<Run>d__4))]
	private IEnumerator Run(Action<bool> done)
	{
		System_Collections_IEnumerator_o *__this_00;

		__this_00 =  func_0x02600c80(Wardraft_Backend_HttpInternetProbe_<Run>d__4_TypeInfo);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = done;
		func_0x026009b8(&__this_00[1].monitor,done);
		return __this_00;
	}

	private static void .cctor()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		long lVar4;
		undefined8 *puVar5;

		lVar4 = func_0x02600adc(string___TypeInfo,3);
		if (lVar4 != 0) {
			if (*(int *)(lVar4 + 0x18) != 0) {
				puVar5 = (undefined8 *)(lVar4 + 0x20);
				*puVar5 = "https://18F10D.playfabapi.com/";
				if (iRam0000000006032b30 != 0) {
					puVar1 = (ulong *)(((ulong)puVar5 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
					do {
						cVar2 = '\x01';
						bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
						if (bVar3) {
							*puVar1 = *puVar1 | 1L << ((ulong)puVar5 >> 0xc & 0x3f);
							cVar2 = ExclusiveMonitorsStatus();
						}
					} while (cVar2 != '\0');
				}
				return;
			}
			ThrowIndexOutOfRangeException();
		}
		ThrowNullReferenceException();
	}
}

