// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
[Serializable]
public class PhotonVRCosmeticsChanger.PhotonVRCosmeticTest // TypeDefIndex: 1975
{
	// Fields
	public string SlotName; // 0x10
	public string Cosmetic; // 0x18

	// Methods

	public void .ctor()
	{
		return;
	}
}

// Namespace: Photon.VR.Testing
public class PhotonVRCosmeticsChanger : MonoBehaviour // TypeDefIndex: 1976
{
	// Fields
	public List<PhotonVRCosmeticsChanger.PhotonVRCosmeticTest> Cosmetics; // 0x20

	// Methods

	public void ChangeCosmetics(Dictionary<string, string> Cosmetics)
	{
		long lVar1;
		bool bVar2;
		System_Collections_Generic_Dictionary_string__string__o **ppSVar3;
		ulong uVar4;
		System_String_o *str;
		undefined8 extraout_x1;
		undefined8 extraout_x1_00;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *extraout_x1_01;
		undefined8 uVar5;
		MethodInfo *pMVar6;
		Wardraft_Network_NetworkedPlayer_o *pWVar7;
		Wardraft_Network_FusionSession_o *pWVar8;
		Fusion_NetworkObject_o *pFVar9;
		Fusion_NetworkRunner_o *exists;
		Fusion_NetworkString__32__o FStack_158;
		undefined1 auStack_d0 [136];
		long lStack_48;

		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		uVar5 = 0;
		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			uVar5 = extraout_x1_00;
		}
		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar8 = Wardraft_Network_FusionSession._Main_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar2 = UnityEngine_Object.op_Equality(pWVar8,null);
		if (bVar2) {
			return;
		}
		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar8 = Wardraft_Network_FusionSession._Main_k__BackingField;
		if (pWVar8 != null) {
			ppSVar3 = &pWVar8._Cosmetics_k__BackingField;
			*ppSVar3 = Cosmetics;
			func_0x026009b8(ppSVar3,Cosmetics);
			Photon_VR_Saving_PhotonVRValueSaver.SaveDictionary("Cosmetics",Cosmetics);
			if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar8 = Wardraft_Network_FusionSession._Main_k__BackingField;
			if (pWVar8 != null) {
				pWVar7 = pWVar8.LocalPlayer;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Object.op_Inequality(pWVar7,null);
				if (!bVar2) {
					return;
				}
				if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar8 = Wardraft_Network_FusionSession._Main_k__BackingField;
				if ((pWVar8 != null) && (pWVar7 = pWVar8.LocalPlayer, pWVar7 != null)) {
					lVar1 = tpidr_el0;
					lStack_48 = *(long *)(lVar1 + 0x28);
					pFVar9 = pWVar7._object;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar2 = UnityEngine_Object.op_Equality(pFVar9,null);
					if (!bVar2) {
						pFVar9 = pWVar7._object;
						if (pFVar9 == null) {
		LAB_0277f6d0:
							ThrowNullReferenceException();
						}
						exists = pFVar9._runner;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar2 = UnityEngine_Object.op_Implicit(exists);
						if (bVar2) {
							if (pFVar9._runner == null) goto LAB_0277f6d0;
							uVar4 = func_0x026bdfb8(pFVar9._runner,pFVar9,0);
							if (((((uVar4 & 1) != 0) && (pFVar9 = pWVar7._object, pFVar9 != null)) && (((byte)pFVar9.RuntimeFlags >> 1 & 1) == 0)) && (uVar4 = func_0x02763d4c(pFVar9,0), (uVar4 & 1) != 0)) {
								if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								pWVar8 = Wardraft_Network_FusionSession._Main_k__BackingField;
								str = UnityEngine_PlayerPrefs.GetString("Username");
								Fusion_NetworkString<_32>.op_Implicit(str,Method_Fusion_NetworkString<_32>_op_Implicit__);
								pMVar6 = 0x84;
								func_0x05699ae0(&FStack_158,auStack_d0);
								Wardraft_Network_NetworkedPlayer.set_NetName(pWVar7,&FStack_158,pMVar6);
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar2 = UnityEngine_Object.op_Inequality(pWVar8,null);
								pMVar6 = method_00;
								if (bVar2) {
									if (pWVar8 == null) goto LAB_0277f6d0;
									Wardraft_Network_NetworkedPlayer.set_NetColour(pWVar7,pWVar8.Colour,method_00);
									*(undefined8 *)&(pWVar7._NetMetaId)._data._data31 = 0;
									func_0x026009b8(&(pWVar7._NetMetaId)._data._data31,0);
									Wardraft_Network_NetworkedPlayer.WriteCosmetics(pWVar7,method_01);
									pMVar6 = extraout_x1_01;
								}
								Wardraft_Network_NetworkedPlayer.RefreshPlayerValues(pWVar7,pMVar6);
							}
						}
					}
					if (*(long *)(lVar1 + 0x28) != lStack_48) {
						FUN_05699c00();
					}
					return;
				}
			}
		}
		ThrowNullReferenceException();
	}

	public void .ctor()
	{
		System_Collections_Generic_List_PhotonVRCosmeticsChanger_PhotonVRCosmeticTest__o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(System_Collections_Generic_List<PhotonVRCosmeticsChanger_PhotonVRCosmeticTest>_TypeInfo,method);
		System_Collections_Generic_List<object>.ctor(__this_00,  Method_System_Collections_Generic_List<PhotonVRCosmeticsChanger_PhotonVRCosmeticTest>__ctor__);
		this.Cosmetics = __this_00;
		func_0x026009b8(&this.Cosmetics,__this_00);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}
}

