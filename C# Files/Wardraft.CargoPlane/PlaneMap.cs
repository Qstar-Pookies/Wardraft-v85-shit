// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.CargoPlane
public class PlaneMap : MonoBehaviour // TypeDefIndex: 303
{
	// Fields
	private Func<bool> voiceHook; // 0x20

	// Methods

	private void OnEnable()
	{
		bool bVar1;
		int iVar2;
		Il2CppObject *pIVar3;
		System_String_o *pSVar4;
		System_Func_bool__o *__this_00;
		undefined8 extraout_x1;
		undefined8 extraout_x1_00;
		MethodInfo *extraout_x1_01;
		undefined8 uVar5;
		System_Func_bool__o **ppSVar6;

		if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Application_TypeInfo,method);
		}
		bVar1 = UnityEngine_Application.get_isPlaying();
		if (bVar1) {
			__this_00 = func_0x02600c80(System_Func<bool>_TypeInfo);
			System_Func<bool>.ctor(__this_00,0x0, (longlong)Method_Wardraft_CargoPlane_PlaneMap_AlwaysOn__,null);
			ppSVar6 = &this.voiceHook;
			*ppSVar6 = __this_00;
			func_0x026009b8(ppSVar6,__this_00);
			Wardraft_Voice_VoiceSpeakerSetup.GlobalVoice = *ppSVar6;
			func_0x026009b8();
			UnityEngine_Shader.SetGlobalFloat("_PlaneRampOpen",0.0);
			if ((Wardraft_Rendering_QuestFoveation_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			uVar5 = 0;
			if ((Wardraft_Rendering_QuestFoveation_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				uVar5 = extraout_x1_00;
			}
			Wardraft_Rendering_QuestFoveation.levelOverride = 0;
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
		return;
	}

	private void OnDisable()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		System_Func_bool__o **ppSVar4;
		MethodInfo *extraout_x1;

		if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Application_TypeInfo,method);
		}
		bVar3 = UnityEngine_Application.get_isPlaying();
		if (bVar3) {
			if ((Wardraft_Rendering_QuestFoveation_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Rendering_QuestFoveation.SetOverride(-1);
			ppSVar4 = &this.voiceHook;
			bVar3 = System_Delegate.op_Equality( Wardraft_Voice_VoiceSpeakerSetup.GlobalVoice, *ppSVar4);
			if (bVar3) {
				ppSVar4 = &Wardraft_Voice_VoiceSpeakerSetup.GlobalVoice;
				*ppSVar4 = 0x0;
			}
			else {
				*ppSVar4 = 0x0;
			}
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
		return;
	}

	private void Update()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		System_Func_bool__o **ppSVar4;

		if ((this.voiceHook != null) && (ppSVar4 = &Wardraft_Voice_VoiceSpeakerSetup.GlobalVoice, *ppSVar4 == null)) {
			*ppSVar4 = this.voiceHook;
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
		return;
	}

	private static bool AlwaysOn()
	{
		return true;
	}

	public void .ctor()
	{
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}
}

