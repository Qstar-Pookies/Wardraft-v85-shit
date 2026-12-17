// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Holster
public static class GameModeRules // TypeDefIndex: 698
{
	// Fields
	public static Func<int> SpareMagsOverride; // 0x0
	public const int SpareNone = -2;

	// Properties
	public static int SpareMags { get; }

	// Methods

	public static int get_SpareMags()
	{
		bool bVar1;
		int iVar2;
		Wardraft_Interaction_HandGrabber_o *hand;
		UnityEngine_Object_o *x;
		Il2CppObject *pIVar3;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;
		System_Func_int__o *pSVar4;
		System_Collections_Generic_List_object__o *pSVar5;
		System_Collections_Generic_List_HandGrabber__o *this;
		Wardraft_Weapons_Gun_o *gun;

		pSVar4 = Wardraft_Holster_GameModeRules.SpareMagsOverride;
		if (pSVar4 != null) {
			iVar2 = (*(code *)pSVar4.invoke_impl)(pSVar4.method_code,pSVar4.method);
			return iVar2;
		}
		if ((Wardraft_Holster_AmmoPouch_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		iVar2 = Wardraft_Holster_AmmoPouch.get_Mode();
		if (iVar2 == 0) {
			return -1;
		}
		if ((Wardraft_Holster_AmmoPouch_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		iVar2 = Wardraft_Holster_AmmoPouch.get_Mode();
		if (iVar2 == 2) {
			if ((Wardraft_Interaction_HandGrabber_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			this = Wardraft_Interaction_HandGrabber.All;
			if (this != null) {
				if (this._size < 1) {
					gun = 0x0;
				}
				else {
					iVar2 = 0;
					gun = 0x0;
					do {
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar1 = UnityEngine_Object.op_Equality(gun,null);
						if (!bVar1) break;
						hand =  System_Collections_Generic_List<object>.get_Item(this,iVar2,  Method_System_Collections_Generic_List<HandGrabber>_get_Item__);
						if ((Wardraft_Holster_AmmoPouch_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(Wardraft_Holster_AmmoPouch_TypeInfo);
						}
						gun = Wardraft_Holster_AmmoPouch.HeldGun(hand);
						iVar2 = iVar2 + 1;
					} while (iVar2 < this._size);
				}
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Inequality(gun,null);
				if (!bVar1) {
					return -2;
				}
				if ((Wardraft_Holster_AmmoPouch_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Equality(gun,null);
				if (!bVar1) {
					if (0 < gun._SpareRounds_k__BackingField) {
						method_00 = extraout_x1;
						if ((Wardraft_Holster_AmmoPouch_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
							method_00 = extraout_x1_00;
						}
						iVar2 = Wardraft_Holster_AmmoPouch.RoundsPerMag(gun,method_00);
						if (iVar2 == 0) {
							return 0;
						}
						return (iVar2 + gun._SpareRounds_k__BackingField + -1) / iVar2;
					}
				}
				return 0;
			}
		}
		else {
			if ((Wardraft_Holster_AmmoPouch_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar5 =  Wardraft_Holster_AmmoPouch.Local;
			if (pSVar5 != null) {
				if (0 < pSVar5._size) {
					if ((Wardraft_Holster_AmmoPouch_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						pSVar5 =  Wardraft_Holster_AmmoPouch.Local;
						if (pSVar5 == null) goto LAB_0287f5d8;
					}
					x =  System_Collections_Generic_List<object>.get_Item(pSVar5,0, Method_System_Collections_Generic_List<AmmoPouch>_get_Item__);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					bVar1 = UnityEngine_Object.op_Inequality(x,null);
					if (bVar1) {
						if ((Wardraft_Holster_AmmoPouch_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pSVar5 =  Wardraft_Holster_AmmoPouch.Local;
						if ((pSVar5 != null) && (pIVar3 = System_Collections_Generic_List<object>.get_Item(pSVar5,0, Method_System_Collections_Generic_List<AmmoPouch>_get_Item__), pIVar3 != null)) {
							return *(int *)((long)&pIVar3[2].monitor + 4);
						}
						goto LAB_0287f5d8;
					}
				}
				return 0;
			}
		}
		LAB_0287f5d8:
		ThrowNullReferenceException();
	}
}

