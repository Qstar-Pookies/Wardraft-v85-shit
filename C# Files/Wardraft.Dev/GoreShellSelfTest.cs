// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
[CompilerGenerated]
private sealed class GoreShellSelfTest.<Test>d__20 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 980
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	private StringBuilder <r>5__2; // 0x20
	private int <fails>5__3; // 0x28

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
		System_Text_StringBuilder_o *pSVar2;
		Il2CppObject *__this_00;
		System_String_o *pSVar3;
		Wardraft_Dev_GoreShellSelfTest_c *pWVar4;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		int *piVar5;

		if (this.__1__state == 1) {
			this.__1__state = -1;
			if (this._r_5__2 != null) {
				System_Text_StringBuilder.AppendLine(this._r_5__2,"  FAIL  editor only");
				piVar5 = &this._fails_5__3;
				iVar1 = *piVar5;
				pSVar2 = this._r_5__2;
				*piVar5 = iVar1 + 1;
				pSVar3 = "ALL PASSED";
				if (iVar1 != -1) {
					pSVar3 = System_Int32.ToString((int)piVar5);
					pSVar3 = System_String.Concat(pSVar3," FAILED");
				}
				if (pSVar2 != null) {
					System_Text_StringBuilder.AppendLine(pSVar2,pSVar3);
					pSVar2 = this._r_5__2;
					if (pSVar2 != null) {
						pSVar3 =  (*(pSVar2.klass.vtable)._3_ToString.methodPtr) (pSVar2,(pSVar2.klass.vtable)._3_ToString.method);
						if ((Wardraft_Dev_GoreShellSelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(Wardraft_Dev_GoreShellSelfTest_TypeInfo);
						}
						if ((Wardraft_Dev_GoreShellSelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						Wardraft_Dev_GoreShellSelfTest._LastReport_k__BackingField = pSVar3;
						func_0x026009b8(Wardraft_Dev_GoreShellSelfTest_TypeInfo.static_fields,pSVar3);
						iVar1 = *piVar5;
						if ((Wardraft_Dev_GoreShellSelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pWVar4 = Wardraft_Dev_GoreShellSelfTest_TypeInfo;
						Wardraft_Dev_GoreShellSelfTest._Failures_k__BackingField = iVar1;
						if ((pWVar4._2).cctor_finished == 0) {
							func_0x02600b6c();
							pWVar4 = Wardraft_Dev_GoreShellSelfTest_TypeInfo;
						}
						pWVar4.static_fields._Running_k__BackingField = false;
						if ((pWVar4._2).cctor_finished == 0) {
							func_0x02600b6c();
							pWVar4 = Wardraft_Dev_GoreShellSelfTest_TypeInfo;
						}
						pSVar3 = pWVar4.static_fields._LastReport_k__BackingField;
						if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Debug_TypeInfo);
						}
						UnityEngine_Debug.Log(pSVar3);
						return false;
					}
				}
			}
			ThrowNullReferenceException();
		}
		if (this.__1__state != 0) {
			return false;
		}
		this.__1__state = -1;
		if ((Wardraft_Dev_GoreShellSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_GoreShellSelfTest_TypeInfo,method);
			method = extraout_x1_00;
		}
		if ((Wardraft_Dev_GoreShellSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_GoreShellSelfTest_TypeInfo,method);
		}
		pWVar4 = Wardraft_Dev_GoreShellSelfTest_TypeInfo;
		Wardraft_Dev_GoreShellSelfTest._Running_k__BackingField = true;
		if ((pWVar4._2).cctor_finished == 0) {
			func_0x02600b6c();
			pWVar4 = Wardraft_Dev_GoreShellSelfTest_TypeInfo;
		}
		pWVar4.static_fields._Failures_k__BackingField = 0;
		pSVar3 = "";
		if ((pWVar4._2).cctor_finished == 0) {
			func_0x02600b6c();
			pWVar4 = Wardraft_Dev_GoreShellSelfTest_TypeInfo;
		}
		pWVar4.static_fields._LastReport_k__BackingField = pSVar3;
		func_0x026009b8(Wardraft_Dev_GoreShellSelfTest_TypeInfo.static_fields,pSVar3);
		pSVar2 = func_0x02600c80(System_Text_StringBuilder_TypeInfo);
		System_Text_StringBuilder.ctor(pSVar2,"=== gore SHELL detector (plug / inside of the shell never the visible surface; every mask; runtime) ===\n");
		this._r_5__2 = pSVar2;
		func_0x026009b8(&this._r_5__2,pSVar2);
		this._fails_5__3 = 0;
		__this_00 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
		UnityEngine_WaitForSeconds.ctor(__this_00,0.3);
		this.__2__current = __this_00;
		func_0x026009b8(&this.__2__current,__this_00);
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_GoreShellSelfTest_<Test>d__20_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: Wardraft.Dev
public class GoreShellSelfTest : MonoBehaviour // TypeDefIndex: 981
{
	// Fields
	[CompilerGenerated]
	private static string <LastReport>k__BackingField; // 0x0
	[CompilerGenerated]
	private static int <Failures>k__BackingField; // 0x8
	[CompilerGenerated]
	private static bool <Running>k__BackingField; // 0xC
	public static int PlugMax; // 0x10
	public static int InsideBlobMax; // 0x14
	public static float Distance; // 0x18
	public static int Size; // 0x1C
	public static string ImageDir; // 0x20
	public static string Only; // 0x28
	public static bool KeepAnimator; // 0x30

	// Properties
	public static string LastReport { get; set; }
	public static int Failures { get; set; }
	public static bool Running { get; set; }

	// Methods

	[CompilerGenerated]
	public static string get_LastReport()
	{
		if ((Wardraft_Dev_GoreShellSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_GoreShellSelfTest._LastReport_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_LastReport(string value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Dev_GoreShellSelfTest_StaticFields *pWVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_GoreShellSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_GoreShellSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_GoreShellSelfTest._LastReport_k__BackingField = value;
		pWVar4 = Wardraft_Dev_GoreShellSelfTest_TypeInfo.static_fields;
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
	public static int get_Failures()
	{
		if ((Wardraft_Dev_GoreShellSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_GoreShellSelfTest._Failures_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Failures(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_GoreShellSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_GoreShellSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_GoreShellSelfTest._Failures_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static bool get_Running()
	{
		if ((Wardraft_Dev_GoreShellSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_GoreShellSelfTest._Running_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Running(bool value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_GoreShellSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_GoreShellSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_GoreShellSelfTest._Running_k__BackingField = value;
		return;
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

		if ((Wardraft_Dev_GoreShellSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_00;
		}
		if ((Wardraft_Dev_GoreShellSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_02;
		}
		if (Wardraft_Dev_GoreShellSelfTest._Running_k__BackingField != false) {
			return;
		}
		pSVar1 = Wardraft_Dev_GoreShellSelfTest.Test(Wardraft_Dev_GoreShellSelfTest_TypeInfo, method);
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

	[IteratorStateMachine(typeof(GoreShellSelfTest.<Test>d__20))]
	private IEnumerator Test()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Dev_GoreShellSelfTest_<Test>d__20_TypeInfo,method);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		return __this_00;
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
		Wardraft_Dev_GoreShellSelfTest_StaticFields *pWVar4;

		Wardraft_Dev_GoreShellSelfTest._LastReport_k__BackingField = "";
		pWVar4 = Wardraft_Dev_GoreShellSelfTest_TypeInfo.static_fields;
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

