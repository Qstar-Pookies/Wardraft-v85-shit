// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
public class OculusAudio // TypeDefIndex: 16
{
	// Methods

	[RuntimeInitializeOnLoadMethod(1)]
	public static void InitAudio()
	{
		MethodInfo *pMVar1;
		bool bVar2;
		UnityEngine_GameObject_o *this;
		System_Type_o *pSVar3;
		undefined8 uVar4;
		long lVar5;
		long lVar6;
		longlong *plVar7;
		OculusVisualizerComponent_o *x;
		long lVar8;
		System_RuntimeTypeHandle_o handle;

		x = OculusVisualizerComponent.Singleton;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Equality(x,null);
		if (!bVar2) {
			return;
		}
		this = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
		UnityEngine_GameObject.ctor(this,"PhotonNetworkingClient");
		pMVar1 = Method_UnityEngine_GameObject_AddComponent<OculusVisualizerComponent>__;
		plVar7 = *(longlong **) (Method_UnityEngine_GameObject_AddComponent<OculusVisualizerComponent>__ + 0x38);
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
		uVar4 = FUN_054637c4(this,pSVar3,0);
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

	public void .ctor()
	{
		return;
	}
}

