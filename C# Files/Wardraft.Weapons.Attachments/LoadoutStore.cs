// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Weapons.Attachments
public static class LoadoutStore // TypeDefIndex: 174
{
	// Fields
	private const string Prefix = "wd_att2_";
	private const string OldPrefix = "wd_att_";
	private const string VersionKey = "wd_attver";
	public const int Version = 3;
	[CompilerGenerated]
	private static Action<string> Changed; // 0x0
	private static bool migrated; // 0x8
	[CompilerGenerated]
	private static string <LastMigration>k__BackingField; // 0x10
	public static Dictionary<string, ushort> ProcessOverride; // 0x18

	// Properties
	public static string LastMigration { get; set; }

	// Methods

	[CompilerGenerated]
	public static void add_Changed(Action<string> value)
	{
		System_Action_string__c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Action_string__o *pSVar5;
		MethodInfo *extraout_x1;
		System_Action_string__o *a;

		if ((Wardraft_Weapons_Attachments_LoadoutStore_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Weapons_Attachments_LoadoutStore_TypeInfo,method);
		}
		a = Wardraft_Weapons_Attachments_LoadoutStore.Changed;
		do {
			pSVar3 = System_Delegate.Combine(a,value);
			pSVar1 = System_Action<string>_TypeInfo;
			if (pSVar3 == null) {
				lVar4 = 0;
			}
			else {
				lVar4 = func_0x02600b70(pSVar3,System_Action<string>_TypeInfo);
				if (lVar4 == 0) {
					ThrowInvalidCastException(pSVar3,pSVar1);
				}
			}
			if ((Wardraft_Weapons_Attachments_LoadoutStore_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar5 =  func_0x025c3720(Wardraft_Weapons_Attachments_LoadoutStore_TypeInfo.static_fields,lVar4,a);
			bVar2 = a != pSVar5;
			a = pSVar5;
		} while (bVar2);
		return;
	}

	[CompilerGenerated]
	public static void remove_Changed(Action<string> value)
	{
		System_Action_string__c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Action_string__o *pSVar5;
		MethodInfo *extraout_x1;
		System_Action_string__o *source;

		if ((Wardraft_Weapons_Attachments_LoadoutStore_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Weapons_Attachments_LoadoutStore_TypeInfo,method);
		}
		source = Wardraft_Weapons_Attachments_LoadoutStore.Changed;
		do {
			pSVar3 = System_Delegate.Remove(source,value);
			pSVar1 = System_Action<string>_TypeInfo;
			if (pSVar3 == null) {
				lVar4 = 0;
			}
			else {
				lVar4 = func_0x02600b70(pSVar3,System_Action<string>_TypeInfo);
				if (lVar4 == 0) {
					ThrowInvalidCastException(pSVar3,pSVar1);
				}
			}
			if ((Wardraft_Weapons_Attachments_LoadoutStore_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar5 =  func_0x025c3720(Wardraft_Weapons_Attachments_LoadoutStore_TypeInfo.static_fields,lVar4,source);
			bVar2 = source != pSVar5;
			source = pSVar5;
		} while (bVar2);
		return;
	}

	[CompilerGenerated]
	public static string get_LastMigration()
	{
		if ((Wardraft_Weapons_Attachments_LoadoutStore_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Weapons_Attachments_LoadoutStore. _LastMigration_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_LastMigration(string value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		System_String_o **ppSVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_Weapons_Attachments_LoadoutStore_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Weapons_Attachments_LoadoutStore_TypeInfo,method);
		}
		ppSVar4 = &Wardraft_Weapons_Attachments_LoadoutStore. _LastMigration_k__BackingField;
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

	public static void Migrate()
	{
		uint uVar1;
		Il2CppObject *this;
		bool bVar2;
		uint value;
		System_Text_StringBuilder_o *__this_00;
		System_Collections_Generic_List_object__o *__this_01;
		System_String_o *pSVar3;
		System_Text_StringBuilder_o *pSVar4;
		System_String_o **ppSVar5;
		System_String_array *values;
		System_String_o *pSVar6;
		ushort c;
		Wardraft_Weapons_Attachments_LoadoutStore_StaticFields *pWVar7;
		System_Collections_Generic_List_Enumerator_T__o SStack_a8;
		undefined4 uStack_8c;
		Wardraft_Weapons_Attachments_Loadout_o aWStack_88 [4];
		System_Collections_Generic_List_Enumerator_T__o SStack_80;
		int iStack_64;

		SStack_80._list = 0x0;
		SStack_80._index = 0;
		SStack_80._version = 0;
		SStack_80._current = 0x0;
		aWStack_88[0].code = 0;
		uStack_8c = 0;
		if ((Wardraft_Weapons_Attachments_LoadoutStore_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar7 = Wardraft_Weapons_Attachments_LoadoutStore_TypeInfo.static_fields;
		if (pWVar7.migrated == false) {
			if ((Wardraft_Weapons_Attachments_LoadoutStore_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar7 = Wardraft_Weapons_Attachments_LoadoutStore_TypeInfo.static_fields;
			}
			pWVar7.migrated = true;
			iStack_64 = UnityEngine_PlayerPrefs.GetInt("wd_attver",0);
			if (iStack_64 < 3) {
				__this_00 = func_0x02600c80(System_Text_StringBuilder_TypeInfo);
				System_Text_StringBuilder.ctor(__this_00);
				if ((Wardraft_Weapons_Attachments_AttachmentCatalog_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				__this_01 =  Wardraft_Weapons_Attachments_AttachmentCatalog.Ordered;
				if (__this_01 != null) {
					System_Collections_Generic_List<object>.GetEnumerator(&SStack_a8,__this_01,  Method_System_Collections_Generic_List<GunSpec>_GetEnumerator__);
					SStack_80._list =  CONCAT62(SStack_a8._list._2_6_,SStack_a8._list._0_2_);
					SStack_80._index = SStack_a8._index;
					SStack_80._version = SStack_a8._version;
					SStack_80._current = SStack_a8._current;
					while (bVar2 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_80,  Method_System_Collections_Generic_List_Enumerator<GunSpec>_MoveNext__), this = SStack_80._current, bVar2) {
						pSVar3 = System_String.Concat("wd_att_", *(System_String_o **)((long)SStack_80._current + 0x10));
						UnityEngine_PlayerPrefs.DeleteKey(pSVar3);
						pSVar3 = System_String.Concat("wd_att2_",*(System_String_o **)((long)this + 0x10));
						bVar2 = UnityEngine_PlayerPrefs.HasKey(pSVar3);
						if (bVar2) {
							if (iStack_64 < 2) {
								value = 0;
		LAB_029b9cec:
								c = 0;
							}
							else {
								value = UnityEngine_PlayerPrefs.GetInt(pSVar3,0);
								if ((int)value < 0) goto LAB_029b9cec;
								uVar1 = value;
								if (0xfffe < (int)value) {
									uVar1 = 0xffff;
								}
								c = (ushort)uVar1;
							}
							SStack_a8._list._0_2_ = 0;
							Wardraft_Weapons_Attachments_Loadout.ctor(&SStack_a8,c);
							aWStack_88[0] = Wardraft_Weapons_Attachments_GunSpec.Clean(this,SStack_a8._list._0_2_);
							if ((Wardraft_Weapons_Attachments_Loadout_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar2 = Wardraft_Weapons_Attachments_Loadout.get_IsBare(aWStack_88);
							if (bVar2) {
								UnityEngine_PlayerPrefs.DeleteKey(pSVar3);
							}
							else {
								UnityEngine_PlayerPrefs.SetInt(pSVar3,(uint)aWStack_88[0].code);
							}
							if (value != aWStack_88[0].code) {
								pSVar4 = System_Text_StringBuilder.Append(__this_00,*(System_String_o **)((long)this + 0x10));
								pSVar4 = System_Text_StringBuilder.Append(pSVar4,0x20);
								pSVar4 = System_Text_StringBuilder.Append(pSVar4,value);
								pSVar4 = System_Text_StringBuilder.Append(pSVar4,"->");
								pSVar4 = System_Text_StringBuilder.Append(pSVar4,aWStack_88[0].code);
								System_Text_StringBuilder.Append(pSVar4,"; ");
							}
						}
					}
					System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_80,  Method_System_Collections_Generic_List_Enumerator<GunSpec>_Dispose__);
					if (iStack_64 < 2) {
						UnityEngine_PlayerPrefs.DeleteKey("wd_station_gun");
					}
					UnityEngine_PlayerPrefs.SetInt("wd_attver",3);
					UnityEngine_PlayerPrefs.Save();
					if (__this_00 != null) {
						pSVar3 =  (*(__this_00.klass.vtable)._3_ToString.methodPtr) (__this_00,(__this_00.klass.vtable)._3_ToString.method);
						if ((Wardraft_Weapons_Attachments_LoadoutStore_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(Wardraft_Weapons_Attachments_LoadoutStore_TypeInfo);
						}
						if ((Wardraft_Weapons_Attachments_LoadoutStore_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						ppSVar5 = &Wardraft_Weapons_Attachments_LoadoutStore. _LastMigration_k__BackingField;
						*ppSVar5 = pSVar3;
						func_0x026009b8(ppSVar5,pSVar3);
						values = func_0x02600adc(string___TypeInfo,5);
						if (values != null) {
							if ((int)values.Length != 0) {
								values[0] = "[Attachments] saved loadouts migrated v";
								func_0x026009b8(values.m_Items);
								pSVar3 = System_Int32.ToString((int)&iStack_64);
								if (1 < (uint)values.Length) {
									values[1] = pSVar3;
									func_0x026009b8(values.m_Items + 1,pSVar3);
									if (2 < (uint)values.Length) {
										values[2] = " -> v";
										func_0x026009b8(values.m_Items + 2);
										uStack_8c = 3;
										pSVar3 = System_Int32.ToString((int)&uStack_8c);
										if (3 < (uint)values.Length) {
											values[3] = pSVar3;
											func_0x026009b8();
											if ((Wardraft_Weapons_Attachments_LoadoutStore_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											pSVar3 = Wardraft_Weapons_Attachments_LoadoutStore. _LastMigration_k__BackingField;
											if (pSVar3 == null) goto LAB_029ba0a4;
											pSVar6 = " (nothing changed)";
											if (0 < pSVar3._stringLength) {
												if ((Wardraft_Weapons_Attachments_LoadoutStore_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
												}
												if ((Wardraft_Weapons_Attachments_LoadoutStore_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
												}
												pSVar6 = System_String.Concat(": ", Wardraft_Weapons_Attachments_LoadoutStore_TypeInfo. static_fields._LastMigration_k__BackingField);
											}
											if (4 < (uint)values.Length) {
												values[4] = pSVar6;
												func_0x026009b8();
												pSVar3 = System_String.Concat(values);
												if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c(UnityEngine_Debug_TypeInfo);
												}
												UnityEngine_Debug.Log(pSVar3);
												return;
											}
										}
									}
								}
							}
							ThrowIndexOutOfRangeException();
						}
					}
				}
		LAB_029ba0a4:
				ThrowNullReferenceException();
			}
		}
		return;
	}

	public static void TestRemigrate(int fromVersion)
	{
		uint uVar1;
		Il2CppObject *this;
		bool bVar2;
		uint value;
		System_Text_StringBuilder_o *__this_00;
		System_Collections_Generic_List_object__o *__this_01;
		System_String_o *pSVar3;
		System_Text_StringBuilder_o *pSVar4;
		System_String_o **ppSVar5;
		System_String_array *values;
		System_String_o *pSVar6;
		ushort c;
		Wardraft_Weapons_Attachments_LoadoutStore_StaticFields *pWVar7;
		System_Collections_Generic_List_Enumerator_T__o SStack_a8;
		undefined4 uStack_8c;
		Wardraft_Weapons_Attachments_Loadout_o aWStack_88 [4];
		System_Collections_Generic_List_Enumerator_T__o SStack_80;
		int iStack_64;

		UnityEngine_PlayerPrefs.SetInt("wd_attver",fromVersion);
		if ((Wardraft_Weapons_Attachments_LoadoutStore_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Weapons_Attachments_LoadoutStore.migrated = false;
		SStack_80._list = 0x0;
		SStack_80._index = 0;
		SStack_80._version = 0;
		SStack_80._current = 0x0;
		aWStack_88[0].code = 0;
		uStack_8c = 0;
		if ((Wardraft_Weapons_Attachments_LoadoutStore_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar7 = Wardraft_Weapons_Attachments_LoadoutStore_TypeInfo.static_fields;
		if (pWVar7.migrated == false) {
			if ((Wardraft_Weapons_Attachments_LoadoutStore_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar7 = Wardraft_Weapons_Attachments_LoadoutStore_TypeInfo.static_fields;
			}
			pWVar7.migrated = true;
			iStack_64 = UnityEngine_PlayerPrefs.GetInt("wd_attver",0);
			if (iStack_64 < 3) {
				__this_00 = func_0x02600c80(System_Text_StringBuilder_TypeInfo);
				System_Text_StringBuilder.ctor(__this_00);
				if ((Wardraft_Weapons_Attachments_AttachmentCatalog_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				__this_01 =  Wardraft_Weapons_Attachments_AttachmentCatalog.Ordered;
				if (__this_01 != null) {
					System_Collections_Generic_List<object>.GetEnumerator(&SStack_a8,__this_01,  Method_System_Collections_Generic_List<GunSpec>_GetEnumerator__);
					SStack_80._list =  CONCAT62(SStack_a8._list._2_6_,SStack_a8._list._0_2_);
					SStack_80._index = SStack_a8._index;
					SStack_80._version = SStack_a8._version;
					SStack_80._current = SStack_a8._current;
					while (bVar2 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_80,  Method_System_Collections_Generic_List_Enumerator<GunSpec>_MoveNext__), this = SStack_80._current, bVar2) {
						pSVar3 = System_String.Concat("wd_att_", *(System_String_o **)((long)SStack_80._current + 0x10));
						UnityEngine_PlayerPrefs.DeleteKey(pSVar3);
						pSVar3 = System_String.Concat("wd_att2_",*(System_String_o **)((long)this + 0x10));
						bVar2 = UnityEngine_PlayerPrefs.HasKey(pSVar3);
						if (bVar2) {
							if (iStack_64 < 2) {
								value = 0;
		LAB_029b9cec:
								c = 0;
							}
							else {
								value = UnityEngine_PlayerPrefs.GetInt(pSVar3,0);
								if ((int)value < 0) goto LAB_029b9cec;
								uVar1 = value;
								if (0xfffe < (int)value) {
									uVar1 = 0xffff;
								}
								c = (ushort)uVar1;
							}
							SStack_a8._list._0_2_ = 0;
							Wardraft_Weapons_Attachments_Loadout.ctor(&SStack_a8,c);
							aWStack_88[0] = Wardraft_Weapons_Attachments_GunSpec.Clean(this,SStack_a8._list._0_2_);
							if ((Wardraft_Weapons_Attachments_Loadout_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar2 = Wardraft_Weapons_Attachments_Loadout.get_IsBare(aWStack_88);
							if (bVar2) {
								UnityEngine_PlayerPrefs.DeleteKey(pSVar3);
							}
							else {
								UnityEngine_PlayerPrefs.SetInt(pSVar3,(uint)aWStack_88[0].code);
							}
							if (value != aWStack_88[0].code) {
								pSVar4 = System_Text_StringBuilder.Append(__this_00,*(System_String_o **)((long)this + 0x10));
								pSVar4 = System_Text_StringBuilder.Append(pSVar4,0x20);
								pSVar4 = System_Text_StringBuilder.Append(pSVar4,value);
								pSVar4 = System_Text_StringBuilder.Append(pSVar4,"->");
								pSVar4 = System_Text_StringBuilder.Append(pSVar4,aWStack_88[0].code);
								System_Text_StringBuilder.Append(pSVar4,"; ");
							}
						}
					}
					System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_80,  Method_System_Collections_Generic_List_Enumerator<GunSpec>_Dispose__);
					if (iStack_64 < 2) {
						UnityEngine_PlayerPrefs.DeleteKey("wd_station_gun");
					}
					UnityEngine_PlayerPrefs.SetInt("wd_attver",3);
					UnityEngine_PlayerPrefs.Save();
					if (__this_00 != null) {
						pSVar3 =  (*(__this_00.klass.vtable)._3_ToString.methodPtr) (__this_00,(__this_00.klass.vtable)._3_ToString.method);
						if ((Wardraft_Weapons_Attachments_LoadoutStore_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(Wardraft_Weapons_Attachments_LoadoutStore_TypeInfo);
						}
						if ((Wardraft_Weapons_Attachments_LoadoutStore_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						ppSVar5 = &Wardraft_Weapons_Attachments_LoadoutStore. _LastMigration_k__BackingField;
						*ppSVar5 = pSVar3;
						func_0x026009b8(ppSVar5,pSVar3);
						values = func_0x02600adc(string___TypeInfo,5);
						if (values != null) {
							if ((int)values.Length != 0) {
								values[0] = "[Attachments] saved loadouts migrated v";
								func_0x026009b8(values.m_Items);
								pSVar3 = System_Int32.ToString((int)&iStack_64);
								if (1 < (uint)values.Length) {
									values[1] = pSVar3;
									func_0x026009b8(values.m_Items + 1,pSVar3);
									if (2 < (uint)values.Length) {
										values[2] = " -> v";
										func_0x026009b8(values.m_Items + 2);
										uStack_8c = 3;
										pSVar3 = System_Int32.ToString((int)&uStack_8c);
										if (3 < (uint)values.Length) {
											values[3] = pSVar3;
											func_0x026009b8();
											if ((Wardraft_Weapons_Attachments_LoadoutStore_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											pSVar3 = Wardraft_Weapons_Attachments_LoadoutStore. _LastMigration_k__BackingField;
											if (pSVar3 == null) goto LAB_029ba0a4;
											pSVar6 = " (nothing changed)";
											if (0 < pSVar3._stringLength) {
												if ((Wardraft_Weapons_Attachments_LoadoutStore_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
												}
												if ((Wardraft_Weapons_Attachments_LoadoutStore_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
												}
												pSVar6 = System_String.Concat(": ", Wardraft_Weapons_Attachments_LoadoutStore_TypeInfo. static_fields._LastMigration_k__BackingField);
											}
											if (4 < (uint)values.Length) {
												values[4] = pSVar6;
												func_0x026009b8();
												pSVar3 = System_String.Concat(values);
												if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c(UnityEngine_Debug_TypeInfo);
												}
												UnityEngine_Debug.Log(pSVar3);
												return;
											}
										}
									}
								}
							}
							ThrowIndexOutOfRangeException();
						}
					}
				}
		LAB_029ba0a4:
				ThrowNullReferenceException();
			}
		}
		return;
	}

	public static void TestWriteRaw(string gunData, int raw)
	{
		System_String_o *pSVar1;
		ulong uVar2;
		undefined8 uVar3;
		undefined8 uVar4;

		pSVar1 = System_String.Concat("wd_att2_",gunData);
		if (pcRam0000000005e1abf8 == (code *)0x0) {
			pcRam0000000005e1abf8 = (code *)func_0x026009d0(&UNK_0117489a /* constant table: int[] {1953066581, 1735279993, 778399337, 2036427856} */,raw,0);
		}
		uVar2 = (*pcRam0000000005e1abf8)(pSVar1,raw);
		if ((uVar2 & 1) != 0) {
			return;
		}
		func_0x02600a20(&UnityEngine_PlayerPrefsException_TypeInfo);
		uVar3 = func_0x02600c80();
		uVar4 = func_0x02600a20(&"Could not store preference value");
		FUN_0545de10(uVar3,uVar4);
		uVar4 = func_0x02600a20(&Method_UnityEngine_PlayerPrefs_SetInt__);
		FUN_02600b5c(uVar3,uVar4);
	}

	public static int TestReadRaw(string gunData)
	{
		int iVar1;
		System_String_o *pSVar2;

		pSVar2 = System_String.Concat("wd_att2_",gunData);
		if (pcRam0000000005e1ac10 == (code *)0x0) {
			pcRam0000000005e1ac10 = (code *)func_0x026009d0(&UNK_0116b375 /* constant table: int[] {1953066581, 1735279993, 778399337, 2036427856} */);
		}
		iVar1 = (*pcRam0000000005e1ac10)(pSVar2,0);
		return iVar1;
	}

	public static void ClearAll()
	{
		Il2CppObject *pIVar1;
		bool bVar2;
		System_Collections_Generic_List_object__o *pSVar3;
		System_String_o *pSVar4;
		System_Action_string__o *pSVar5;
		System_Collections_Generic_List_Enumerator_T__o SStack_88;
		System_Collections_Generic_List_Enumerator_T__o SStack_70;

		SStack_70._list = 0x0;
		SStack_70._index = 0;
		SStack_70._version = 0;
		SStack_70._current = 0x0;
		if ((Wardraft_Weapons_Attachments_AttachmentCatalog_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar3 =  Wardraft_Weapons_Attachments_AttachmentCatalog.Ordered;
		System_Collections_Generic_List<object>.GetEnumerator(&SStack_88,pSVar3, Method_System_Collections_Generic_List<GunSpec>_GetEnumerator__);
		SStack_70._index = SStack_88._index;
		SStack_70._version = SStack_88._version;
		SStack_70._list = SStack_88._list;
		SStack_70._current = SStack_88._current;
		while (bVar2 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_70,  Method_System_Collections_Generic_List_Enumerator<GunSpec>_MoveNext__), pIVar1 = SStack_70._current, bVar2) {
			pSVar4 = System_String.Concat("wd_att_",SStack_70._current[1].klass);
			UnityEngine_PlayerPrefs.DeleteKey(pSVar4);
			pSVar4 = System_String.Concat("wd_att2_",pIVar1[1].klass);
			UnityEngine_PlayerPrefs.DeleteKey(pSVar4);
		}
		System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_70,  Method_System_Collections_Generic_List_Enumerator<GunSpec>_Dispose__);
		if ((Wardraft_Weapons_Attachments_AttachmentCatalog_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar3 =  Wardraft_Weapons_Attachments_AttachmentCatalog.Ordered;
		System_Collections_Generic_List<object>.GetEnumerator(&SStack_88,pSVar3, Method_System_Collections_Generic_List<GunSpec>_GetEnumerator__);
		SStack_70._index = SStack_88._index;
		SStack_70._version = SStack_88._version;
		SStack_70._list = SStack_88._list;
		SStack_70._current = SStack_88._current;
		while( true ) {
			do {
				bVar2 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_70,  Method_System_Collections_Generic_List_Enumerator<GunSpec>_MoveNext__);
				pIVar1 = SStack_70._current;
				if (!bVar2) {
					System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_70,  Method_System_Collections_Generic_List_Enumerator<GunSpec>_Dispose__);
					return;
				}
				if ((Wardraft_Weapons_Attachments_LoadoutStore_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar5 = Wardraft_Weapons_Attachments_LoadoutStore.Changed;
			} while (pSVar5 == null);
			if (pIVar1 == null) break;
			(*(code *)pSVar5.invoke_impl)(pSVar5.method_code,pIVar1[1].klass,pSVar5.method);
		}
		ThrowNullReferenceException();
	}

	public static Loadout Get(string gunData)
	{
		bool bVar1;
		Wardraft_Weapons_Attachments_Loadout_o WVar2;
		int iVar3;
		Wardraft_Weapons_Attachments_LoadoutStore_c *method_00;
		Wardraft_Weapons_Attachments_GunSpec_o *this;
		System_String_o *key;
		MethodInfo *extraout_x1;
		System_Collections_Generic_Dictionary_TKey__TValue__o *__this_00;
		Wardraft_Weapons_Attachments_Loadout_o aWStack_30 [4];
		Wardraft_Weapons_Attachments_Loadout_o aWStack_28 [2];
		ushort auStack_24 [2];

		auStack_24[0] = 0;
		method_00 = Wardraft_Weapons_Attachments_LoadoutStore_TypeInfo;
		if ((Wardraft_Weapons_Attachments_LoadoutStore_TypeInfo._2).cctor_finished == 0) {
			method_00 =  func_0x02600b6c(Wardraft_Weapons_Attachments_LoadoutStore_TypeInfo,method);
		}
		Wardraft_Weapons_Attachments_LoadoutStore.Migrate(method_00);
		if ((Wardraft_Weapons_Attachments_AttachmentCatalog_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		this = Wardraft_Weapons_Attachments_AttachmentCatalog.Find(gunData);
		if (this == null) {
			if ((Wardraft_Weapons_Attachments_Loadout_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			WVar2.code = (Wardraft_Weapons_Attachments_Loadout.Bare).code;
		}
		else {
			if ((Wardraft_Weapons_Attachments_LoadoutStore_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			__this_00 =  Wardraft_Weapons_Attachments_LoadoutStore.ProcessOverride;
			if (__this_00 != null) {
				if ((Wardraft_Weapons_Attachments_LoadoutStore_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					__this_00 =  Wardraft_Weapons_Attachments_LoadoutStore. ProcessOverride;
				}
				bVar1 = System_Collections_Generic_Dictionary<object,_ushort>.TryGetValue(__this_00,this.dataName,auStack_24,  Method_System_Collections_Generic_Dictionary<string,_ushort>_TryGetValue__);
				if (bVar1) {
					aWStack_28[0].code = 0;
					Wardraft_Weapons_Attachments_Loadout.ctor(aWStack_28,auStack_24[0]);
					WVar2 = Wardraft_Weapons_Attachments_GunSpec.Clean(this,aWStack_28[0]);
					return (Wardraft_Weapons_Attachments_Loadout_o)WVar2.code;
				}
			}
			key = System_String.Concat("wd_att2_",this.dataName);
			iVar3 = UnityEngine_PlayerPrefs.GetInt(key,0);
			if (0xfffe < iVar3) {
				iVar3 = 0xffff;
			}
			aWStack_30[0].code = 0;
			Wardraft_Weapons_Attachments_Loadout.ctor(aWStack_30,(ushort)iVar3 & ((ushort)(iVar3 >> 0x1f) ^ 0xffff));
			WVar2 = Wardraft_Weapons_Attachments_GunSpec.Clean(this,aWStack_30[0]);
		}
		return (Wardraft_Weapons_Attachments_Loadout_o)WVar2.code;
	}

	public static void Set(string gunData, Loadout l)
	{
		bool bVar1;
		Wardraft_Weapons_Attachments_Loadout_o WVar2;
		uint uVar3;
		Wardraft_Weapons_Attachments_LoadoutStore_c *method_00;
		Wardraft_Weapons_Attachments_GunSpec_o *this;
		System_String_o *pSVar4;
		System_Action_string__o *pSVar5;
		Wardraft_Weapons_Attachments_Loadout_o aWStack_28 [4];

		method_00 = Wardraft_Weapons_Attachments_LoadoutStore_TypeInfo;
		if ((Wardraft_Weapons_Attachments_LoadoutStore_TypeInfo._2).cctor_finished == 0) {
			method_00 = func_0x02600b6c();
		}
		Wardraft_Weapons_Attachments_LoadoutStore.Migrate(method_00);
		if ((Wardraft_Weapons_Attachments_AttachmentCatalog_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		this = Wardraft_Weapons_Attachments_AttachmentCatalog.Find(gunData);
		if (this != null) {
			WVar2 = Wardraft_Weapons_Attachments_GunSpec.Clean(this,l);
			aWStack_28[0] = WVar2;
			pSVar4 = System_String.Concat("wd_att2_",this.dataName);
			uVar3 = UnityEngine_PlayerPrefs.GetInt(pSVar4,0);
			if (uVar3 != WVar2.code) {
				if ((Wardraft_Weapons_Attachments_Loadout_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = Wardraft_Weapons_Attachments_Loadout.get_IsBare(aWStack_28);
				pSVar4 = System_String.Concat("wd_att2_",this.dataName);
				if (bVar1) {
					UnityEngine_PlayerPrefs.DeleteKey(pSVar4);
				}
				else {
					UnityEngine_PlayerPrefs.SetInt(pSVar4,(uint)aWStack_28[0].code);
				}
				if ((Wardraft_Weapons_Attachments_LoadoutStore_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar5 = Wardraft_Weapons_Attachments_LoadoutStore.Changed;
				if (pSVar5 != null) {
					(*(code *)pSVar5.invoke_impl)(pSVar5.method_code,this.dataName,pSVar5.method);
				}
			}
		}
		return;
	}

	private static void .cctor()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		System_String_o **ppSVar4;

		ppSVar4 = &Wardraft_Weapons_Attachments_LoadoutStore. _LastMigration_k__BackingField;
		*ppSVar4 = "";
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
}

