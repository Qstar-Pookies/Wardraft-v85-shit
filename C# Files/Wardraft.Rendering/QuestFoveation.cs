// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
[CompilerGenerated]
private sealed class QuestFoveation.<Start>d__5 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 204
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public QuestFoveation <>4__this; // 0x20
	private float <until>5__2; // 0x28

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
		Wardraft_Rendering_QuestFoveation_c *method_00;
		UnityEngine_Object_o *obj;
		MethodInfo *extraout_x1;
		Wardraft_Rendering_QuestFoveation_o *__this_00;
		float fVar3;

		iVar1 = this.__1__state;
		if (iVar1 == 2) {
			this.__1__state = -1;
			__this_00 = this.__4__this;
			method_00 = Wardraft_Rendering_QuestFoveation_TypeInfo;
			if ((Wardraft_Rendering_QuestFoveation_TypeInfo._2).cctor_finished == 0) {
				method_00 =  func_0x02600b6c(Wardraft_Rendering_QuestFoveation_TypeInfo,method);
			}
			Wardraft_Rendering_QuestFoveation.Apply(method_00);
			obj =  UnityEngine_Component.get_gameObject(__this_00);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			UnityEngine_Object.Destroy(obj);
		LAB_02aa1d58:
			bVar2 = false;
		}
		else {
			if (iVar1 == 1) {
				this.__1__state = -1;
			}
			else {
				if (iVar1 != 0) goto LAB_02aa1d58;
				this.__1__state = -1;
				fVar3 = UnityEngine_Time.get_realtimeSinceStartup();
				this._until_5__2 = fVar3 + 30.0;
			}
			bVar2 = UnityEngine_XR_XRSettings.get_isDeviceActive();
			if ((bVar2) || (fVar3 = UnityEngine_Time.get_realtimeSinceStartup(), this._until_5__2 <= fVar3)) {
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				this.__1__state = 2;
				bVar2 = true;
			}
			else {
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				bVar2 = true;
				this.__1__state = 1;
			}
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Rendering_QuestFoveation_<Start>d__5_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: Wardraft.Rendering
public class QuestFoveation : MonoBehaviour // TypeDefIndex: 205
{
	// Fields
	public const int MaxLevel = 3;
	private static int levelOverride; // 0x0

	// Methods

	public static void SetOverride(int level)
	{
		bool bVar1;
		int iVar2;
		Il2CppObject *pIVar3;
		System_String_o *pSVar4;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;

		if ((Wardraft_Rendering_QuestFoveation_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Rendering_QuestFoveation_TypeInfo,method);
			method = extraout_x1_00;
		}
		Wardraft_Rendering_QuestFoveation.levelOverride = level;
		if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Application_TypeInfo,method);
		}
		iVar2 = UnityEngine_Application.get_platform();
		if ((iVar2 == 0xb) && (bVar1 = UnityEngine_XR_XRSettings.get_isDeviceActive(), bVar1)) {
			if ((Wardraft_Rendering_QuestFoveation_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (Wardraft_Rendering_QuestFoveation.levelOverride < 0) {
				Unity_XR_Oculus_Utils.set_foveatedRenderingLevel(3);
				Unity_XR_Oculus_Utils.set_useDynamicFoveatedRendering(true);
				Unity_XR_Oculus_Utils.get_foveatedRenderingLevel();
				pIVar3 = func_0x02600b74(int_TypeInfo,&stack0xffffffffffffffe8);
				pSVar4 = System_String.Format("[QuestFoveation] dynamic FFR on, max level {0}",pIVar3);
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				UnityEngine_Debug.Log(pSVar4);
			}
			else {
				Unity_XR_Oculus_Utils.set_useDynamicFoveatedRendering(false);
				if ((Wardraft_Rendering_QuestFoveation_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Unity_XR_Oculus_Utils.set_foveatedRenderingLevel(Wardraft_Rendering_QuestFoveation.levelOverride);
				Unity_XR_Oculus_Utils.get_foveatedRenderingLevel();
				pIVar3 = func_0x02600b74(int_TypeInfo,&stack0xffffffffffffffec);
				pSVar4 = System_String.Format("[QuestFoveation] fixed FFR level {0} (scene override)",pIVar3);
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				UnityEngine_Debug.Log(pSVar4);
			}
		}
		return;
	}

	[RuntimeInitializeOnLoadMethod(0)]
	private static void Boot()
	{
		MethodInfo *pMVar1;
		int iVar2;
		UnityEngine_Object_o *target;
		System_Type_o *pSVar3;
		undefined8 uVar4;
		long lVar5;
		long lVar6;
		longlong *plVar7;
		long lVar8;
		System_RuntimeTypeHandle_o handle;

		if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		iVar2 = UnityEngine_Application.get_platform();
		if (iVar2 != 0xb) {
			return;
		}
		target = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
		UnityEngine_GameObject.ctor(target,"[QuestFoveation]");
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		UnityEngine_Object.DontDestroyOnLoad(target);
		pMVar1 = Method_UnityEngine_GameObject_AddComponent<QuestFoveation>__;
		plVar7 = *(longlong **)(Method_UnityEngine_GameObject_AddComponent<QuestFoveation>__ + 0x38);
		if (plVar7 == (longlong *)0x0) {
			func_0x02600a0c(&System_Type_TypeInfo);
			plVar7 = *(longlong **)(pMVar1 + 0x38);
			if (plVar7 == (longlong *)0x0) {
				func_0x025e3510(pMVar1);
				plVar7 = *(longlong **)(pMVar1 + 0x38);
			}
		}
		handle.value = *plVar7;
		if ((System_Type_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar3 = System_Type.GetTypeFromHandle(handle);
		uVar4 = FUN_054637c4(target,pSVar3,0);
		lVar6 = *(long *)(*(long *)(pMVar1 + 0x38) + 8);
		if ((*(byte *)(lVar6 + 0x135) & 1) == 0) {
			lVar6 = func_0x025e34b4(lVar6);
		}
		lVar6 = func_0x02600b70(uVar4,lVar6);
		lVar8 = *(long *)(*(long *)(pMVar1 + 0x38) + 8);
		if ((*(byte *)(lVar8 + 0x135) & 1) == 0) {
			lVar8 = func_0x025e34b4(lVar8);
		}
		if ((lVar6 != 0) && (lVar5 = func_0x02600b70(lVar6,lVar8), lVar5 == 0)) {
			ThrowInvalidCastException(lVar6,lVar8);
		}
		return;
	}

	private static void Apply()
	{
		bool bVar1;
		int iVar2;
		Il2CppObject *pIVar3;
		System_String_o *pSVar4;
		int iStack_18;
		int iStack_14;

		if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		iVar2 = UnityEngine_Application.get_platform();
		if ((iVar2 == 0xb) && (bVar1 = UnityEngine_XR_XRSettings.get_isDeviceActive(), bVar1)) {
			if ((Wardraft_Rendering_QuestFoveation_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (Wardraft_Rendering_QuestFoveation.levelOverride < 0) {
				Unity_XR_Oculus_Utils.set_foveatedRenderingLevel(3);
				Unity_XR_Oculus_Utils.set_useDynamicFoveatedRendering(true);
				iStack_18 = Unity_XR_Oculus_Utils.get_foveatedRenderingLevel();
				pIVar3 = func_0x02600b74(int_TypeInfo,&iStack_18);
				pSVar4 = System_String.Format("[QuestFoveation] dynamic FFR on, max level {0}",pIVar3);
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				UnityEngine_Debug.Log(pSVar4);
			}
			else {
				Unity_XR_Oculus_Utils.set_useDynamicFoveatedRendering(false);
				if ((Wardraft_Rendering_QuestFoveation_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Unity_XR_Oculus_Utils.set_foveatedRenderingLevel(Wardraft_Rendering_QuestFoveation.levelOverride);
				iStack_14 = Unity_XR_Oculus_Utils.get_foveatedRenderingLevel();
				pIVar3 = func_0x02600b74(int_TypeInfo,&iStack_14);
				pSVar4 = System_String.Format("[QuestFoveation] fixed FFR level {0} (scene override)",pIVar3);
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				UnityEngine_Debug.Log(pSVar4);
			}
		}
		return;
	}

	[IteratorStateMachine(typeof(QuestFoveation.<Start>d__5))]
	private IEnumerator Start()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Rendering_QuestFoveation_<Start>d__5_TypeInfo,method);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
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
		Wardraft_Rendering_QuestFoveation.levelOverride = -1;
		return;
	}
}

