// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Audio
public static class DopplerGuard // TypeDefIndex: 1915
{
	// Methods

	[RuntimeInitializeOnLoadMethod(0)]
	private static void Init()
	{
		uint uVar1;
		UnityEngine_Events_UnityAction_T0__T1__o *pUVar2;
		System_Object_array *pSVar3;
		UnityEngine_AudioSource_o *this;
		uint uVar4;
		float fVar5;

		pUVar2 =  func_0x02600c80(UnityEngine_Events_UnityAction<Scene,_LoadSceneMode>_TypeInfo);
		UnityEngine_Events_UnityAction<Scene,_Int32Enum>.ctor(pUVar2,0x0,(longlong)Method_Wardraft_Audio_DopplerGuard_OnLoaded__, 0x0);
		if ((UnityEngine_SceneManagement_SceneManager_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		UnityEngine_SceneManagement_SceneManager.remove_sceneLoaded(pUVar2);
		pUVar2 =  func_0x02600c80(UnityEngine_Events_UnityAction<Scene,_LoadSceneMode>_TypeInfo);
		UnityEngine_Events_UnityAction<Scene,_Int32Enum>.ctor(pUVar2,0x0,(longlong)Method_Wardraft_Audio_DopplerGuard_OnLoaded__, 0x0);
		UnityEngine_SceneManagement_SceneManager.add_sceneLoaded(pUVar2);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar3 = UnityEngine_Object.FindObjectsOfType<object>(true, Method_UnityEngine_Object_FindObjectsOfType<AudioSource>__);
		if (pSVar3 != null) {
			uVar1 = (uint)pSVar3.Length;
			if (0 < (int)uVar1) {
				uVar4 = 0;
				do {
					this = pSVar3[(int)uVar4];
					if (this == null) goto LAB_02c7f518;
					fVar5 = UnityEngine_AudioSource.get_dopplerLevel(this);
					if (fVar5 != 0.0) {
						UnityEngine_AudioSource.set_dopplerLevel(this,0.0);
					}
					uVar1 = (uint)pSVar3.Length;
					uVar4 = uVar4 + 1;
				} while ((int)uVar4 < (int)uVar1);
			}
			return;
		}
		LAB_02c7f518:
		ThrowNullReferenceException();
	}

	private static void OnLoaded(Scene s, LoadSceneMode m)
	{
		uint uVar1;
		System_Object_array *pSVar2;
		int iVar3;
		UnityEngine_AudioSource_o *this;
		uint uVar4;
		float fVar5;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar2 = UnityEngine_Object.FindObjectsOfType<object>(true, Method_UnityEngine_Object_FindObjectsOfType<AudioSource>__);
		if (pSVar2 != null) {
			uVar1 = (uint)pSVar2.Length;
			if ((int)uVar1 < 1) {
				iVar3 = 0;
			}
			else {
				uVar4 = 0;
				iVar3 = 0;
				do {
					this = pSVar2[(int)uVar4];
					if (this == null) goto LAB_02c7f518;
					fVar5 = UnityEngine_AudioSource.get_dopplerLevel(this);
					if (fVar5 != 0.0) {
						UnityEngine_AudioSource.set_dopplerLevel(this,0.0);
						iVar3 = iVar3 + 1;
					}
					uVar1 = (uint)pSVar2.Length;
					uVar4 = uVar4 + 1;
				} while ((int)uVar4 < (int)uVar1);
			}
			return iVar3;
		}
		LAB_02c7f518:
		ThrowNullReferenceException();
	}

	public static int ZeroAll()
	{
		uint uVar1;
		System_Object_array *pSVar2;
		int iVar3;
		UnityEngine_AudioSource_o *this;
		uint uVar4;
		float fVar5;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar2 = UnityEngine_Object.FindObjectsOfType<object>(true, Method_UnityEngine_Object_FindObjectsOfType<AudioSource>__);
		if (pSVar2 != null) {
			uVar1 = (uint)pSVar2.Length;
			if ((int)uVar1 < 1) {
				iVar3 = 0;
			}
			else {
				uVar4 = 0;
				iVar3 = 0;
				do {
					this = pSVar2[(int)uVar4];
					if (this == null) goto LAB_02c7f518;
					fVar5 = UnityEngine_AudioSource.get_dopplerLevel(this);
					if (fVar5 != 0.0) {
						UnityEngine_AudioSource.set_dopplerLevel(this,0.0);
						iVar3 = iVar3 + 1;
					}
					uVar1 = (uint)pSVar2.Length;
					uVar4 = uVar4 + 1;
				} while ((int)uVar4 < (int)uVar1);
			}
			return iVar3;
		}
		LAB_02c7f518:
		ThrowNullReferenceException();
	}
}

