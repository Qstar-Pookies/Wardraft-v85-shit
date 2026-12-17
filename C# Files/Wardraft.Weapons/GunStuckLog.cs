// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
private sealed class GunStuckLog.Watch // TypeDefIndex: 117
{
	// Fields
	public int pulls; // 0x10
	public float first; // 0x14
	public float lastLog; // 0x18

	// Methods

	public void .ctor()
	{
		this.lastLog = -99.0;
		return;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class GunStuckLog.<>c__DisplayClass10_0 // TypeDefIndex: 118
{
	// Fields
	public Gun gun; // 0x10

	// Methods

	public void .ctor()
	{
		return;
	}

	internal void <Pull>b__0(ShotInfo _)
	{
		bool bVar1;
		System_Collections_Generic_Dictionary_object__object__o *__this_00;
		Wardraft_Weapons_ShotInfo_o *extraout_x1;
		Wardraft_Weapons_ShotInfo_o *extraout_x1_00;
		Wardraft_Weapons_ShotInfo_o *extraout_x1_01;
		Wardraft_Weapons_Gun_o *key;
		Il2CppObject *pIStack_28;

		key = this.gun;
		if ((Wardraft_Weapons_GunStuckLog_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Weapons_GunStuckLog_TypeInfo,__);
			__ = extraout_x1_01;
		}
		pIStack_28 = 0x0;
		if ((Wardraft_Weapons_GunStuckLog_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Weapons_GunStuckLog_TypeInfo,__);
		}
		__this_00 =  Wardraft_Weapons_GunStuckLog.watches;
		if (__this_00 != null) {
			bVar1 = System_Collections_Generic_Dictionary<object,_object>.TryGetValue(__this_00,key,&pIStack_28,  Method_System_Collections_Generic_Dictionary<Gun,_GunStuckLog_Watch>_TryGetValue__);
			if (bVar1) {
				if (pIStack_28 == null) goto LAB_027ce378;
				*(undefined4 *)&pIStack_28[1].klass = 0;
			}
			return;
		}
		LAB_027ce378:
		ThrowNullReferenceException();
	}

	internal void <Pull>b__1()
	{
		bool bVar1;
		System_Collections_Generic_Dictionary_object__object__o *__this_00;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		Wardraft_Weapons_Gun_o *key;
		Il2CppObject *pIStack_28;

		key = this.gun;
		if ((Wardraft_Weapons_GunStuckLog_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Weapons_GunStuckLog_TypeInfo,method);
			method = extraout_x1_01;
		}
		pIStack_28 = 0x0;
		if ((Wardraft_Weapons_GunStuckLog_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Weapons_GunStuckLog_TypeInfo,method);
		}
		__this_00 =  Wardraft_Weapons_GunStuckLog.watches;
		if (__this_00 != null) {
			bVar1 = System_Collections_Generic_Dictionary<object,_object>.TryGetValue(__this_00,key,&pIStack_28,  Method_System_Collections_Generic_Dictionary<Gun,_GunStuckLog_Watch>_TryGetValue__);
			if (bVar1) {
				if (pIStack_28 == null) goto LAB_027ce378;
				*(undefined4 *)&pIStack_28[1].klass = 0;
			}
			return;
		}
		LAB_027ce378:
		ThrowNullReferenceException();
	}
}

// Namespace: Wardraft.Weapons
public static class GunStuckLog // TypeDefIndex: 119
{
	// Fields
	private static readonly Dictionary<Gun, GunStuckLog.Watch> watches; // 0x0
	[CompilerGenerated]
	private static int <Logged>k__BackingField; // 0x8
	[CompilerGenerated]
	private static string <LastLine>k__BackingField; // 0x10

	// Properties
	public static int Logged { get; set; }
	public static string LastLine { get; set; }

	// Methods

	[CompilerGenerated]
	public static int get_Logged()
	{
		if ((Wardraft_Weapons_GunStuckLog_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Weapons_GunStuckLog._Logged_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Logged(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Weapons_GunStuckLog_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Weapons_GunStuckLog_TypeInfo,method);
		}
		Wardraft_Weapons_GunStuckLog._Logged_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static string get_LastLine()
	{
		if ((Wardraft_Weapons_GunStuckLog_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Weapons_GunStuckLog._LastLine_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_LastLine(string value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		System_String_o **ppSVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_Weapons_GunStuckLog_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Weapons_GunStuckLog_TypeInfo,method);
		}
		ppSVar4 = &Wardraft_Weapons_GunStuckLog._LastLine_k__BackingField;
		*ppSVar4 = value;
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

	public static void Pull(Gun gun, HandGrabber hand)
	{
		int iVar1;
		bool bVar2;
		Il2CppObject *this;
		System_Collections_Generic_Dictionary_object__object__o *pSVar3;
		Il2CppObject *__this_00;
		System_Action_ShotInfo__o *__this_01;
		System_Action_o *__this_02;
		System_String_o *pSVar4;
		System_String_o **ppSVar5;
		MethodInfo *method_00;
		Il2CppClass *pIVar6;
		Il2CppObject *pIVar7;
		float fVar8;
		Il2CppObject *pIStack_38;

		pIStack_38 = 0x0;
		this =  func_0x02600c80(Wardraft_Weapons_GunStuckLog_<>c__DisplayClass10_0_TypeInfo);
		System_Object.ctor(this);
		if (this == null) goto LAB_027cda38;
		pIVar7 = this + 1;
		pIVar7.klass = gun;
		func_0x026009b8(pIVar7,gun);
		pIVar6 = pIVar7.klass;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Equality(pIVar6,null);
		if (!bVar2) {
			if ((Wardraft_Weapons_GunStuckLog_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar3 =  Wardraft_Weapons_GunStuckLog.watches;
			if (pSVar3 == null) goto LAB_027cda38;
			method_00 = &pIStack_38;
			bVar2 = System_Collections_Generic_Dictionary<object,_object>.TryGetValue(pSVar3,pIVar7.klass,(Il2CppObject **)method_00,  Method_System_Collections_Generic_Dictionary<Gun,_GunStuckLog_Watch>_TryGetValue__);
			if (!bVar2) {
				__this_00 = func_0x02600c80(Wardraft_Weapons_GunStuckLog_Watch_TypeInfo);
				*(undefined4 *)&__this_00[1].monitor = 0xc2c60000;
				System_Object.ctor(__this_00);
				pIStack_38 = __this_00;
				if ((Wardraft_Weapons_GunStuckLog_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar3 =  Wardraft_Weapons_GunStuckLog.watches;
				if (pSVar3 == null) goto LAB_027cda38;
				System_Collections_Generic_Dictionary<object,_object>.set_Item(pSVar3,this[1].klass,pIStack_38,  Method_System_Collections_Generic_Dictionary<Gun,_GunStuckLog_Watch>_set_Item__);
				pIVar6 = this[1].klass;
				__this_01 = func_0x02600c80(System_Action<ShotInfo>_TypeInfo);
				System_Action<ShotInfo>.ctor(__this_01,this, (longlong)Method_Wardraft_Weapons_GunStuckLog_<>c__DisplayClass10_0_<Pull>b__0__, 0x0);
				if (pIVar6 == null) goto LAB_027cda38;
				Wardraft_Weapons_Gun.add_Fired(pIVar6,__this_01);
				pIVar6 = this[1].klass;
				__this_02 = func_0x02600c80(System_Action_TypeInfo);
				System_Action.ctor(__this_02,this, (longlong)Method_Wardraft_Weapons_GunStuckLog_<>c__DisplayClass10_0_<Pull>b__1__);
				if (pIVar6 == null) goto LAB_027cda38;
				method_00 = 0x0;
				Wardraft_Weapons_Gun.add_DryFired(pIVar6,__this_02);
			}
			fVar8 = UnityEngine_Time.get_realtimeSinceStartup();
			if (pIStack_38 == null) {
		LAB_027cda38:
				ThrowNullReferenceException();
			}
			if ((*(int *)&pIStack_38[1].klass == 0) || (3.0 < fVar8 - *(float *)((long)&pIStack_38[1].klass + 4))) {
				*(float *)((long)&pIStack_38[1].klass + 4) = fVar8;
				*(undefined4 *)&pIStack_38[1].klass = 1;
			}
			else {
				iVar1 = *(int *)&pIStack_38[1].klass + 1;
				*(int *)&pIStack_38[1].klass = iVar1;
				if ((2 < iVar1) && (10.0 < fVar8 - *(float *)&pIStack_38[1].monitor)) {
					*(float *)&pIStack_38[1].monitor = fVar8;
					if ((Wardraft_Weapons_GunStuckLog_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if ((Wardraft_Weapons_GunStuckLog_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					iVar1 = Wardraft_Weapons_GunStuckLog._Logged_k__BackingField;
					if ((Wardraft_Weapons_GunStuckLog_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_Weapons_GunStuckLog._Logged_k__BackingField = iVar1 + 1;
					pSVar4 = Wardraft_Weapons_GunStuckLog.Describe(pIVar7.klass,hand,method_00);
					if ((Wardraft_Weapons_GunStuckLog_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					ppSVar5 = &Wardraft_Weapons_GunStuckLog._LastLine_k__BackingField;
					*ppSVar5 = pSVar4;
					func_0x026009b8(ppSVar5,pSVar4);
					if ((Wardraft_Weapons_GunStuckLog_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar4 = System_String.Concat("[GunStuck] ", Wardraft_Weapons_GunStuckLog. _LastLine_k__BackingField);
					if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Debug_TypeInfo);
					}
					UnityEngine_Debug.LogWarning(pSVar4);
				}
			}
		}
		return;
	}

	private static void Responded(Gun gun)
	{
		bool bVar1;
		System_Collections_Generic_Dictionary_object__object__o *this;
		MethodInfo *extraout_x1;
		Il2CppObject *pIStack_28;

		pIStack_28 = 0x0;
		if ((Wardraft_Weapons_GunStuckLog_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Weapons_GunStuckLog_TypeInfo,method);
		}
		this =  Wardraft_Weapons_GunStuckLog.watches;
		if (this != null) {
			bVar1 = System_Collections_Generic_Dictionary<object,_object>.TryGetValue(this,gun,&pIStack_28,  Method_System_Collections_Generic_Dictionary<Gun,_GunStuckLog_Watch>_TryGetValue__);
			if (bVar1) {
				if (pIStack_28 == null) goto LAB_027ce378;
				*(undefined4 *)&pIStack_28[1].klass = 0;
			}
			return;
		}
		LAB_027ce378:
		ThrowNullReferenceException();
	}

	public static string Describe(Gun gun, HandGrabber hand)
	{
		bool bVar1;
		System_String_o *pSVar2;
		System_String_array *values;
		Il2CppObject *pIVar3;
		System_String_o *pSVar4;
		System_String_o *str2;
		System_String_o *pSVar5;
		Il2CppObject *pIVar6;
		Il2CppObject *arg2;
		Wardraft_Weapons_GunData_o *x;
		Wardraft_Weapons_GunData_o *this;
		Wardraft_Weapons_MagazineWell_o *x_00;
		Wardraft_Weapons_Revolver_o *x_01;
		Wardraft_Weapons_Magazine_o *x_02;
		Wardraft_Weapons_TubeMagazine_o *x_03;
		Wardraft_Weapons_GunSlide_o *x_04;
		Wardraft_Interaction_HandGrabber_o *pWVar7;
		Wardraft_Weapons_FireSelector_o *x_05;
		float __this_00;
		undefined1 auStack_88 [4];
		undefined1 auStack_84 [4];
		Wardraft_Weapons_SelectorMode_c *pWStack_80;
		undefined8 uStack_78;
		byte bStack_70;
		undefined8 uStack_68;

		uStack_68 = 0x0;
		if (gun != null) {
			x = gun.data;
			x_00 = gun.magazineWell;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(x_00,null);
			x_02 = 0x0;
			if (bVar1) {
				if (x_00 == null) goto LAB_027ce2d0;
				x_02 = x_00._Current_k__BackingField;
			}
			x_04 = gun.slide;
			x_01 = gun.revolver;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(x,null);
			this = gun;
			if ((!bVar1) || (this = x, x != null)) {
				pSVar2 = UnityEngine_Object.get_name(this);
				values = func_0x02600adc(string___TypeInfo,6);
				bVar1 = Wardraft_Weapons_Gun.get_IsSafe(gun);
				pWStack_80 = CONCAT71(pWStack_80._1_7_,bVar1);
				pIVar3 = func_0x02600b74(bool_TypeInfo,&pWStack_80);
				x_05 = gun.selector;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar1 = UnityEngine_Object.op_Inequality(x_05,null);
				pSVar5 = "gun={0} safe={1} sel={2} ";
				pSVar4 = "-";
				if (bVar1) {
					if (gun.selector == null) goto LAB_027ce2d0;
					uStack_68 =  CONCAT44(gun.selector._Index_k__BackingField,(undefined4)uStack_68);
					pSVar4 = System_Int32.ToString((int)&uStack_68 + 4);
					if (gun.selector == null) goto LAB_027ce2d0;
					bStack_70 = Wardraft_Weapons_FireSelector.get_Mode(gun.selector);
					pWStack_80 = Wardraft_Weapons_SelectorMode_TypeInfo;
					uStack_78 = 0xffffffffffffffff;
					str2 = System_Enum.ToString(&pWStack_80);
					pSVar4 = System_String.Concat(pSVar4,"/",str2);
				}
				pSVar2 = System_String.Format(pSVar5,pSVar2,pIVar3,pSVar4);
				if (values != null) {
					if ((int)values.Length != 0) {
						values[0] = pSVar2;
						func_0x026009b8();
						bVar1 = Wardraft_Weapons_Gun.get_ActionClosed(gun);
						pWStack_80 = CONCAT71(pWStack_80._1_7_,bVar1);
						pIVar3 = func_0x02600b74(bool_TypeInfo,&pWStack_80);
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Object_TypeInfo);
						}
						bVar1 = UnityEngine_Object.op_Inequality(x_04,null);
						pSVar2 = "closed={0} off01={1} slideHand={2} ";
						pSVar5 = "-";
						if (bVar1) {
							if (x_04 == null) goto LAB_027ce2d0;
							__this_00 = 0.0;
							if (0.0 < x_04.travel) {
								__this_00 = x_04.offset / x_04.travel;
							}
							uStack_68 = CONCAT44(uStack_68._4_4_,__this_00);
							pSVar5 = System_Single.ToString(__this_00,&uStack_68, "F3");
						}
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar1 = UnityEngine_Object.op_Inequality(x_04,null);
						if (bVar1) {
							if (x_04 == null) goto LAB_027ce2d0;
							pWVar7 = x_04.hand;
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar1 = UnityEngine_Object.op_Inequality(pWVar7,null);
						}
						else {
							bVar1 = false;
						}
						pWStack_80 = CONCAT71(pWStack_80._1_7_,bVar1);
						pIVar6 = func_0x02600b74(bool_TypeInfo,&pWStack_80);
						pSVar2 = System_String.Format(pSVar2,pIVar3,pSVar5,pIVar6);
						if (1 < (uint)values.Length) {
							values[1] = pSVar2;
							func_0x026009b8();
							auStack_84[0] = gun._HasRoundChambered_k__BackingField;
							pIVar3 = func_0x02600b74(bool_TypeInfo,auStack_84);
							auStack_88[0] = Wardraft_Weapons_Gun.get_SlideLockedBack(gun);
							pIVar6 = func_0x02600b74(bool_TypeInfo,auStack_88);
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(UnityEngine_Object_TypeInfo);
							}
							bVar1 = UnityEngine_Object.op_Inequality(x_02,null);
							pSVar2 = "chambered={0} lockedBack={1} mag={2} ";
							pSVar5 = "-";
							if (bVar1) {
								if (x_02 == null) goto LAB_027ce2d0;
								uStack_68 =  CONCAT44(x_02._Rounds_k__BackingField,(undefined4)uStack_68);
								pSVar5 = System_Int32.ToString((int)&uStack_68 + 4);
								uStack_68 = CONCAT44(x_02.capacity,(undefined4)uStack_68);
								pSVar4 = System_Int32.ToString((int)&uStack_68 + 4);
								pSVar5 = System_String.Concat(pSVar5,"/",pSVar4);
							}
							pSVar2 = System_String.Format(pSVar2,pIVar3,pIVar6,pSVar5);
							if (2 < (uint)values.Length) {
								values[2] = pSVar2;
								func_0x026009b8();
								x_03 = gun.tube;
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar1 = UnityEngine_Object.op_Inequality(x_03,null);
								pSVar2 = "tube={0} spare={1} revOpen={2} ";
								pSVar5 = "-";
								if (bVar1) {
									if (gun.tube == null) goto LAB_027ce2d0;
									uStack_68 =  CONCAT44(gun.tube._Rounds_k__BackingField,(undefined4)uStack_68);
									pSVar5 = System_Int32.ToString((int)&uStack_68 + 4);
								}
								pWStack_80 =  CONCAT44(pWStack_80._4_4_,gun._SpareRounds_k__BackingField);
								pIVar3 = func_0x02600b74(int_TypeInfo,&pWStack_80);
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c(UnityEngine_Object_TypeInfo);
								}
								bVar1 = UnityEngine_Object.op_Inequality(x_01,null);
								if (bVar1) {
									if (x_01 == null) goto LAB_027ce2d0;
									bVar1 = x_01._IsOpen_k__BackingField != false;
								}
								else {
									bVar1 = false;
								}
								pWStack_80 = CONCAT71(pWStack_80._1_7_,bVar1);
								pIVar6 = func_0x02600b74(bool_TypeInfo,&pWStack_80);
								pSVar2 = System_String.Format(pSVar2,pSVar5,pIVar3,pIVar6);
								if (3 < (uint)values.Length) {
									values[3] = pSVar2;
									func_0x026009b8();
									auStack_84[0] = gun._IsAuthority_k__BackingField;
									pIVar3 = func_0x02600b74(bool_TypeInfo,auStack_84);
									pWVar7 = Wardraft_Weapons_Gun.get_Holder(gun);
									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c(UnityEngine_Object_TypeInfo);
									}
									auStack_88[0] = UnityEngine_Object.op_Equality(pWVar7,hand);
									pIVar6 = func_0x02600b74(bool_TypeInfo,auStack_88);
									bVar1 = UnityEngine_Object.op_Inequality(hand,null);
									pSVar2 = "auth={0} heldHere={1} trig={2} ";
									pSVar5 = "-";
									if (bVar1) {
										if (hand == null) goto LAB_027ce2d0;
										uStack_68 =  CONCAT44(uStack_68._4_4_,hand._TriggerValue_k__BackingField);
										pSVar5 = System_Single.ToString(hand._TriggerValue_k__BackingField, &uStack_68, "F2");
									}
									pSVar2 = System_String.Format(pSVar2,pIVar3,pIVar6,pSVar5);
									if (4 < (uint)values.Length) {
										values[4] = pSVar2;
										func_0x026009b8();
										if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										bVar1 = UnityEngine_Object.op_Inequality(hand,null);
										pSVar2 = "captured={0} inputBlocked={1} smoothTurn={2}";
										if (bVar1) {
											if (hand == null) goto LAB_027ce2d0;
											bVar1 = hand._TriggerCaptured_k__BackingField != false;
										}
										else {
											bVar1 = false;
										}
										pWStack_80 = CONCAT71(pWStack_80._1_7_,bVar1);
										pIVar3 = func_0x02600b74(bool_TypeInfo,&pWStack_80);
										if ((Wardraft_Interaction_HandGrabber_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c(Wardraft_Interaction_HandGrabber_TypeInfo);
										}
										if ((Wardraft_Interaction_HandGrabber_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										auStack_84[0] = Wardraft_Interaction_HandGrabber. _InputBlocked_k__BackingField;
										pIVar6 = func_0x02600b74(bool_TypeInfo,auStack_84);
										if ((Wardraft_Player_SmoothTurn_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c(Wardraft_Player_SmoothTurn_TypeInfo);
										}
										auStack_88[0] = Wardraft_Player_SmoothTurn.get_Enabled();
										arg2 = func_0x02600b74(bool_TypeInfo,auStack_88);
										pSVar2 = System_String.Format(pSVar2,pIVar3,pIVar6,arg2);
										if (5 < (uint)values.Length) {
											values[5] = pSVar2;
											func_0x026009b8();
											pSVar2 = System_String.Concat(values);
											return pSVar2;
										}
									}
								}
							}
						}
					}
					ThrowIndexOutOfRangeException();
				}
			}
		}
		LAB_027ce2d0:
		ThrowNullReferenceException();
	}

	private static void .cctor()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		System_Collections_Generic_Dictionary_object__object__o *this;
		Wardraft_Weapons_GunStuckLog_StaticFields *pWVar4;

		this =  func_0x02600c80(System_Collections_Generic_Dictionary<Gun,_GunStuckLog_Watch>_TypeInfo);
		System_Collections_Generic_Dictionary<object,_object>.ctor(this, Method_System_Collections_Generic_Dictionary<Gun,_GunStuckLog_Watch>__ctor__);
		Wardraft_Weapons_GunStuckLog.watches = this;
		pWVar4 = Wardraft_Weapons_GunStuckLog_TypeInfo.static_fields;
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

