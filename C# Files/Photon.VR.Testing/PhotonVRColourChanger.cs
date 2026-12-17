// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Photon.VR.Testing
public class PhotonVRColourChanger : MonoBehaviour // TypeDefIndex: 1974
{
	// Fields
	public Color Colour; // 0x20

	// Methods

	public void ChangeColour(Color Colour)
	{
		bool bVar1;
		Il2CppObject *obj;
		System_String_o *value;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		Wardraft_Network_FusionSession_o *pWVar2;
		Wardraft_Network_NetworkedPlayer_o *pWVar3;
		float fStack_60;
		float fStack_5c;
		float fStack_58;
		float fStack_54;

		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Network_FusionSession_TypeInfo,method);
			method = extraout_x1_01;
		}
		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Network_FusionSession_TypeInfo,method);
		}
		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar2 = Wardraft_Network_FusionSession._Main_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar2,null);
		if (bVar1) {
			if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar2 = Wardraft_Network_FusionSession._Main_k__BackingField;
			if (pWVar2 == null) goto LAB_0275b720;
			(pWVar2.Colour).r = Colour.r;
			(pWVar2.Colour).g = Colour.g;
			(pWVar2.Colour).b = Colour.b;
			(pWVar2.Colour).a = Colour.a;
		}
		fStack_60 = Colour.r;
		fStack_5c = Colour.g;
		fStack_58 = Colour.b;
		fStack_54 = Colour.a;
		obj = func_0x02600b74(UnityEngine_Color_TypeInfo,&fStack_60);
		value = UnityEngine_JsonUtility.ToJson(obj);
		UnityEngine_PlayerPrefs.SetString("Colour",value);
		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar2 = Wardraft_Network_FusionSession._Main_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar2,null);
		if (bVar1) {
			if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar2 = Wardraft_Network_FusionSession._Main_k__BackingField;
			if (pWVar2 == null) {
		LAB_0275b720:
				ThrowNullReferenceException();
			}
			pWVar3 = pWVar2.LocalPlayer;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(pWVar3,null);
			if (bVar1) {
				if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar2 = Wardraft_Network_FusionSession._Main_k__BackingField;
				if ((pWVar2 == null) || (pWVar3 = pWVar2.LocalPlayer, pWVar3 == null)) goto LAB_0275b720;
				Wardraft_Network_NetworkedPlayer.PushPlayerValues(pWVar3);
			}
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

