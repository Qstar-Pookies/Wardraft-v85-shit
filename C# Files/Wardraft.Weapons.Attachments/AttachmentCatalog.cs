// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Weapons.Attachments
public static class AttachmentCatalog // TypeDefIndex: 154
{
	// Fields
	public const float SuppressedRange = 18;
	private static readonly AttachmentId[] None; // 0x0
	private static readonly Dictionary<string, GunSpec> specs; // 0x8
	public static readonly List<GunSpec> Ordered; // 0x10
	private const AttachmentId R = 10;
	private const AttachmentId RD = 1;
	private const AttachmentId HO = 2;
	private const AttachmentId S25 = 12;
	private const AttachmentId SUP = 4;
	private const AttachmentId FH = 13;
	private const AttachmentId CMP = 14;
	private const AttachmentId VG = 17;

	// Methods

	private static void .cctor()
	{
		int iVar1;
		Wardraft_Weapons_Attachments_AttachmentId_array *pWVar2;
		System_Collections_Generic_Dictionary_object__object__o *this;
		System_Collections_Generic_Dictionary_string__GunSpec__o **ppSVar3;
		System_Collections_Generic_List_object__o *__this_00;
		System_Collections_Generic_List_GunSpec__o **ppSVar4;
		Wardraft_Weapons_Attachments_AttachmentId_array *pWVar5;
		Wardraft_Weapons_Attachments_AttachmentId_array *pWVar6;
		MethodInfo *in_stack_ffffffffffffff90;

		pWVar2 =  func_0x02600adc(Wardraft_Weapons_Attachments_AttachmentId___TypeInfo,0);
		Wardraft_Weapons_Attachments_AttachmentCatalog.None = pWVar2;
		func_0x026009b8(Wardraft_Weapons_Attachments_AttachmentCatalog_TypeInfo.static_fields,pWVar2);
		this =  func_0x02600c80(System_Collections_Generic_Dictionary<string,_GunSpec>_TypeInfo);
		System_Collections_Generic_Dictionary<object,_object>.ctor(this, Method_System_Collections_Generic_Dictionary<string,_GunSpec>__ctor__);
		ppSVar3 = &Wardraft_Weapons_Attachments_AttachmentCatalog.specs;
		*ppSVar3 = this;
		func_0x026009b8(ppSVar3,this);
		__this_00 =  func_0x02600c80(System_Collections_Generic_List<GunSpec>_TypeInfo);
		System_Collections_Generic_List<object>.ctor(__this_00,Method_System_Collections_Generic_List<GunSpec>__ctor__);
		ppSVar4 = &Wardraft_Weapons_Attachments_AttachmentCatalog.Ordered;
		*ppSVar4 = __this_00;
		func_0x026009b8(ppSVar4,__this_00);
		pWVar2 =  func_0x02600adc(Wardraft_Weapons_Attachments_AttachmentId___TypeInfo,2);
		if (pWVar2 != null) {
			iVar1 = (int)pWVar2.Length;
			if ((iVar1 != 0) && (pWVar2[0] = 10, iVar1 != 1)) {
				pWVar2[1] = 1;
				pWVar5 =  func_0x02600adc(Wardraft_Weapons_Attachments_AttachmentId___TypeInfo,2);
				if (pWVar5 == null) goto LAB_028d1b08;
				iVar1 = (int)pWVar5.Length;
				if ((iVar1 != 0) && (pWVar5[0] = 4, iVar1 != 1)) {
					pWVar5[1] = 0xe;
					Wardraft_Weapons_Attachments_AttachmentCatalog.Add("PistolData","OG PISTOL",0,false,pWVar2,pWVar5, Wardraft_Weapons_Attachments_AttachmentCatalog.None, false,in_stack_ffffffffffffff90);
					pWVar2 =  func_0x02600adc(Wardraft_Weapons_Attachments_AttachmentId___TypeInfo,2);
					if (pWVar2 == null) goto LAB_028d1b08;
					iVar1 = (int)pWVar2.Length;
					if ((iVar1 != 0) && (pWVar2[0] = 10, iVar1 != 1)) {
						pWVar2[1] = 1;
						pWVar5 =  func_0x02600adc(Wardraft_Weapons_Attachments_AttachmentId___TypeInfo,3);
						System_Runtime_CompilerServices_RuntimeHelpers.InitializeArray(pWVar5, _Field_<PrivateImplementationDetails>_89BCF99F9EFAE1BBA3FA9A3C0C3470D32C0F7D17A2D13B574370A365803BF883);
						Wardraft_Weapons_Attachments_AttachmentCatalog.Add("TEC9Data","TEC-9",1,true,pWVar2,pWVar5, Wardraft_Weapons_Attachments_AttachmentCatalog.None, false,in_stack_ffffffffffffff90);
						pWVar2 =  func_0x02600adc(Wardraft_Weapons_Attachments_AttachmentId___TypeInfo,4);
						System_Runtime_CompilerServices_RuntimeHelpers.InitializeArray(pWVar2, _Field_<PrivateImplementationDetails>_0B6A994536E34DCD28CF3D85C1582ABCEE557DB02360DB7485A89B8A81C7D092);
						pWVar5 =  func_0x02600adc(Wardraft_Weapons_Attachments_AttachmentId___TypeInfo,3);
						System_Runtime_CompilerServices_RuntimeHelpers.InitializeArray(pWVar5, _Field_<PrivateImplementationDetails>_89BCF99F9EFAE1BBA3FA9A3C0C3470D32C0F7D17A2D13B574370A365803BF883);
						pWVar6 =  func_0x02600adc(Wardraft_Weapons_Attachments_AttachmentId___TypeInfo,1);
						if (pWVar6 == null) goto LAB_028d1b08;
						if ((int)pWVar6.Length != 0) {
							pWVar6[0] = 0x11;
							Wardraft_Weapons_Attachments_AttachmentCatalog.Add("Taiga39Data","JRACO",4,true,pWVar2,pWVar5,pWVar6,false,in_stack_ffffffffffffff90);
							pWVar2 =  func_0x02600adc(Wardraft_Weapons_Attachments_AttachmentId___TypeInfo,4);
							System_Runtime_CompilerServices_RuntimeHelpers.InitializeArray(pWVar2, _Field_<PrivateImplementationDetails>_0B6A994536E34DCD28CF3D85C1582ABCEE557DB02360DB7485A89B8A81C7D092);
							pWVar5 =  func_0x02600adc(Wardraft_Weapons_Attachments_AttachmentId___TypeInfo,3);
							System_Runtime_CompilerServices_RuntimeHelpers.InitializeArray(pWVar5, _Field_<PrivateImplementationDetails>_89BCF99F9EFAE1BBA3FA9A3C0C3470D32C0F7D17A2D13B574370A365803BF883);
							pWVar6 =  func_0x02600adc(Wardraft_Weapons_Attachments_AttachmentId___TypeInfo,1);
							if (pWVar6 == null) goto LAB_028d1b08;
							if ((int)pWVar6.Length != 0) {
								pWVar6[0] = 0x11;
								Wardraft_Weapons_Attachments_AttachmentCatalog.Add("MartenC5Data","C5",3,false,pWVar2,pWVar5,pWVar6, false,in_stack_ffffffffffffff90);
								pWVar2 =  func_0x02600adc(Wardraft_Weapons_Attachments_AttachmentId___TypeInfo,2);
								if (pWVar2 == null) goto LAB_028d1b08;
								iVar1 = (int)pWVar2.Length;
								if ((iVar1 != 0) && (pWVar2[0] = 10, iVar1 != 1)) {
									pWVar2[1] = 1;
									pWVar5 =  func_0x02600adc(Wardraft_Weapons_Attachments_AttachmentId___TypeInfo,3);
									System_Runtime_CompilerServices_RuntimeHelpers.InitializeArray(pWVar5, _Field_<PrivateImplementationDetails>_89BCF99F9EFAE1BBA3FA9A3C0C3470D32C0F7D17A2D13B574370A365803BF883);
									Wardraft_Weapons_Attachments_AttachmentCatalog.Add("StoatA2Data","18C",1,true,pWVar2,pWVar5, Wardraft_Weapons_Attachments_AttachmentCatalog. None,true,in_stack_ffffffffffffff90);
									pWVar2 =  func_0x02600adc(Wardraft_Weapons_Attachments_AttachmentId___TypeInfo,3);
									System_Runtime_CompilerServices_RuntimeHelpers.InitializeArray(pWVar2, _Field_<PrivateImplementationDetails>_5FECE03A6D0CF50AF31FB93C8643ADEDDCC1F57AAE2F500793717C5DD489445E);
									pWVar5 =  func_0x02600adc(Wardraft_Weapons_Attachments_AttachmentId___TypeInfo,3);
									System_Runtime_CompilerServices_RuntimeHelpers.InitializeArray(pWVar5, _Field_<PrivateImplementationDetails>_89BCF99F9EFAE1BBA3FA9A3C0C3470D32C0F7D17A2D13B574370A365803BF883);
									Wardraft_Weapons_Attachments_AttachmentCatalog.Add("WrenPDWData","PD7",2,true,pWVar2,pWVar5, Wardraft_Weapons_Attachments_AttachmentCatalog. None,true,in_stack_ffffffffffffff90);
									pWVar2 =  func_0x02600adc(Wardraft_Weapons_Attachments_AttachmentId___TypeInfo,3);
									System_Runtime_CompilerServices_RuntimeHelpers.InitializeArray(pWVar2, _Field_<PrivateImplementationDetails>_5FECE03A6D0CF50AF31FB93C8643ADEDDCC1F57AAE2F500793717C5DD489445E);
									pWVar5 =  func_0x02600adc(Wardraft_Weapons_Attachments_AttachmentId___TypeInfo,3);
									System_Runtime_CompilerServices_RuntimeHelpers.InitializeArray(pWVar5, _Field_<PrivateImplementationDetails>_89BCF99F9EFAE1BBA3FA9A3C0C3470D32C0F7D17A2D13B574370A365803BF883);
									Wardraft_Weapons_Attachments_AttachmentCatalog.Add("Hornet50Data","P60",2,true,pWVar2,pWVar5, Wardraft_Weapons_Attachments_AttachmentCatalog. None,true,in_stack_ffffffffffffff90);
									pWVar5 = Wardraft_Weapons_Attachments_AttachmentCatalog. None;
									pWVar2 =  func_0x02600adc(Wardraft_Weapons_Attachments_AttachmentId___TypeInfo,2);
									if (pWVar2 == null) goto LAB_028d1b08;
									iVar1 = (int)pWVar2.Length;
									if ((iVar1 != 0) && (pWVar2[0] = 4, iVar1 != 1)) {
										pWVar2[1] = 0xe;
										Wardraft_Weapons_Attachments_AttachmentCatalog.Add("Osprey50Data","OSPREY 50",5,false,pWVar5,pWVar2, Wardraft_Weapons_Attachments_AttachmentCatalog_TypeInfo.static_fields .None,false,in_stack_ffffffffffffff90);
										pWVar2 =  func_0x02600adc(Wardraft_Weapons_Attachments_AttachmentId___TypeInfo,2);
										if (pWVar2 == null) goto LAB_028d1b08;
										iVar1 = (int)pWVar2.Length;
										if ((iVar1 != 0) && (pWVar2[0] = 10, iVar1 != 1)) {
											pWVar2[1] = 1;
											pWVar5 = Wardraft_Weapons_Attachments_AttachmentCatalog_TypeInfo.static_fields .None;
											Wardraft_Weapons_Attachments_AttachmentCatalog.Add("BadgerData","REVOLVER",6,false,pWVar2,pWVar5, pWVar5,false,in_stack_ffffffffffffff90);
											pWVar2 =  func_0x02600adc(Wardraft_Weapons_Attachments_AttachmentId___TypeInfo,3);
											System_Runtime_CompilerServices_RuntimeHelpers.InitializeArray(pWVar2, _Field_<PrivateImplementationDetails>_5FECE03A6D0CF50AF31FB93C8643ADEDDCC1F57AAE2F500793717C5DD489445E);
											pWVar5 = Wardraft_Weapons_Attachments_AttachmentCatalog_TypeInfo.static_fields .None;
											Wardraft_Weapons_Attachments_AttachmentCatalog.Add("Harrow12Data","WREN 12",7,false,pWVar2,pWVar5, pWVar5,false,in_stack_ffffffffffffff90);
											return;
										}
									}
								}
							}
						}
					}
				}
			}
			ThrowIndexOutOfRangeException();
		}
		LAB_028d1b08:
		ThrowNullReferenceException();
	}

	private static void Add(string data, string display, GunClass kind, bool auto, AttachmentId[] optics, AttachmentId[] muzzles, AttachmentId[] grips, bool fireSwitch = False)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Il2CppObject *pIVar4;
		System_String_o *extraout_x1;

		pIVar4 = func_0x02600c80(Wardraft_Weapons_Attachments_GunSpec_TypeInfo,display);
		System_Object.ctor(pIVar4);
		if (pIVar4 != null) {
			pIVar4 = pIVar4 + 1;
			pIVar4.klass = data;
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

	public static bool HasModel(AttachmentId id)
	{
		return id != 0 && id != 0x12;
	}

	public static GunSpec Find(string dataName)
	{
		bool bVar1;
		int length;
		System_Collections_Generic_Dictionary_object__object__o *this;
		Wardraft_Weapons_Attachments_GunSpec_o *pWStack_18;

		pWStack_18 = 0x0;
		bVar1 = System_String.IsNullOrEmpty(dataName);
		if (bVar1) {
			return 0x0;
		}
		if (dataName != null) {
			length = System_String.IndexOf(dataName,0x40);
			if (-1 < length) {
				dataName = System_String.Substring(dataName,0,length);
			}
			if ((Wardraft_Weapons_Attachments_AttachmentCatalog_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			this =  Wardraft_Weapons_Attachments_AttachmentCatalog.specs;
			if (this != null) {
				bVar1 = System_Collections_Generic_Dictionary<object,_object>.TryGetValue(this,dataName,(Il2CppObject **)&pWStack_18,  Method_System_Collections_Generic_Dictionary<string,_GunSpec>_TryGetValue__);
				if (bVar1) {
					return pWStack_18;
				}
				return 0x0;
			}
		}
		ThrowNullReferenceException();
	}

	public static string SlotName(AttachmentSlot s)
	{
		System_String_o **ppSVar1;

		if (s < 5) {
			ppSVar1 = *(System_String_o ***)(&UNK_0569feb8 + (long)(char)s * 8);
		}
		else {
			ppSVar1 = &"LASER";
		}
		return *ppSVar1;
	}

	public static string NoneName(AttachmentSlot s)
	{
		System_String_o **ppSVar1;
		System_String_o **ppSVar2;

		ppSVar1 = &"AUTO ONLY";
		if (s != 4) {
			ppSVar1 = &"NONE";
		}
		ppSVar2 = &"IRON SIGHTS";
		if (s != 0) {
			ppSVar2 = ppSVar1;
		}
		return *ppSVar2;
	}

	public static string Name(AttachmentId id)
	{
		System_String_o **ppSVar1;

		if ((byte)(id - 1) < 0x12) {
			ppSVar1 = *(System_String_o ***)(&UNK_0569fee0 + (long)(char)(id - 1) * 8);
		}
		else {
			ppSVar1 = &"NONE";
		}
		return *ppSVar1;
	}

	private static float ByClass(GunClass k, float pistol, float smg, float rifle, float sniper)
	{
		switch(k) {
		case 0:
		case 6:
			sniper = pistol;
			break;
		case 1:
		case 2:
			sniper = smg;
			break;
		default:
			sniper = rifle;
			break;
		case 5:
			break;
		}
		return sniper;
	}

	public static AttachmentMods Mods(GunSpec g, AttachmentId id)
	{
		uint uVar1;
		Wardraft_Weapons_Attachments_GunSpec_o *method_00;
		System_String_o **ppSVar2;
		long lVar3;
		undefined4 uVar4;
		Wardraft_Weapons_Attachments_AttachmentMods_o WStack_c8;
		undefined4 uStack_80;
		undefined4 uStack_7c;
		undefined4 uStack_78;
		undefined4 uStack_74;
		undefined8 uStack_70;
		undefined8 uStack_68;
		undefined8 uStack_60;
		undefined8 uStack_58;
		long lStack_50;
		long lStack_48;
		long alStack_40 [2];

		method_00 = g;
		alStack_40[0] = 0;
		uStack_58 = 0;
		uStack_60 = 0;
		lStack_48 = 0;
		lStack_50 = 0;
		uStack_78 = 0;
		uStack_74 = 0;
		uStack_80 = 0;
		uStack_7c = 0;
		uStack_68 = 0;
		uStack_70 = 0;
		Wardraft_Weapons_Attachments_AttachmentMods.get_Neutral(&WStack_c8,method_00);
		func_0x05699ae0(&uStack_80,&WStack_c8,0x48);
		if (g == null) goto LAB_028d2c38;
		uVar1 = g.kind;
		lVar3 = (long)(int)uVar1;
		switch(id) {
		case 1:
			uVar4 = 0x3b83126f;
			if (lVar3 == 0 || lVar3 == 6) {
				uVar4 = 0x3bc49ba6;
			}
			uStack_68 = CONCAT44(0x3dcccccd,uVar4);
			lVar3 = func_0x02600adc(string___TypeInfo,1);
			if (lVar3 == 0) goto code_r0x028d2c60;
			if (*(int *)(lVar3 + 0x18) == 0) goto code_r0x028d2c5c;
			*(System_String_o **)(lVar3 + 0x20) = "Big red dot in a round tube, quick to line up";
			func_0x026009b8();
			lStack_50 = lVar3;
			func_0x026009b8(&lStack_50,lVar3);
			lVar3 = func_0x02600adc(string___TypeInfo,2);
			if (lVar3 == 0) goto code_r0x028d2c60;
			if (*(int *)(lVar3 + 0x18) == 0) goto code_r0x028d2c5c;
			*(undefined8 *)(lVar3 + 0x20) = "The tube blocks a little of your view";
			func_0x026009b8((undefined8 *)(lVar3 + 0x20));
			if (*(uint *)(lVar3 + 0x18) < 2) goto code_r0x028d2c5c;
			ppSVar2 = &"Adds a bit of weight, gun swings a little slower";
			goto code_r0x028d2c14;
		case 2:
			uStack_68 = 0x3ea3d70a3c1374bc;
			lVar3 = func_0x02600adc(string___TypeInfo,1);
			if (lVar3 == 0) goto code_r0x028d2c60;
			if (*(int *)(lVar3 + 0x18) == 0) goto code_r0x028d2c5c;
			*(System_String_o **)(lVar3 + 0x20) = "Wide window with a ring, easy to aim up close";
			func_0x026009b8();
			lStack_50 = lVar3;
			func_0x026009b8(&lStack_50,lVar3);
			lVar3 = func_0x02600adc(string___TypeInfo,1);
			if (lVar3 == 0) goto code_r0x028d2c60;
			if (*(int *)(lVar3 + 0x18) == 0) goto code_r0x028d2c5c;
			ppSVar2 = &"Bulky and heavy, so the gun swings slower";
			break;
		default:
			goto LAB_028d2c38;
		case 4:
			uStack_60 = CONCAT35(uStack_60._5_3_,0x100000000);
			uStack_80 = 0x3f733333;
			uStack_60 = CONCAT44(uStack_60._4_4_,0x3e4ccccd);
			if ((Wardraft_Weapons_Attachments_AttachmentCatalog_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			switch(uVar1) {
			case 0:
			case 6:
				uStack_68._4_4_ = 0x3e3851ec;
				goto code_r0x028d2a28;
			case 1:
			case 2:
				uVar4 = 0x3c54fdf4;
				uStack_68._4_4_ = 0x3e800000;
				break;
			case 3:
			case 4:
				uVar4 = 0x3ca3d70a;
				uStack_68._4_4_ = 0x3ee66666;
				break;
			case 5:
				uVar4 = 0x3cf5c28f;
				uStack_68._4_4_ = 0x3fa66666;
				break;
			default:
				uStack_68._4_4_ = 0x3ee66666;
		code_r0x028d2a28:
				if (uVar1 < 7) {
					uVar4 = *(undefined4 *)(&UNK_0118fe68 /* constant table: float[] {0.01, 0.013, 0.013, 0.02} or int[] {1008981770, 1012202996, 1012202996, 1017370378} */ + lVar3 * 4);
				}
				else {
					uVar4 = 0x3ca3d70a;
				}
			}
			uStack_68 = CONCAT44(uStack_68._4_4_,uVar4);
			lVar3 = func_0x02600adc(string___TypeInfo,2);
			if (lVar3 == 0) {
		code_r0x028d2c60:
				ThrowNullReferenceException();
			}
			if (*(int *)(lVar3 + 0x18) == 0) {
		code_r0x028d2c5c:
				ThrowIndexOutOfRangeException();
			}
			*(undefined8 *)(lVar3 + 0x20) = "Your shots are way quieter, only heard up close";
			func_0x026009b8((undefined8 *)(lVar3 + 0x20));
			if (*(uint *)(lVar3 + 0x18) < 2) goto code_r0x028d2c5c;
			*(System_String_o **)(lVar3 + 0x28) = "Much smaller muzzle flash";
			func_0x026009b8();
			lStack_50 = lVar3;
			func_0x026009b8(&lStack_50,lVar3);
			lVar3 = func_0x02600adc(string___TypeInfo,2);
			if (lVar3 == 0) goto code_r0x028d2c60;
			if (*(int *)(lVar3 + 0x18) == 0) goto code_r0x028d2c5c;
			*(undefined8 *)(lVar3 + 0x20) = "A little less damage";
			func_0x026009b8((undefined8 *)(lVar3 + 0x20));
			if (*(uint *)(lVar3 + 0x18) < 2) goto code_r0x028d2c5c;
			ppSVar2 = &"Adds weight, so the gun swings slower";
			goto code_r0x028d2c14;
		case 6:
			uStack_68 = 0x3d75c28f3b03126f;
			if (uVar1 == 7) {
				uStack_70 = CONCAT44(0x3f59999a,(undefined4)uStack_70);
				lVar3 = func_0x02600adc(string___TypeInfo,2);
				if (lVar3 == 0) goto code_r0x028d2c60;
				if (*(int *)(lVar3 + 0x18) == 0) goto code_r0x028d2c5c;
				*(undefined8 *)(lVar3 + 0x20) = "Hip-fire aid: the dot shows where the barrel points";
				func_0x026009b8((undefined8 *)(lVar3 + 0x20));
				if (*(uint *)(lVar3 + 0x18) < 2) goto code_r0x028d2c5c;
				*(System_String_o **)(lVar3 + 0x28) = "Pellets spread a little less";
			}
			else {
				lVar3 = func_0x02600adc(string___TypeInfo,1);
				if (lVar3 == 0) goto code_r0x028d2c60;
				if (*(int *)(lVar3 + 0x18) == 0) goto code_r0x028d2c5c;
				*(System_String_o **)(lVar3 + 0x20) = "Hip-fire aid: the dot shows where the barrel points";
			}
			func_0x026009b8();
			lStack_50 = lVar3;
			func_0x026009b8(&lStack_50,lVar3);
			lVar3 = func_0x02600adc(string___TypeInfo,1);
			if (lVar3 == 0) goto code_r0x028d2c60;
			if (*(int *)(lVar3 + 0x18) == 0) goto code_r0x028d2c5c;
			ppSVar2 = &"Enemies can see your beam and dot";
			break;
		case 10:
			uVar4 = 0x3b03126f;
			if (lVar3 == 0 || lVar3 == 6) {
				uVar4 = 0x3b449ba6;
			}
			uStack_68 = CONCAT44(0x3d23d70a,uVar4);
			lVar3 = func_0x02600adc(string___TypeInfo,2);
			if (lVar3 == 0) goto code_r0x028d2c60;
			if (*(int *)(lVar3 + 0x18) == 0) goto code_r0x028d2c5c;
			*(undefined8 *)(lVar3 + 0x20) = "Big red dot on a small open window";
			func_0x026009b8((undefined8 *)(lVar3 + 0x20));
			if (*(uint *)(lVar3 + 0x18) < 2) goto code_r0x028d2c5c;
			*(System_String_o **)(lVar3 + 0x28) = "So light the gun swings just like bare";
			func_0x026009b8();
			lStack_50 = lVar3;
			func_0x026009b8(&lStack_50,lVar3);
			lVar3 = func_0x02600adc(string___TypeInfo,1);
			if (lVar3 == 0) goto code_r0x028d2c60;
			if (*(int *)(lVar3 + 0x18) == 0) goto code_r0x028d2c5c;
			ppSVar2 = &"Small window, harder to follow a moving target";
			break;
		case 0xc:
			uStack_68 = 0x3ecccccd3ca3d70a;
			lVar3 = func_0x02600adc(string___TypeInfo,2);
			if (lVar3 == 0) goto code_r0x028d2c60;
			if (*(int *)(lVar3 + 0x18) == 0) goto code_r0x028d2c5c;
			*(undefined8 *)(lVar3 + 0x20) = "1.5x zoom for mid-range shots";
			func_0x026009b8((undefined8 *)(lVar3 + 0x20));
			if (*(uint *)(lVar3 + 0x18) < 2) goto code_r0x028d2c5c;
			*(System_String_o **)(lVar3 + 0x28) = "Steadies your view while you look through it";
			func_0x026009b8();
			lStack_50 = lVar3;
			func_0x026009b8(&lStack_50,lVar3);
			lVar3 = func_0x02600adc(string___TypeInfo,2);
			if (lVar3 == 0) goto code_r0x028d2c60;
			if (*(int *)(lVar3 + 0x18) == 0) goto code_r0x028d2c5c;
			*(undefined8 *)(lVar3 + 0x20) = "Hard to use up close";
			func_0x026009b8((undefined8 *)(lVar3 + 0x20));
			if (*(uint *)(lVar3 + 0x18) < 2) goto code_r0x028d2c5c;
			ppSVar2 = &"Heavier, gun swings slower";
			goto code_r0x028d2c14;
		case 0xd:
			uStack_7c = 0x3f47ae14;
			uStack_60 = CONCAT44(uStack_60._4_4_,0x3f0ccccd);
			uStack_68 = 0x3d75c28f3b449ba6;
			lVar3 = func_0x02600adc(string___TypeInfo,2);
			if (lVar3 == 0) goto code_r0x028d2c60;
			if (*(int *)(lVar3 + 0x18) == 0) goto code_r0x028d2c5c;
			*(undefined8 *)(lVar3 + 0x20) = "Gun kicks up less";
			func_0x026009b8((undefined8 *)(lVar3 + 0x20));
			if (*(uint *)(lVar3 + 0x18) < 2) goto code_r0x028d2c5c;
			*(System_String_o **)(lVar3 + 0x28) = "Smaller muzzle flash";
			func_0x026009b8();
			lStack_50 = lVar3;
			func_0x026009b8(&lStack_50,lVar3);
			lVar3 = func_0x02600adc(string___TypeInfo,1);
			if (lVar3 == 0) goto code_r0x028d2c60;
			if (*(int *)(lVar3 + 0x18) == 0) goto code_r0x028d2c5c;
			ppSVar2 = &"Adds a little weight";
			break;
		case 0xe:
			uStack_58 = CONCAT44(uStack_58._4_4_,0x3fa66666);
			uStack_78 = 0x3f19999a;
			uStack_60 = CONCAT44(uStack_60._4_4_,0x3fa66666);
			if ((Wardraft_Weapons_Attachments_AttachmentCatalog_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			switch(uVar1) {
			case 0:
			case 6:
				uStack_68._4_4_ = 0x3d75c28f;
				goto code_r0x028d2b38;
			case 1:
			case 2:
				uVar4 = 0x3b83126f;
				uStack_68._4_4_ = 0x3da3d70a;
				break;
			case 3:
			case 4:
				uVar4 = 0x3ba3d70a;
				uStack_68._4_4_ = 0x3dcccccd;
				break;
			case 5:
				uVar4 = 0x3c23d70a;
				uStack_68._4_4_ = 0x3e99999a;
				break;
			default:
				uStack_68._4_4_ = 0x3dcccccd;
		code_r0x028d2b38:
				if (uVar1 < 7) {
					uVar4 = *(undefined4 *)(&UNK_0118fe84 /* constant table: float[] {0.003, 0.004, 0.004, 0.005} or int[] {994352038, 998445679, 998445679, 1000593162} */ + lVar3 * 4);
				}
				else {
					uVar4 = 0x3ba3d70a;
				}
			}
			uStack_68 = CONCAT44(uStack_68._4_4_,uVar4);
			lVar3 = func_0x02600adc(string___TypeInfo,1);
			if (lVar3 == 0) goto code_r0x028d2c60;
			if (*(int *)(lVar3 + 0x18) == 0) goto code_r0x028d2c5c;
			*(System_String_o **)(lVar3 + 0x20) = "Gun jumps sideways a lot less";
			func_0x026009b8();
			lStack_50 = lVar3;
			func_0x026009b8(&lStack_50,lVar3);
			lVar3 = func_0x02600adc(string___TypeInfo,2);
			if (lVar3 == 0) goto code_r0x028d2c60;
			if (*(int *)(lVar3 + 0x18) == 0) goto code_r0x028d2c5c;
			*(undefined8 *)(lVar3 + 0x20) = "Louder, so you are heard from farther away";
			func_0x026009b8((undefined8 *)(lVar3 + 0x20));
			if (*(uint *)(lVar3 + 0x18) < 2) goto code_r0x028d2c5c;
			ppSVar2 = &"Bigger muzzle flash";
		code_r0x028d2c14:
			*(System_String_o **)(lVar3 + 0x28) = *ppSVar2;
			goto code_r0x028d2c20;
		case 0x11:
			uStack_7c = 0x3f51eb85;
			uStack_78 = 0x3f59999a;
			uStack_68 = 0x3df5c28f3c23d70a;
			lVar3 = func_0x02600adc(string___TypeInfo,2);
			if (lVar3 == 0) goto code_r0x028d2c60;
			if (*(int *)(lVar3 + 0x18) == 0) goto code_r0x028d2c5c;
			*(undefined8 *)(lVar3 + 0x20) = "Gun kicks up less";
			func_0x026009b8((undefined8 *)(lVar3 + 0x20));
			if (*(uint *)(lVar3 + 0x18) < 2) goto code_r0x028d2c5c;
			*(System_String_o **)(lVar3 + 0x28) = "Steadier: less sideways jump too";
			func_0x026009b8();
			lStack_50 = lVar3;
			func_0x026009b8(&lStack_50,lVar3);
			lVar3 = func_0x02600adc(string___TypeInfo,1);
			if (lVar3 == 0) goto code_r0x028d2c60;
			if (*(int *)(lVar3 + 0x18) == 0) goto code_r0x028d2c5c;
			ppSVar2 = &"Adds weight, so the gun swings slower";
			break;
		case 0x12:
			lVar3 = func_0x02600adc(string___TypeInfo,4);
			if (lVar3 == 0) goto code_r0x028d2c60;
			if (*(int *)(lVar3 + 0x18) == 0) goto code_r0x028d2c5c;
			*(undefined8 *)(lVar3 + 0x20) = "FLICK THE GUN HAND'S THUMBSTICK:";
			func_0x026009b8((undefined8 *)(lVar3 + 0x20));
			if (*(uint *)(lVar3 + 0x18) < 2) goto code_r0x028d2c5c;
			*(undefined8 *)(lVar3 + 0x28) = "UP = SEMI  (one shot per trigger pull)";
			func_0x026009b8((undefined8 *)(lVar3 + 0x28));
			if (*(uint *)(lVar3 + 0x18) < 3) goto code_r0x028d2c5c;
			*(undefined8 *)(lVar3 + 0x30) = "DOWN = AUTO  (fires while the trigger is held)";
			func_0x026009b8((undefined8 *)(lVar3 + 0x30));
			if (*(uint *)(lVar3 + 0x18) < 4) goto code_r0x028d2c5c;
			*(System_String_o **)(lVar3 + 0x38) = "Starts on AUTO. Click + buzz = switched";
			func_0x026009b8();
			alStack_40[0] = lVar3;
			func_0x026009b8(alStack_40,lVar3);
			lVar3 = func_0x02600adc(string___TypeInfo,1);
			if (lVar3 == 0) goto code_r0x028d2c60;
			if (*(int *)(lVar3 + 0x18) == 0) goto code_r0x028d2c5c;
			*(System_String_o **)(lVar3 + 0x20) = "Pick SEMI or AUTO whenever you want";
			func_0x026009b8();
			lStack_50 = lVar3;
			func_0x026009b8(&lStack_50,lVar3);
			lVar3 = func_0x02600adc(string___TypeInfo,1);
			if (lVar3 == 0) goto code_r0x028d2c60;
			if (*(int *)(lVar3 + 0x18) == 0) goto code_r0x028d2c5c;
			ppSVar2 = &"No switching while shooting; a stick bump can switch it";
		}
		*(System_String_o **)(lVar3 + 0x20) = *ppSVar2;
		code_r0x028d2c20:
		func_0x026009b8();
		lStack_48 = lVar3;
		func_0x026009b8(&lStack_48,lVar3);
		LAB_028d2c38:
		func_0x05699ae0(__return_storage_ptr__,&uStack_80,0x48);
		return;
	}

	public static string[] HowTo(GunSpec g, AttachmentId id)
	{
		char cVar1;
		bool bVar2;
		Il2CppClass *pIVar3;
		System_String_array *pSVar4;
		Il2CppClass *pIVar5;
		Wardraft_Weapons_Attachments_AttachmentMods_o WStack_78;

		if ((Wardraft_Weapons_Attachments_AttachmentCatalog_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Weapons_Attachments_AttachmentCatalog.Mods(&WStack_78,g,id,method);
		pIVar3 = string___TypeInfo;
		if (WStack_78.howTo != null) {
			return WStack_78.howTo;
		}
		func_0x02617288();
		func_0x0569a350(pIVar3);
		if (((byte)(pIVar3._2).field_0x6d >> 5 & 1) == 0) {
			pSVar4 = func_0x02639854();
			(pSVar4.obj).klass = pIVar3;
			(pSVar4.obj).monitor = (void *)0x0;
			do {
				cVar1 = '\x01';
				bVar2 = (bool)ExclusiveMonitorPass(&DAT_05e1f438,0x10);
				if (bVar2) {
					cVar1 = ExclusiveMonitorsStatus();
					_DAT_05e1f438 = _DAT_05e1f438 + 1;
				}
			} while (cVar1 != '\0');
			pSVar4.bounds = (Il2CppArrayBounds *)0x0;
			func_0x05699bf0(&pSVar4.bounds,0,0x10);
		}
		else {
			pIVar5 = (pIVar3._1).element_class;
			if (((int)(pIVar5._1).byval_arg.bits < 0) && (((ulong)(pIVar5._1).gc_desc & 3) == 1)) {
				pSVar4 = func_0x0263fc3c(0x20,pIVar3);
			}
			else if ((pIVar3._1).gc_desc == (void *)0x0) {
				pSVar4 = func_0x0263962c(0x20);
				(pSVar4.obj).klass = pIVar3;
				do {
					cVar1 = '\x01';
					bVar2 = (bool)ExclusiveMonitorPass(&DAT_05e1f438,0x10);
					if (bVar2) {
						cVar1 = ExclusiveMonitorsStatus();
						_DAT_05e1f438 = _DAT_05e1f438 + 1;
					}
				} while (cVar1 != '\0');
			}
			else {
				pSVar4 = func_0x02634498(0x20,pIVar3);
				do {
					cVar1 = '\x01';
					bVar2 = (bool)ExclusiveMonitorPass(&DAT_05e1f438,0x10);
					if (bVar2) {
						cVar1 = ExclusiveMonitorsStatus();
						_DAT_05e1f438 = _DAT_05e1f438 + 1;
					}
				} while (cVar1 != '\0');
			}
		}
		pSVar4.Length = 0;
		if (DAT_05e1ea38 < '\0') {
			func_0x025a0c78(pSVar4,pIVar3);
		}
		return pSVar4;
	}

	public static AttachmentMods Combined(GunSpec g, Loadout l)
	{
		long lVar1;
		byte id;
		bool bVar2;
		Wardraft_Weapons_Attachments_GunSpec_o *method_00;
		int iVar3;
		byte bVar4;
		float fVar5;
		undefined8 uVar6;
		undefined8 uVar8;
		undefined8 uVar9;
		undefined8 uVar10;
		float fVar11;
		Wardraft_Weapons_Attachments_AttachmentMods_o WStack_108;
		undefined2 uStack_bc;
		undefined1 uStack_ba;
		Wardraft_Weapons_Attachments_Loadout_o aWStack_b8 [8];
		undefined4 uStack_a8;
		undefined4 uStack_a4;
		undefined4 uStack_a0;
		System_String_array *pSStack_9c;
		long lStack_88;
		float fVar7;

		lVar1 = tpidr_el0;
		lStack_88 = *(long *)(lVar1 + 0x28);
		method_00 = g;
		aWStack_b8[0].code = l.code;
		Wardraft_Weapons_Attachments_AttachmentMods.get_Neutral(&WStack_108,method_00);
		uStack_bc = WStack_108._37_2_;
		uStack_ba = WStack_108._39_1_;
		uStack_a8 = WStack_108.pros._4_4_;
		aWStack_b8._8_8_ = WStack_108._44_8_;
		pSStack_9c = WStack_108.howTo;
		uStack_a4 = WStack_108.cons._0_4_;
		uStack_a0 = WStack_108.cons._4_4_;
		uVar6 = WStack_108._0_8_;
		uVar8 = WStack_108._8_8_;
		uVar9 = WStack_108._16_8_;
		uVar10 = WStack_108._24_8_;
		fVar5 = WStack_108.flash;
		bVar4 = WStack_108.suppressed;
		fVar11 = WStack_108.loud;
		if (g != null) {
			iVar3 = 0;
			do {
				if ((Wardraft_Weapons_Attachments_Loadout_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				id = Wardraft_Weapons_Attachments_Loadout.Get(aWStack_b8,(byte)iVar3,method);
				if ((id != 0) && (bVar2 = Wardraft_Weapons_Attachments_GunSpec.Allows(g,id,method), bVar2)) {
					if ((Wardraft_Weapons_Attachments_AttachmentCatalog_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_Weapons_Attachments_AttachmentCatalog.Mods(&WStack_108,g,id,method);
					fVar7 = SUB84(uVar6,4);
					uVar6._0_4_ = (float)uVar6 * WStack_108.damage;
					uVar6._4_4_ = fVar7 * WStack_108.pitch;
					fVar7 = SUB84(uVar8,4);
					uVar8._0_4_ = (float)uVar8 * WStack_108.yaw;
					uVar8._4_4_ = fVar7 * WStack_108.kickBack;
					fVar7 = SUB84(uVar9,4);
					uVar9._0_4_ = (float)uVar9 * WStack_108.recovery;
					uVar9._4_4_ = fVar7 * WStack_108.spread;
					fVar5 = fVar5 * WStack_108.flash;
					fVar11 = fVar11 * WStack_108.loud;
					fVar7 = SUB84(uVar10,4);
					uVar10._0_4_ = (float)uVar10 + WStack_108.aimLag;
					uVar10._4_4_ = fVar7 + WStack_108.weight;
					bVar4 = WStack_108.suppressed & 1U | bVar4;
				}
				iVar3 = iVar3 + 1;
			} while (iVar3 != 5);
		}
		__return_storage_ptr__.damage = (float)uVar6;
		__return_storage_ptr__.pitch = SUB84(uVar6,4);
		__return_storage_ptr__.yaw = (float)uVar8;
		__return_storage_ptr__.kickBack = SUB84(uVar8,4);
		__return_storage_ptr__.recovery = (float)uVar9;
		__return_storage_ptr__.spread = SUB84(uVar9,4);
		__return_storage_ptr__.aimLag = (float)uVar10;
		__return_storage_ptr__.weight = SUB84(uVar10,4);
		__return_storage_ptr__.flash = fVar5;
		__return_storage_ptr__.suppressed = (bool)bVar4;
		__return_storage_ptr__.loud = fVar11;
		__return_storage_ptr__.field_0x27 = uStack_ba;
		*(undefined2 *)&__return_storage_ptr__.field_0x25 = uStack_bc;
		__return_storage_ptr__.howTo = pSStack_9c;
		__return_storage_ptr__.cons = CONCAT44(uStack_a0,uStack_a4);
		*(ulong *)((long)&__return_storage_ptr__.pros + 4) = CONCAT44(uStack_a4,uStack_a8);
		*(undefined8 *)&__return_storage_ptr__.field_0x2c = aWStack_b8._8_8_;
		if (*(long *)(lVar1 + 0x28) == lStack_88) {
			return;
		}
		FUN_05699c00();
	}
}

