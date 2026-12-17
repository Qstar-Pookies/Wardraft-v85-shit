// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
private enum MatchLocalFlow.Where // TypeDefIndex: 512
{
	// Fields
	public int value__; // 0x0
	public const MatchLocalFlow.Where None = 0;
	public const MatchLocalFlow.Where Lobby = 1;
	public const MatchLocalFlow.Where Match = 2;
}

// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class MatchLocalFlow.<>c // TypeDefIndex: 513
{
	// Fields
	public static readonly MatchLocalFlow.<>c <>9; // 0x0
	public static Func<bool> <>9__32_0; // 0x8
	public static Func<float> <>9__32_1; // 0x10
	public static Action <>9__64_0; // 0x18
	public static Action <>9__64_1; // 0x20
	public static Action <>9__95_0; // 0x28
	public static Action <>9__96_0; // 0x30

	// Methods

	private static void .cctor()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Match_MatchLocalFlow___c_o *this;
		Wardraft_Match_MatchLocalFlow___c_StaticFields *pWVar4;

		this =  func_0x02600c80(Wardraft_Match_MatchLocalFlow_<>c_TypeInfo);
		System_Object.ctor(this);
		Wardraft_Match_MatchLocalFlow_<>c.__9 = this;
		pWVar4 = Wardraft_Match_MatchLocalFlow_<>c_TypeInfo.static_fields;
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

	public void .ctor()
	{
		return;
	}

	internal bool <Install>b__32_0()
	{
		int iVar1;
		Wardraft_Match_DeathmatchSettings_o *pWVar2;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;

		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Match_MatchDirector_TypeInfo,method);
			method = extraout_x1_01;
		}
		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Match_MatchDirector_TypeInfo,method);
		}
		if (Wardraft_Match_MatchDirector.TestDisabled == false) {
			pWVar2 = Wardraft_Match_DeathmatchSettings.Get();
			if (pWVar2.enabled != false) {
				if (pWVar2.winterOnly != false) {
					iVar1 = Wardraft_Maps_StartMapSettings.Resolve();
					return iVar1 == 1;
				}
				return true;
			}
		}
		return false;
	}

	internal float <Install>b__32_1()
	{
		long lVar1;
		bool bVar2;
		Wardraft_Match_DeathmatchSettings_o *pWVar3;
		MethodInfo *extraout_x1;

		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Match_MatchDirector_TypeInfo,method);
		}
		bVar2 = Wardraft_Match_MatchDirector.get_IsDeathmatch();
		if ((Wardraft_Match_MatchLocalFlow_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Match_MatchLocalFlow_TypeInfo);
		}
		pWVar3 = Wardraft_Match_DeathmatchSettings.Get();
		if (pWVar3 != null) {
			lVar1 = 0x1ec;
			if (!bVar2) {
				lVar1 = 0x3c;
			}
			return *(float *)((long)&pWVar3.klass + lVar1);
		}
		ThrowNullReferenceException();
	}

	internal void <PrepareMap>b__64_0()
	{
		uint uVar1;
		bool bVar2;
		int nowMs;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *in_x6;
		ulong uVar3;
		Wardraft_Maps_MapDoors_o *x;
		Wardraft_Maps_RollDoor_o *__this_00;
		Wardraft_Maps_RollDoor_array *pWVar4;
		ulong uVar5;

		if ((Wardraft_Maps_MapDoors_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Maps_MapDoors_TypeInfo,method);
			method = extraout_x1_00;
		}
		if ((Wardraft_Maps_MapDoors_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Maps_MapDoors_TypeInfo,method);
			method = extraout_x1_02;
		}
		x = Wardraft_Maps_MapDoors._Current_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar2 = UnityEngine_Object.op_Inequality(x,null);
		if (!bVar2) {
			return;
		}
		if ((Wardraft_Maps_MapEvents_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		nowMs = Wardraft_Maps_MapEvents.get_NowMs();
		pWVar4 = x.doors;
		if (pWVar4 != null) {
			if (0 < (int)pWVar4.Length) {
				uVar5 = 0;
				uVar3 = pWVar4.Length & 0xffffffff;
				do {
					__this_00 = pWVar4[uVar5];
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar2 = UnityEngine_Object.op_Inequality(__this_00,null);
					if (bVar2) {
						if (__this_00 == null) goto LAB_028382d8;
						Wardraft_Maps_RollDoor.Apply(__this_00,(Wardraft_Maps_DoorRecord_o)ZEXT812(0xc000000000000001),nowMs,false, false,in_x6);
					}
					uVar1 = (uint)pWVar4.Length;
					uVar3 = (ulong)uVar1;
					uVar5 = uVar5 + 1;
				} while ((long)uVar5 < (long)(int)uVar1);
			}
			return;
		}
		LAB_028382d8:
		ThrowNullReferenceException();
	}

	internal void <PrepareMap>b__64_1()
	{
		int length;
		uint uVar1;
		bool bVar2;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *in_x5;
		ulong uVar3;
		System_Collections_Generic_List_GlassShards__o *pSVar4;
		Wardraft_Maps_MapBreakables_o *x;
		Wardraft_Maps_BreakableGlass_o *__this_00;
		Wardraft_Maps_CctvCamera_o *__this_01;
		Wardraft_Maps_GlassShards_o **ppWVar5;
		Wardraft_Maps_CctvCamera_array *pWVar6;
		Wardraft_Maps_BreakableGlass_array *pWVar7;
		ulong uVar8;

		if ((Wardraft_Maps_MapBreakables_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Maps_MapBreakables_TypeInfo,method);
			method = extraout_x1_00;
		}
		if ((Wardraft_Maps_MapBreakables_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Maps_MapBreakables_TypeInfo,method);
			method = extraout_x1_02;
		}
		x = Wardraft_Maps_MapBreakables._Current_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar2 = UnityEngine_Object.op_Inequality(x,null);
		if (!bVar2) {
			return;
		}
		pWVar7 = x.glass;
		if (pWVar7 != null) {
			if (0 < (int)pWVar7.Length) {
				uVar8 = 0;
				uVar3 = pWVar7.Length & 0xffffffff;
				do {
					if (uVar3 <= uVar8) goto LAB_0282defc;
					__this_00 = pWVar7[uVar8];
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					method_01 = 0x0;
					bVar2 = UnityEngine_Object.op_Equality(__this_00,null);
					if (!bVar2) {
						if (__this_00 == null) goto LAB_0282df00;
						ppWVar5 = &__this_00.shards;
						if (*ppWVar5 != null) {
							if (x.falling == null) goto LAB_0282df00;
							method_01 = Method_System_Collections_Generic_List<GlassShards>_Remove__;
							System_Collections_Generic_List<object>.Remove(x.falling, *ppWVar5,  Method_System_Collections_Generic_List<GlassShards>_Remove__);
							if (*ppWVar5 == null) goto LAB_0282df00;
							Wardraft_Maps_GlassShards.Destroy(*ppWVar5,method_00);
							*ppWVar5 = 0x0;
							func_0x026009b8(ppWVar5,0);
						}
						Wardraft_Maps_BreakableGlass.SetBroken(__this_00,false,method_01);
					}
					uVar1 = (uint)pWVar7.Length;
					uVar3 = (ulong)uVar1;
					uVar8 = uVar8 + 1;
				} while ((long)uVar8 < (long)(int)uVar1);
			}
			if (x.broken != null) {
				System_Collections_Generic_Dictionary<int,_GlassBreakRecord>.Clear(x.broken,  Method_System_Collections_Generic_Dictionary<int,_GlassBreakRecord>_Clear__);
				if (x.settleQueue != null) {
					System_Collections_Generic_Queue<GlassBreakRecord>.Clear(x.settleQueue,  Method_System_Collections_Generic_Queue<GlassBreakRecord>_Clear__);
					if (x.liveQueue != null) {
						System_Collections_Generic_Queue<GlassBreakRecord>.Clear(x.liveQueue,  Method_System_Collections_Generic_Queue<GlassBreakRecord>_Clear__);
						pSVar4 = x.tinklePending;
						if (pSVar4 != null) {
							length = pSVar4._size;
							pSVar4._size = 0;
							pSVar4._version = pSVar4._version + 1;
							if (0 < length) {
								System_Array.Clear(pSVar4._items,0,length);
							}
							pWVar6 = x.cameras;
							if (pWVar6 != null) {
								if (0 < (int)pWVar6.Length) {
									uVar8 = 0;
									uVar3 = pWVar6.Length & 0xffffffff;
									do {
										if (uVar3 <= uVar8) {
		LAB_0282defc:
											ThrowIndexOutOfRangeException();
										}
										__this_01 = pWVar6[uVar8];
										if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										bVar2 = UnityEngine_Object.op_Inequality(__this_01,null);
										if (bVar2) {
											if (__this_01 == null) goto LAB_0282df00;
											if (__this_01._Broken_k__BackingField != false) {
												Wardraft_Maps_CctvCamera.SetBroken(__this_01,false,0,0, UnityEngine_Vector3.zeroVector,false,in_x5);
											}
										}
										uVar1 = (uint)pWVar6.Length;
										uVar3 = (ulong)uVar1;
										uVar8 = uVar8 + 1;
									} while ((long)uVar8 < (long)(int)uVar1);
								}
								return;
							}
						}
					}
				}
			}
		}
		LAB_0282df00:
		ThrowNullReferenceException();
	}

	internal void <GoToLobby>b__95_0()
	{
		Wardraft_Combat_LocalPlayerLife_c *__this_00;
		bool bVar1;
		int iVar2;
		long lVar3;
		undefined8 *puVar4;
		System_Byte_array *payload;
		Wardraft_Combat_PlayerCombatState_o *__this_01;
		Wardraft_Combat_DeathCam_o *__this_02;
		Wardraft_Combat_CombatNetwork_o *pWVar5;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *method_00;
		System_Action_o *pSVar6;
		UnityEngine_Coroutine_o *routine;
		MethodInfo *extraout_x1_03;
		MethodInfo *method_01;
		MethodInfo *extraout_x1_04;
		MethodInfo *extraout_x1_05;
		MethodInfo *extraout_x1_06;
		MethodInfo *extraout_x1_07;
		MethodInfo *pMVar7;
		MethodInfo *method_02;
		MethodInfo *method_03;
		MethodInfo *in_x4;
		ulong uVar8;
		UnityEngine_Vector3_StaticFields *pUVar9;
		Wardraft_Combat_LocalPlayerLife_o *__this_03;
		Wardraft_Network_Items_NetWriter_o *__this_04;
		ulong uVar10;
		float fVar11;
		double dVar12;
		float fVar13;
		float fVar14;
		UnityEngine_Vector3_o v;
		double dStack_58;

		if ((Wardraft_Combat_LocalPlayerLife_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_LocalPlayerLife_TypeInfo,method);
			method = extraout_x1_00;
		}
		if ((Wardraft_Combat_LocalPlayerLife_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_LocalPlayerLife_TypeInfo,method);
			method = extraout_x1_02;
		}
		__this_03 = Wardraft_Combat_LocalPlayerLife._Instance_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(__this_03,null);
		if (!bVar1) {
			return;
		}
		routine = __this_03.death;
		pMVar7 = 0x0;
		if (routine != null) {
			UnityEngine_MonoBehaviour.StopCoroutine(__this_03,routine);
			__this_03.death = 0x0;
			func_0x026009b8(&__this_03.death,0);
			pMVar7 = extraout_x1_03;
		}
		__this_03.needsSessionSpawn = false;
		__this_03.respawnToken = __this_03.respawnToken + 1;
		__this_02 = Wardraft_Combat_LocalPlayerLife.get_Cam(__this_03,pMVar7);
		if (__this_02 != null) {
			Wardraft_Combat_DeathCam.End(__this_02);
			Wardraft_Combat_LocalPlayerLife.HideDeathUi(__this_03,method_01);
			__this_03._Spectating_k__BackingField = false;
			pMVar7 = extraout_x1_04;
			if ((Wardraft_Combat_LocalPlayerLife_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar7 = extraout_x1_05;
			}
			if ((Wardraft_Combat_LocalPlayerLife_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar7 = extraout_x1_07;
			}
			__this_00 = Wardraft_Combat_LocalPlayerLife_TypeInfo;
			Wardraft_Combat_LocalPlayerLife._BlackHeld_k__BackingField = false;
			pWVar5 = Wardraft_Combat_LocalPlayerLife.get_Core(__this_00,pMVar7);
			if (pWVar5 == null) {
				return;
			}
			pWVar5 = Wardraft_Combat_LocalPlayerLife.get_Core(pWVar5,method_02);
			if (pWVar5 != null) {
				if (pWVar5._LocalDead_k__BackingField == false) {
					return;
				}
				pWVar5 = Wardraft_Combat_LocalPlayerLife.get_Core(pWVar5,method_03);
				if (pWVar5 != null) {
					pWVar5._LocalDead_k__BackingField = false;
					pWVar5._LocalKilledBy_k__BackingField = 0;
					pWVar5._LocalKilledSelf_k__BackingField = false;
					pWVar5.regenAccum = 0.0;
					pWVar5._LastDamageTime_k__BackingField = -1000.0;
					pWVar5._LocalHealth_k__BackingField = pWVar5.maxHealth;
					pWVar5._LocalProtectedUntil_k__BackingField = -1.0;
					if (pWVar5.writer != null) {
						Wardraft_Network_Items_NetWriter.Clear(pWVar5.writer);
						if (pWVar5.writer != null) {
							Wardraft_Network_Items_NetWriter.Byte(pWVar5.writer,(byte)pWVar5._LocalHealth_k__BackingField);
							__this_04 = pWVar5.writer;
							if ((System_Math_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							dVar12 = (double)func_0x05699b50(0,&dStack_58);
							if (dVar12 == 0.5) {
								if (((long)dStack_58 & 1U) != 0) {
									dStack_58 = dStack_58 + 1.0;
								}
							}
							else {
								dStack_58 = 0.0;
							}
							iVar2 = -0x80000000;
							if (dStack_58 != INFINITY) {
								iVar2 = (int)dStack_58;
							}
							if (0xfffe < iVar2) {
								iVar2 = 0xffff;
							}
							if (__this_04 != null) {
								Wardraft_Network_Items_NetWriter.UShort(__this_04,(ushort)iVar2 & ((ushort)(iVar2 >> 0x1f) ^ 0xffff));
								if (pWVar5.writer != null) {
									pUVar9 = UnityEngine_Vector3_TypeInfo.static_fields;
									fVar11 = 0.0 - (pUVar9.zeroVector).x;
									fVar13 = 0.0 - (pUVar9.zeroVector).y;
									fVar14 = 0.0 - (pUVar9.zeroVector).z;
									fVar11 = fVar14 * fVar14 + fVar11 * fVar11 + fVar13 * fVar13;
									Wardraft_Network_Items_NetWriter.Bool(pWVar5.writer,9.9999994e-11 <= fVar11);
									if (9.9999994e-11 <= fVar11) {
										if (pWVar5.writer == null) goto LAB_02bcd490;
										v.z = 0.0 - (pWVar5._WorldOrigin_k__BackingField).z;
										v.y = 0.0 - (pWVar5._WorldOrigin_k__BackingField).y;
										v.x = 0.0 - (pWVar5._WorldOrigin_k__BackingField).x;
										Wardraft_Network_Items_NetWriter.Vector3(pWVar5.writer,v);
									}
									iVar2 = pWVar5._LocalLife_k__BackingField + 1;
									pWVar5._LocalLife_k__BackingField = iVar2;
									if (pWVar5.writer != null) {
										Wardraft_Network_Items_NetWriter.Int(pWVar5.writer,iVar2);
										if (pWVar5.writer != null) {
											payload = Wardraft_Network_Items_NetWriter.ToArray(pWVar5.writer);
											Wardraft_Combat_CombatNetwork.Send(pWVar5,0xa3,payload,0,in_x4);
											fVar11 = UnityEngine_Time.get_unscaledTime();
											pWVar5.nextHeartbeat = fVar11 + 4.0;
											iVar2 = Wardraft_Combat_CombatNetwork.get_LocalActor(pWVar5,method_00);
											__this_01 = Wardraft_Combat_CombatNetwork.FindPlayer(pWVar5,iVar2,payload);
											if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c(UnityEngine_Object_TypeInfo);
											}
											bVar1 = UnityEngine_Object.op_Inequality(__this_01,null);
											if (bVar1) {
												if (__this_01 == null) goto LAB_02bcd490;
												if (__this_01._IsLocal_k__BackingField != false) {
													Wardraft_Combat_PlayerCombatState.Respawn(__this_01,0.0,false,(UnityEngine_Vector3_o)ZEXT412(0));
												}
											}
											pSVar6 = pWVar5.LocalRespawned;
											if (pSVar6 != null) {
												lVar3 = (*(pSVar6.klass.vtable)._9_GetInvocationList.methodPtr) (pSVar6,(pSVar6.klass.vtable)._9_GetInvocationList.method);
												if (0 < (int)*(ulong *)(lVar3 + 0x18)) {
													uVar10 = 0;
													uVar8 = *(ulong *)(lVar3 + 0x18) & 0xffffffff;
													do {
														puVar4 = *(undefined8 **)(lVar3 + 0x20 + uVar10 * 8);
														if (*puVar4 != System_Action_TypeInfo) {
															ThrowInvalidCastException();
														}
														(*(code *)puVar4[3])(puVar4[8],puVar4[5]);
														uVar8 = (ulong)*(uint *)(lVar3 + 0x18);
														uVar10 = uVar10 + 1;
													} while ((long)uVar10 < (long)(int)*(uint *)(lVar3 + 0x18));
												}
											}
											return;
										}
									}
								}
							}
						}
					}
		LAB_02bcd490:
					ThrowNullReferenceException();
				}
			}
		}
		ThrowNullReferenceException();
	}

	internal void <FadeIn>b__96_0()
	{
		bool bVar1;
		Wardraft_Combat_ScreenFx_o *x;
		MethodInfo *extraout_x1;

		if ((Wardraft_Combat_ScreenFx_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_ScreenFx_TypeInfo,method);
		}
		x = Wardraft_Combat_ScreenFx.Get();
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar1) {
			if (x != null) {
				x.fadeTarget = 0.0;
				x.fadeSpeed = 1.6666666;
				return;
			}
			ThrowNullReferenceException();
		}
		return;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class MatchLocalFlow.<>c__DisplayClass104_0 // TypeDefIndex: 514
{
	// Fields
	public bool fade; // 0x10

	// Methods

	public void .ctor()
	{
		return;
	}

	internal void <GoToMatch>b__0()
	{
		bool bVar1;
		System_Collections_IEnumerator_o *pSVar2;
		ulong uVar3;
		undefined8 uVar4;
		undefined8 uVar5;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *in_x3;
		UnityEngine_Coroutine_o *routine;
		Wardraft_Combat_LocalPlayerLife_o *__this_00;
		float fVar6;

		if ((Wardraft_Combat_LocalPlayerLife_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_LocalPlayerLife_TypeInfo,method);
			method = extraout_x1_00;
		}
		if ((Wardraft_Combat_LocalPlayerLife_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_LocalPlayerLife_TypeInfo,method);
			method = extraout_x1_02;
		}
		__this_00 = Wardraft_Combat_LocalPlayerLife._Instance_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(__this_00,null);
		if (bVar1) {
			bVar1 = this.fade;
			routine = __this_00.death;
			if (routine != null) {
				UnityEngine_MonoBehaviour.StopCoroutine(__this_00,routine);
				__this_00.death = 0x0;
				func_0x026009b8(&__this_00.death,0);
			}
			__this_00.needsSessionSpawn = false;
			__this_00.placing = true;
			fVar6 = UnityEngine_Time.get_unscaledTime();
			__this_00.placingAt = fVar6;
			pSVar2 = Wardraft_Combat_LocalPlayerLife.Respawn(__this_00,(bool)(bVar1 & 1),true,in_x3);
			if (pSVar2 == null) {
				func_0x02600a20(&System_NullReferenceException_TypeInfo,0,0);
				uVar4 = func_0x02600c80();
				uVar5 = func_0x02600a20(&"routine is null");
				FUN_04b526d4(uVar4,uVar5,0);
			}
			else {
				if (pcRam0000000005e1aed0 == (code *)0x0) {
					pcRam0000000005e1aed0 = (code *)func_0x026009d0(&UNK_0116cc75 /* constant table: int[] {1953066581, 1735279993, 778399337, 1869508429} */);
				}
				uVar3 = (*pcRam0000000005e1aed0)(__this_00);
				if ((uVar3 & 1) != 0) {
					if (pcRam0000000005e1aee0 == (code *)0x0) {
						pcRam0000000005e1aee0 = (code *)func_0x026009d0(&UNK_01178275 /* constant table: int[] {1953066581, 1735279993, 778399337, 1869508429} */);
					}
					(*pcRam0000000005e1aee0)(__this_00,pSVar2);
					return;
				}
				func_0x02600a20(&System_ArgumentException_TypeInfo);
				uVar4 = func_0x02600c80();
				uVar5 = func_0x02600a20(&"Coroutines can only be stopped on a MonoBehaviour");
				FUN_04aa56bc(uVar4,uVar5,0);
			}
			uVar5 = func_0x02600a20(&Method_UnityEngine_MonoBehaviour_StartCoroutine__);
			FUN_02600b5c(uVar4,uVar5);
		}
		return;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class MatchLocalFlow.<BackWhenTripEnds>d__50 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 515
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public MatchLocalFlow <>4__this; // 0x20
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
		bool bVar1;
		int d;
		Wardraft_Match_MatchDirector_o *x;
		Wardraft_Match_MatchLocalFlow_o *pWVar2;
		float fVar3;

		pWVar2 = this.__4__this;
		if (this.__1__state == 1) {
			this.__1__state = -1;
		}
		else {
			if (this.__1__state != 0) {
				return false;
			}
			this.__1__state = -1;
			fVar3 = UnityEngine_Time.get_unscaledTime();
			this._until_5__2 = fVar3 + 60.0;
		}
		if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = Wardraft_CargoPlane_PlaneFlow.get_Busy();
		if ((bVar1) && (fVar3 = UnityEngine_Time.get_unscaledTime(), fVar3 < this._until_5__2)) {
			this.__2__current = 0x0;
			func_0x026009b8(&this.__2__current,0);
			this.__1__state = 1;
			return true;
		}
		if (pWVar2 == null) {
		LAB_027fc3cc:
			ThrowNullReferenceException();
		}
		pWVar2.refusedBack = 0x0;
		func_0x026009b8(&pWVar2.refusedBack,0);
		if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		d = Wardraft_CargoPlane_Destinations.get_Current();
		bVar1 = Wardraft_CargoPlane_Destinations.IsMatch(d);
		if (bVar1) {
			x = pWVar2.director;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(x,null);
			if (bVar1) {
				if (pWVar2.director == null) goto LAB_027fc3cc;
				bVar1 = Wardraft_Match_MatchDirector.get_LocalInMatch(pWVar2.director);
				if (!bVar1) {
					if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_CargoPlane_PlaneFlow.TravelBackToPlane();
				}
			}
		}
		return false;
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Match_MatchLocalFlow_<BackWhenTripEnds>d__50_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class MatchLocalFlow.<GoToLobby>d__95 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 516
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public MatchLocalFlow <>4__this; // 0x20
	public bool fromMatch; // 0x28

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
		uint uVar1;
		System_String_o *what;
		bool bVar2;
		System_Action_o **ppSVar3;
		Wardraft_Match_MatchLocalFlow_o *pWVar4;
		MethodInfo *extraout_x1;
		MethodInfo *in_x2;
		Wardraft_CargoPlane_CloudFall_o *pWVar5;
		System_Action_o *__this_00;
		UnityEngine_Object_o *x;
		UnityEngine_Camera_o *pUVar6;
		Wardraft_Match_MatchLocalFlow___c_o *object;
		float fVar7;

		uVar1 = this.__1__state + 3;
		if ((5 < uVar1) || ((1 << (ulong)(uVar1 & 0x1f) & 0x31U) == 0)) {
			return;
		}
		pWVar4 = this.__4__this;
		this.__1__state = -1;
		if (pWVar4 == null) {
			ThrowNullReferenceException(0,method);
		}
		pWVar4.where = 1;
		pWVar4.spawning = false;
		what = "lobby: fade-in";
		pWVar4.blackUntilPlaced = false;
		if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Loading_LoadingScreen.Complete();
		if ((Wardraft_Match_MatchLocalFlow_<>c_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		__this_00 = Wardraft_Match_MatchLocalFlow_<>c.__9__96_0;
		if (__this_00 == null) {
			if ((Wardraft_Match_MatchLocalFlow_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			object = Wardraft_Match_MatchLocalFlow_<>c.__9;
			__this_00 = func_0x02600c80(System_Action_TypeInfo);
			in_x2 = Method_Wardraft_Match_MatchLocalFlow_<>c_<FadeIn>b__96_0__;
			System_Action.ctor(__this_00,object, (longlong)Method_Wardraft_Match_MatchLocalFlow_<>c_<FadeIn>b__96_0__);
			ppSVar3 = &Wardraft_Match_MatchLocalFlow_<>c.__9__96_0;
			*ppSVar3 = __this_00;
			func_0x026009b8(ppSVar3,__this_00);
		}
		if ((Wardraft_Match_MatchLocalFlow_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Match_MatchLocalFlow.Step(what,__this_00,in_x2);
		pWVar5 = Wardraft_CargoPlane_CloudFall.instance;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Inequality(pWVar5,null);
		if (bVar2) {
			pWVar5 = Wardraft_CargoPlane_CloudFall.instance;
			if (pWVar5.active != false) {
				if (pWVar5.active == false) {
					return;
				}
				pWVar5.releasing = true;
				pWVar5.target = 0.0;
				x = pWVar5.wind;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Object.op_Inequality(x,null);
				if (bVar2) {
					fVar7 = UnityEngine_AudioSource.get_volume(pWVar5.wind);
				}
				else {
					fVar7 = 0.3;
				}
				if (fVar7 <= 0.05) {
					fVar7 = 0.05;
				}
				pWVar5.rate = fVar7 / 1.4;
				if (pWVar5.masked != false) {
					pWVar5.masked = false;
					pUVar6 = pWVar5.cam;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar2 = UnityEngine_Object.op_Equality(pUVar6,null);
					if (!bVar2) {
						if (pWVar5.cam != null) {
							UnityEngine_Camera.set_cullingMask(pWVar5.cam,pWVar5.savedMask);
							if (pWVar5.cam != null) {
								UnityEngine_Camera.set_clearFlags(pWVar5.cam,pWVar5.savedClear);
								pUVar6 = pWVar5.cam;
								if (pUVar6 != null) {
									if (pcRam0000000005e19cd8 == (code *)0x0) {
										pcRam0000000005e19cd8 = (code *)func_0x026009d0(&UNK_0116e73a /* constant table: int[] {1953066581, 1735279993, 778399337, 1701667139} */,0);
									}
									(*pcRam0000000005e19cd8)(pUVar6,&stack0xffffffffffffffd0);
									return;
								}
							}
						}
						ThrowNullReferenceException();
					}
				}
				return;
			}
		}
		return;
	}

	private bool MoveNext()
	{
		int iVar1;
		System_String_o *what;
		bool bVar2;
		Wardraft_Combat_ScreenFx_o *__this_00;
		Wardraft_Match_DeathmatchSettings_o *pWVar3;
		System_Collections_IEnumerator_o *pSVar4;
		System_Action_o **ppSVar5;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *in_x2;
		MethodInfo *pMVar6;
		Wardraft_Match_MatchLocalFlow_o *object;
		System_Action_o *pSVar7;
		Wardraft_Match_MatchLocalFlow___c_o *object_00;

		iVar1 = this.__1__state;
		object = this.__4__this;
		if (iVar1 == 2) {
			this.__1__state = -3;
			pSVar7 = func_0x02600c80(System_Action_TypeInfo,method);
			pMVar6 = Method_Wardraft_Match_MatchLocalFlow_PlaceAtLobby__;
			System_Action.ctor(pSVar7,object, (longlong)Method_Wardraft_Match_MatchLocalFlow_PlaceAtLobby__);
			if ((Wardraft_Match_MatchLocalFlow_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Match_MatchLocalFlow.Step("lobby: place",pSVar7,pMVar6);
			Wardraft_Match_MatchLocalFlow_<GoToLobby>d__95.<>m__Finally1(this,method_01);
		LAB_027fc784:
			bVar2 = false;
		}
		else {
			if (iVar1 == 1) {
				this.__1__state = -3;
			}
			else {
				if (iVar1 != 0) goto LAB_027fc784;
				this.__1__state = -1;
				object.spawning = true;
				if ((Wardraft_Combat_ScreenFx_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				__this_00 = Wardraft_Combat_ScreenFx.Get();
				this.__1__state = -3;
				if (this.fromMatch != false) {
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					in_x2 = 0x0;
					bVar2 = UnityEngine_Object.op_Inequality(__this_00,null);
					if (bVar2) {
						if ((Wardraft_Match_MatchLocalFlow_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pWVar3 = Wardraft_Match_DeathmatchSettings.Get();
						Wardraft_Combat_ScreenFx.FadeTo(__this_00,1.0,pWVar3.fadeToResults);
						pWVar3 = Wardraft_Match_DeathmatchSettings.Get();
						if (pWVar3 != null) {
							pSVar4 = Wardraft_Match_MatchLocalFlow.WaitReal(pWVar3.fadeToResults,400,method_00);
							this.__2__current = pSVar4;
							func_0x026009b8();
							this.__1__state = 1;
							return true;
						}
						ThrowNullReferenceException();
					}
				}
			}
			if ((Wardraft_Match_MatchLocalFlow_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			what = "lobby: revive";
			pSVar7 = Wardraft_Match_MatchLocalFlow_<>c.__9__95_0;
			if (pSVar7 == null) {
				if ((Wardraft_Match_MatchLocalFlow_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				object_00 = Wardraft_Match_MatchLocalFlow_<>c.__9;
				pSVar7 = func_0x02600c80(System_Action_TypeInfo);
				in_x2 = Method_Wardraft_Match_MatchLocalFlow_<>c_<GoToLobby>b__95_0__;
				System_Action.ctor(pSVar7,object_00, (longlong)Method_Wardraft_Match_MatchLocalFlow_<>c_<GoToLobby>b__95_0__);
				ppSVar5 = &Wardraft_Match_MatchLocalFlow_<>c.__9__95_0;
				*ppSVar5 = pSVar7;
				func_0x026009b8(ppSVar5,pSVar7);
			}
			if ((Wardraft_Match_MatchLocalFlow_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Match_MatchLocalFlow.Step(what,pSVar7,in_x2);
			pSVar7 = func_0x02600c80(System_Action_TypeInfo);
			pMVar6 = Method_Wardraft_Match_DeathmatchItems_StripLocal__;
			System_Action.ctor(pSVar7,0x0, (longlong)Method_Wardraft_Match_DeathmatchItems_StripLocal__);
			Wardraft_Match_MatchLocalFlow.Step("lobby: strip",pSVar7,pMVar6);
			this.__2__current = 0x0;
			func_0x026009b8(&this.__2__current,0);
			bVar2 = true;
			this.__1__state = 2;
		}
		return bVar2;
	}

	private void <>m__Finally1()
	{
		System_String_o *what;
		bool bVar1;
		System_Action_o **ppSVar2;
		Wardraft_Match_MatchLocalFlow_o *pWVar3;
		MethodInfo *extraout_x1;
		MethodInfo *in_x2;
		Wardraft_CargoPlane_CloudFall_o *pWVar4;
		System_Action_o *__this_00;
		UnityEngine_Object_o *x;
		UnityEngine_Camera_o *pUVar5;
		Wardraft_Match_MatchLocalFlow___c_o *object;
		float fVar6;

		pWVar3 = this.__4__this;
		this.__1__state = -1;
		if (pWVar3 == null) {
			ThrowNullReferenceException(0,method);
		}
		pWVar3.where = 1;
		pWVar3.spawning = false;
		what = "lobby: fade-in";
		pWVar3.blackUntilPlaced = false;
		if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Loading_LoadingScreen.Complete();
		if ((Wardraft_Match_MatchLocalFlow_<>c_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		__this_00 = Wardraft_Match_MatchLocalFlow_<>c.__9__96_0;
		if (__this_00 == null) {
			if ((Wardraft_Match_MatchLocalFlow_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			object = Wardraft_Match_MatchLocalFlow_<>c.__9;
			__this_00 = func_0x02600c80(System_Action_TypeInfo);
			in_x2 = Method_Wardraft_Match_MatchLocalFlow_<>c_<FadeIn>b__96_0__;
			System_Action.ctor(__this_00,object, (longlong)Method_Wardraft_Match_MatchLocalFlow_<>c_<FadeIn>b__96_0__);
			ppSVar2 = &Wardraft_Match_MatchLocalFlow_<>c.__9__96_0;
			*ppSVar2 = __this_00;
			func_0x026009b8(ppSVar2,__this_00);
		}
		if ((Wardraft_Match_MatchLocalFlow_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Match_MatchLocalFlow.Step(what,__this_00,in_x2);
		pWVar4 = Wardraft_CargoPlane_CloudFall.instance;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar4,null);
		if (bVar1) {
			pWVar4 = Wardraft_CargoPlane_CloudFall.instance;
			if (pWVar4.active != false) {
				if (pWVar4.active == false) {
					return;
				}
				pWVar4.releasing = true;
				pWVar4.target = 0.0;
				x = pWVar4.wind;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Inequality(x,null);
				if (bVar1) {
					fVar6 = UnityEngine_AudioSource.get_volume(pWVar4.wind);
				}
				else {
					fVar6 = 0.3;
				}
				if (fVar6 <= 0.05) {
					fVar6 = 0.05;
				}
				pWVar4.rate = fVar6 / 1.4;
				if (pWVar4.masked != false) {
					pWVar4.masked = false;
					pUVar5 = pWVar4.cam;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar1 = UnityEngine_Object.op_Equality(pUVar5,null);
					if (!bVar1) {
						if (pWVar4.cam != null) {
							UnityEngine_Camera.set_cullingMask(pWVar4.cam,pWVar4.savedMask);
							if (pWVar4.cam != null) {
								UnityEngine_Camera.set_clearFlags(pWVar4.cam,pWVar4.savedClear);
								pUVar5 = pWVar4.cam;
								if (pUVar5 != null) {
									if (pcRam0000000005e19cd8 == (code *)0x0) {
										pcRam0000000005e19cd8 = (code *)func_0x026009d0(&UNK_0116e73a /* constant table: int[] {1953066581, 1735279993, 778399337, 1701667139} */,0);
									}
									(*pcRam0000000005e19cd8)(pUVar5,&stack0xffffffffffffffd0);
									return;
								}
							}
						}
						ThrowNullReferenceException();
					}
				}
				return;
			}
		}
		return;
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Match_MatchLocalFlow_<GoToLobby>d__95_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class MatchLocalFlow.<GoToMatch>d__104 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 517
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public MatchLocalFlow <>4__this; // 0x20
	private MatchLocalFlow.<>c__DisplayClass104_0 <>8__1; // 0x28
	private float <until>5__2; // 0x30
	private int <f>5__3; // 0x34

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
		System_String_o *what;
		bool bVar1;
		System_Action_o **ppSVar2;
		Wardraft_Match_MatchLocalFlow_o *pWVar3;
		MethodInfo *extraout_x1;
		MethodInfo *in_x2;
		Wardraft_CargoPlane_CloudFall_o *pWVar4;
		System_Action_o *__this_00;
		UnityEngine_Object_o *x;
		UnityEngine_Camera_o *pUVar5;
		Wardraft_Match_MatchLocalFlow___c_o *object;
		float fVar6;

		if ((this.__1__state != 1) && (this.__1__state != -3)) {
			return;
		}
		pWVar3 = this.__4__this;
		this.__1__state = -1;
		if (pWVar3 == null) {
			ThrowNullReferenceException(0,method);
		}
		pWVar3.where = 2;
		pWVar3.spawning = false;
		what = "match: fade-in";
		if (pWVar3.blackUntilPlaced == false) {
			return;
		}
		pWVar3.blackUntilPlaced = false;
		if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Loading_LoadingScreen.Complete();
		if ((Wardraft_Match_MatchLocalFlow_<>c_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		__this_00 = Wardraft_Match_MatchLocalFlow_<>c.__9__96_0;
		if (__this_00 == null) {
			if ((Wardraft_Match_MatchLocalFlow_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			object = Wardraft_Match_MatchLocalFlow_<>c.__9;
			__this_00 = func_0x02600c80(System_Action_TypeInfo);
			in_x2 = Method_Wardraft_Match_MatchLocalFlow_<>c_<FadeIn>b__96_0__;
			System_Action.ctor(__this_00,object, (longlong)Method_Wardraft_Match_MatchLocalFlow_<>c_<FadeIn>b__96_0__);
			ppSVar2 = &Wardraft_Match_MatchLocalFlow_<>c.__9__96_0;
			*ppSVar2 = __this_00;
			func_0x026009b8(ppSVar2,__this_00);
		}
		if ((Wardraft_Match_MatchLocalFlow_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Match_MatchLocalFlow.Step(what,__this_00,in_x2);
		pWVar4 = Wardraft_CargoPlane_CloudFall.instance;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar4,null);
		if (bVar1) {
			pWVar4 = Wardraft_CargoPlane_CloudFall.instance;
			if (pWVar4.active != false) {
				if (pWVar4.active == false) {
					return;
				}
				pWVar4.releasing = true;
				pWVar4.target = 0.0;
				x = pWVar4.wind;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Inequality(x,null);
				if (bVar1) {
					fVar6 = UnityEngine_AudioSource.get_volume(pWVar4.wind);
				}
				else {
					fVar6 = 0.3;
				}
				if (fVar6 <= 0.05) {
					fVar6 = 0.05;
				}
				pWVar4.rate = fVar6 / 1.4;
				if (pWVar4.masked != false) {
					pWVar4.masked = false;
					pUVar5 = pWVar4.cam;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar1 = UnityEngine_Object.op_Equality(pUVar5,null);
					if (!bVar1) {
						if (pWVar4.cam != null) {
							UnityEngine_Camera.set_cullingMask(pWVar4.cam,pWVar4.savedMask);
							if (pWVar4.cam != null) {
								UnityEngine_Camera.set_clearFlags(pWVar4.cam,pWVar4.savedClear);
								pUVar5 = pWVar4.cam;
								if (pUVar5 != null) {
									if (pcRam0000000005e19cd8 == (code *)0x0) {
										pcRam0000000005e19cd8 = (code *)func_0x026009d0(&UNK_0116e73a /* constant table: int[] {1953066581, 1735279993, 778399337, 1701667139} */,0);
									}
									(*pcRam0000000005e19cd8)(pUVar5,&stack0xffffffffffffffd0);
									return;
								}
							}
						}
						ThrowNullReferenceException();
					}
				}
				return;
			}
		}
		return;
	}

	private bool MoveNext()
	{
		int iVar1;
		bool bVar2;
		Wardraft_Match_MatchLocalFlow___c__DisplayClass104_0_o *pWVar3;
		System_Action_o *pSVar4;
		MethodInfo *method_00;
		MethodInfo *pMVar5;
		Wardraft_Match_MatchDirector_o *object;
		Wardraft_Match_MatchLocalFlow_o *pWVar6;
		float fVar7;
		undefined1 auVar8 [16];

		auVar8._8_8_ = method;
		auVar8._0_8_ = this;
		pWVar6 = this.__4__this;
		if (this.__1__state == 1) {
			this.__1__state = -3;
			iVar1 = this._f_5__3 + 1;
			this._f_5__3 = iVar1;
			if (399 < iVar1) goto LAB_027fcb38;
			if (pWVar6 == null) {
				ThrowNullReferenceException(auVar8._0_8_,auVar8._8_8_);
			}
		}
		else {
			if (this.__1__state != 0) {
				return false;
			}
			this.__1__state = -1;
			pWVar3 =  func_0x02600c80(Wardraft_Match_MatchLocalFlow_<>c__DisplayClass104_0_TypeInfo);
			System_Object.ctor(pWVar3);
			this.__8__1 = pWVar3;
			func_0x026009b8(&this.__8__1,pWVar3);
			pWVar6.spawning = true;
			this.__8__1.fade = (bool)(pWVar6.blackUntilPlaced ^ 1);
			this.__1__state = -3;
			bVar2 = Wardraft_Match_MatchDirector.HasFreshGrant(pWVar6.director,6.0);
			if (!bVar2) {
				object = pWVar6.director;
				pSVar4 = func_0x02600c80(System_Action_TypeInfo);
				pMVar5 = Method_Wardraft_Match_MatchDirector_RequestSpawn__;
				System_Action.ctor(pSVar4,object, (longlong)Method_Wardraft_Match_MatchDirector_RequestSpawn__);
				if ((Wardraft_Match_MatchLocalFlow_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Match_MatchLocalFlow.Step("match: request spawn",pSVar4,pMVar5);
			}
			fVar7 = UnityEngine_Time.get_unscaledTime();
			this._until_5__2 = fVar7 + 2.5;
			this._f_5__3 = 0;
		}
		if ((pWVar6.director._HasGrant_k__BackingField == false) && (fVar7 = UnityEngine_Time.get_unscaledTime(), fVar7 < this._until_5__2)) {
			Wardraft_Match_MatchDirector.RetrySpawnIfStale(pWVar6.director);
			this.__2__current = 0x0;
			func_0x026009b8(&this.__2__current,0);
			this.__1__state = 1;
			return true;
		}
		LAB_027fcb38:
		if ((Wardraft_Interaction_HandGrabber_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Interaction_HandGrabber_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Interaction_HandGrabber._InputBlocked_k__BackingField = false;
		if (pWVar6 != null) {
			pWVar6.where = 2;
			fVar7 = UnityEngine_Time.get_unscaledTime();
			pWVar6.matchEnteredAt = fVar7;
			if (pWVar6.director != null) {
				pWVar6.enteredRoundStart = pWVar6.director._MatchStartMs_k__BackingField;
				if ((Wardraft_Match_MatchLocalFlow_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Match_MatchLocalFlow.RoundsEntered = Wardraft_Match_MatchLocalFlow.RoundsEntered + 1;
				fVar7 = UnityEngine_Time.get_unscaledTime();
				pWVar6.boundsGraceUntil = fVar7 + 4.0;
				pWVar3 = this.__8__1;
				pSVar4 = func_0x02600c80(System_Action_TypeInfo);
				pMVar5 = Method_Wardraft_Match_MatchLocalFlow_<>c__DisplayClass104_0_<GoToMatch>b__0__;
				System_Action.ctor(pSVar4,pWVar3, (longlong) Method_Wardraft_Match_MatchLocalFlow_<>c__DisplayClass104_0_<GoToMatch>b__0__);
				Wardraft_Match_MatchLocalFlow.Step("match: spawn",pSVar4,pMVar5);
				Wardraft_Match_MatchLocalFlow_<GoToMatch>d__104.<>m__Finally1(this,method_00);
				return false;
			}
			ThrowNullReferenceException();
		}
		ThrowNullReferenceException();
	}

	private void <>m__Finally1()
	{
		System_String_o *what;
		bool bVar1;
		System_Action_o **ppSVar2;
		Wardraft_Match_MatchLocalFlow_o *pWVar3;
		MethodInfo *extraout_x1;
		MethodInfo *in_x2;
		Wardraft_CargoPlane_CloudFall_o *pWVar4;
		System_Action_o *__this_00;
		UnityEngine_Object_o *x;
		UnityEngine_Camera_o *pUVar5;
		Wardraft_Match_MatchLocalFlow___c_o *object;
		float fVar6;

		pWVar3 = this.__4__this;
		this.__1__state = -1;
		if (pWVar3 == null) {
			ThrowNullReferenceException(0,method);
		}
		pWVar3.where = 2;
		pWVar3.spawning = false;
		what = "match: fade-in";
		if (pWVar3.blackUntilPlaced == false) {
			return;
		}
		pWVar3.blackUntilPlaced = false;
		if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Loading_LoadingScreen.Complete();
		if ((Wardraft_Match_MatchLocalFlow_<>c_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		__this_00 = Wardraft_Match_MatchLocalFlow_<>c.__9__96_0;
		if (__this_00 == null) {
			if ((Wardraft_Match_MatchLocalFlow_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			object = Wardraft_Match_MatchLocalFlow_<>c.__9;
			__this_00 = func_0x02600c80(System_Action_TypeInfo);
			in_x2 = Method_Wardraft_Match_MatchLocalFlow_<>c_<FadeIn>b__96_0__;
			System_Action.ctor(__this_00,object, (longlong)Method_Wardraft_Match_MatchLocalFlow_<>c_<FadeIn>b__96_0__);
			ppSVar2 = &Wardraft_Match_MatchLocalFlow_<>c.__9__96_0;
			*ppSVar2 = __this_00;
			func_0x026009b8(ppSVar2,__this_00);
		}
		if ((Wardraft_Match_MatchLocalFlow_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Match_MatchLocalFlow.Step(what,__this_00,in_x2);
		pWVar4 = Wardraft_CargoPlane_CloudFall.instance;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar4,null);
		if (bVar1) {
			pWVar4 = Wardraft_CargoPlane_CloudFall.instance;
			if (pWVar4.active != false) {
				if (pWVar4.active == false) {
					return;
				}
				pWVar4.releasing = true;
				pWVar4.target = 0.0;
				x = pWVar4.wind;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Inequality(x,null);
				if (bVar1) {
					fVar6 = UnityEngine_AudioSource.get_volume(pWVar4.wind);
				}
				else {
					fVar6 = 0.3;
				}
				if (fVar6 <= 0.05) {
					fVar6 = 0.05;
				}
				pWVar4.rate = fVar6 / 1.4;
				if (pWVar4.masked != false) {
					pWVar4.masked = false;
					pUVar5 = pWVar4.cam;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar1 = UnityEngine_Object.op_Equality(pUVar5,null);
					if (!bVar1) {
						if (pWVar4.cam != null) {
							UnityEngine_Camera.set_cullingMask(pWVar4.cam,pWVar4.savedMask);
							if (pWVar4.cam != null) {
								UnityEngine_Camera.set_clearFlags(pWVar4.cam,pWVar4.savedClear);
								pUVar5 = pWVar4.cam;
								if (pUVar5 != null) {
									if (pcRam0000000005e19cd8 == (code *)0x0) {
										pcRam0000000005e19cd8 = (code *)func_0x026009d0(&UNK_0116e73a /* constant table: int[] {1953066581, 1735279993, 778399337, 1701667139} */,0);
									}
									(*pcRam0000000005e19cd8)(pUVar5,&stack0xffffffffffffffd0);
									return;
								}
							}
						}
						ThrowNullReferenceException();
					}
				}
				return;
			}
		}
		return;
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Match_MatchLocalFlow_<GoToMatch>d__104_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class MatchLocalFlow.<PrepareMap>d__64 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 518
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public MatchLocalFlow <>4__this; // 0x20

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
		uint uVar1;
		ulong *puVar2;
		char cVar3;
		bool bVar4;
		UnityEngine_Coroutine_o **ppUVar5;

		uVar1 = this.__1__state + 3;
		if ((uVar1 < 7) && ((1 << (ulong)(uVar1 & 0x1f) & 0x71U) != 0)) {
			this.__1__state = -1;
			if (this.__4__this != null) {
				ppUVar5 = &this.__4__this.preparing;
				*ppUVar5 = 0x0;
				if (iRam0000000006032b30 != 0) {
					puVar2 = (ulong *)(((ulong)ppUVar5 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
					do {
						cVar3 = '\x01';
						bVar4 = (bool)ExclusiveMonitorPass(puVar2,0x10);
						if (bVar4) {
							*puVar2 = *puVar2 | 1L << ((ulong)ppUVar5 >> 0xc & 0x3f);
							cVar3 = ExclusiveMonitorsStatus();
						}
					} while (cVar3 != '\0');
				}
				return;
			}
			ThrowNullReferenceException();
		}
		return;
	}

	private bool MoveNext()
	{
		System_String_o *pSVar1;
		bool bVar2;
		System_Action_o **ppSVar3;
		System_Action_o *pSVar4;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *in_x2;
		MethodInfo *method_00;
		int iVar5;
		Wardraft_Match_MatchLocalFlow_o *object;
		Wardraft_Match_MatchLocalFlow___c_o *pWVar6;

		if ((uint)this.__1__state < 4) {
			object = this.__4__this;
			switch(this.__1__state) {
			case 0:
				this.__1__state = -3;
				if ((Wardraft_Match_MatchLocalFlow_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar1 = "prepare: doors";
				pSVar4 = Wardraft_Match_MatchLocalFlow_<>c.__9__64_0;
				if (pSVar4 == null) {
					if ((Wardraft_Match_MatchLocalFlow_<>c_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pWVar6 = Wardraft_Match_MatchLocalFlow_<>c.__9;
					pSVar4 = func_0x02600c80(System_Action_TypeInfo);
					in_x2 = Method_Wardraft_Match_MatchLocalFlow_<>c_<PrepareMap>b__64_0__;
					System_Action.ctor(pSVar4,pWVar6, (longlong)Method_Wardraft_Match_MatchLocalFlow_<>c_<PrepareMap>b__64_0__);
					ppSVar3 = &Wardraft_Match_MatchLocalFlow_<>c.__9__64_0;
					*ppSVar3 = pSVar4;
					func_0x026009b8(ppSVar3,pSVar4);
				}
				if ((Wardraft_Match_MatchLocalFlow_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Match_MatchLocalFlow.Step(pSVar1,pSVar4,in_x2);
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				this.__1__state = 1;
				return true;
			case 1:
				this.__1__state = -3;
				if ((Wardraft_Match_MatchLocalFlow_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar1 = "prepare: glass / cameras";
				pSVar4 = Wardraft_Match_MatchLocalFlow_<>c.__9__64_1;
				if (pSVar4 == null) {
					if ((Wardraft_Match_MatchLocalFlow_<>c_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pWVar6 = Wardraft_Match_MatchLocalFlow_<>c.__9;
					pSVar4 = func_0x02600c80(System_Action_TypeInfo);
					in_x2 = Method_Wardraft_Match_MatchLocalFlow_<>c_<PrepareMap>b__64_1__;
					System_Action.ctor(pSVar4,pWVar6, (longlong)Method_Wardraft_Match_MatchLocalFlow_<>c_<PrepareMap>b__64_1__);
					ppSVar3 = &Wardraft_Match_MatchLocalFlow_<>c.__9__64_1;
					*ppSVar3 = pSVar4;
					func_0x026009b8(ppSVar3,pSVar4);
				}
				if ((Wardraft_Match_MatchLocalFlow_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Match_MatchLocalFlow.Step(pSVar1,pSVar4,in_x2);
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				iVar5 = 2;
				break;
			case 2:
				this.__1__state = -3;
				pSVar4 = func_0x02600c80(System_Action_TypeInfo);
				method_00 = Method_Wardraft_Match_MatchLocalFlow_<PrepareMap>b__64_2__;
				System_Action.ctor(pSVar4,object, (longlong)Method_Wardraft_Match_MatchLocalFlow_<PrepareMap>b__64_2__);
				if ((Wardraft_Match_MatchLocalFlow_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Match_MatchLocalFlow.Step("prepare: supply drops",pSVar4,method_00);
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				iVar5 = 3;
				break;
			case 3:
				this.__1__state = -3;
				if (object.feed != null) {
					Wardraft_Match_KillFeed.Clear(object.feed);
					method = extraout_x1_00;
				}
				object.mapPrepared = true;
				Wardraft_Match_MatchLocalFlow_<PrepareMap>d__64.<>m__Finally1(this,method);
				goto LAB_027fd04c;
			}
			this.__1__state = iVar5;
			bVar2 = true;
		}
		else {
		LAB_027fd04c:
			bVar2 = false;
		}
		return bVar2;
	}

	private void <>m__Finally1()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		UnityEngine_Coroutine_o **ppUVar4;

		this.__1__state = -1;
		if (this.__4__this != null) {
			ppUVar4 = &this.__4__this.preparing;
			*ppUVar4 = 0x0;
			if (iRam0000000006032b30 != 0) {
				puVar1 = (ulong *)(((ulong)ppUVar4 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
				do {
					cVar2 = '\x01';
					bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
					if (bVar3) {
						*puVar1 = *puVar1 | 1L << ((ulong)ppUVar4 >> 0xc & 0x3f);
						cVar2 = ExclusiveMonitorsStatus();
					}
				} while (cVar2 != '\0');
			}
			return;
		}
		ThrowNullReferenceException();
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Match_MatchLocalFlow_<PrepareMap>d__64_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class MatchLocalFlow.<WaitReal>d__94 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 519
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public float seconds; // 0x20
	public int maxFrames; // 0x24
	private float <until>5__2; // 0x28
	private int <f>5__3; // 0x2C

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
		float fVar2;

		if (this.__1__state == 1) {
			this.__1__state = -1;
			iVar1 = this._f_5__3 + 1;
			this._f_5__3 = iVar1;
		}
		else {
			if (this.__1__state != 0) {
				return false;
			}
			this.__1__state = -1;
			fVar2 = UnityEngine_Time.get_unscaledTime();
			iVar1 = 0;
			this._f_5__3 = 0;
			this._until_5__2 = fVar2 + this.seconds;
		}
		if ((iVar1 < this.maxFrames) && (fVar2 = UnityEngine_Time.get_unscaledTime(), fVar2 < this._until_5__2)) {
			this.__2__current = 0x0;
			func_0x026009b8(&this.__2__current,0);
			this.__1__state = 1;
			return true;
		}
		return false;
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Match_MatchLocalFlow_<WaitReal>d__94_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: Wardraft.Match
public sealed class MatchLocalFlow : MonoBehaviour // TypeDefIndex: 520
{
	// Fields
	private MatchDirector director; // 0x20
	private MatchLocalFlow.Where where; // 0x28
	private bool installed; // 0x2C
	private bool spawning; // 0x2D
	private bool blackUntilPlaced; // 0x2E
	private MatchBoard board; // 0x30
	private MatchHud hud; // 0x38
	private KillFeed feed; // 0x40
	private LaserPointer laser; // 0x48
	private Leaderboard leaderboard; // 0x50
	private MatchPhase lastPhase; // 0x58
	private int lastTick; // 0x5C
	private static readonly Func<NetworkedGrabbable, int, float> LooseLifetimeFn; // 0x0
	[CompilerGenerated]
	private static MatchLocalFlow <Instance>k__BackingField; // 0x8
	private bool directorWasRunning; // 0x60
	private bool restAfterSwitch; // 0x61
	private bool componentsAdded; // 0x62
	private static AnimationCurve voiceCurve; // 0x10
	private float boundsGraceUntil; // 0x64
	private float lobbyPlacedAt; // 0x68
	private float matchEnteredAt; // 0x6C
	private CombatNetwork hookedCore; // 0x70
	private Coroutine refusedBack; // 0x78
	public const float SpawnRefreshLead = 0.9;
	public static bool SpawnRefreshEnabled; // 0x18
	private bool spawnRefreshed; // 0x80
	[CompilerGenerated]
	private static int <SpawnRefreshes>k__BackingField; // 0x1C
	private bool mapPrepared; // 0x81
	private bool spawnAskedEarly; // 0x82
	private Coroutine preparing; // 0x88
	private LootDirector loot; // 0x90
	public static bool ResultsHold; // 0x20
	public static float ResultsHoldSeconds; // 0x24
	public static int ResultsShown; // 0x28
	public static int RoundsEntered; // 0x2C
	public static int RoundFlips; // 0x30
	public static int RoundReentries; // 0x34
	private int enteredRoundStart; // 0x98
	private int lastResultsRoundStart; // 0x9C
	private float resultsSeenAt; // 0xA0
	public static bool HideUntilPlaced; // 0x38
	private float notRunningSince; // 0xA4
	private bool spectatorsCleared; // 0xA8
	public static int StaleSpectatorClears; // 0x3C
	public static bool VisSelfCheck; // 0x40
	public const float VisGraceSeconds = 1.5;
	[CompilerGenerated]
	private static int <VisUnhides>k__BackingField; // 0x44
	private readonly Dictionary<int, float> visHiddenSince; // 0xB0
	private readonly HashSet<int> visUnhidden; // 0xB8
	private float runningSince; // 0xC0
	private float startedAt; // 0xC4

	// Properties
	private static DeathmatchSettings S { get; }
	public bool InLobby { get; }
	public static MatchLocalFlow Instance { get; set; }
	private bool GlobalVoice { get; }
	public static int SpawnRefreshes { get; set; }
	public static bool LocalPlaced { get; }
	public static int VisUnhides { get; set; }

	// Methods

	private static DeathmatchSettings get_S()
	{
		bool bVar1;
		Wardraft_Match_DeathmatchSettings_o *pWVar2;

		pWVar2 = Wardraft_Match_DeathmatchSettings.cached;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(pWVar2,null);
		if (bVar1) {
			pWVar2 =  UnityEngine_Resources.Load<object>("DeathmatchSettings",  Method_UnityEngine_Resources_Load<DeathmatchSettings>__);
			Wardraft_Match_DeathmatchSettings.cached = pWVar2;
			func_0x026009b8(Wardraft_Match_DeathmatchSettings_TypeInfo.static_fields,pWVar2);
		}
		pWVar2 = Wardraft_Match_DeathmatchSettings.cached;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(pWVar2,null);
		if (bVar1) {
			pWVar2 =  UnityEngine_ScriptableObject.CreateInstance<object>( Method_UnityEngine_ScriptableObject_CreateInstance<DeathmatchSettings>__);
			Wardraft_Match_DeathmatchSettings.cached = pWVar2;
			func_0x026009b8(Wardraft_Match_DeathmatchSettings_TypeInfo.static_fields,pWVar2);
		}
		return Wardraft_Match_DeathmatchSettings.cached;
	}

	public bool get_InLobby()
	{
		return this.where == 1;
	}

	[CompilerGenerated]
	public static MatchLocalFlow get_Instance()
	{
		if ((Wardraft_Match_MatchLocalFlow_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Match_MatchLocalFlow._Instance_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Instance(MatchLocalFlow value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Match_MatchLocalFlow_o **ppWVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_Match_MatchLocalFlow_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Match_MatchLocalFlow_TypeInfo,method);
		}
		ppWVar4 = &Wardraft_Match_MatchLocalFlow._Instance_k__BackingField;
		*ppWVar4 = value;
		if (iRam0000000006032b30 != 0) {
			puVar1 = (ulong *)(((ulong)ppWVar4 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
			do {
				cVar2 = '\x01';
				bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
				if (bVar3) {
					*puVar1 = *puVar1 | 1L << ((ulong)ppWVar4 >> 0xc & 0x3f);
					cVar2 = ExclusiveMonitorsStatus();
				}
			} while (cVar2 != '\0');
		}
		return;
	}

	private void Awake()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Match_MatchLocalFlow_o **ppWVar4;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;

		if ((Wardraft_Match_MatchLocalFlow_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Match_MatchLocalFlow_TypeInfo,method);
			method = extraout_x1_00;
		}
		if ((Wardraft_Match_MatchLocalFlow_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Match_MatchLocalFlow_TypeInfo,method);
		}
		ppWVar4 = &Wardraft_Match_MatchLocalFlow._Instance_k__BackingField;
		*ppWVar4 = this;
		if (iRam0000000006032b30 != 0) {
			puVar1 = (ulong *)(((ulong)ppWVar4 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
			do {
				cVar2 = '\x01';
				bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
				if (bVar3) {
					*puVar1 = *puVar1 | 1L << ((ulong)ppWVar4 >> 0xc & 0x3f);
					cVar2 = ExclusiveMonitorsStatus();
				}
			} while (cVar2 != '\0');
		}
		return;
	}

	private void Start()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		System_Action_o *pSVar4;
		System_Action_T1__T2__o *__this_00;
		System_Func_bool__o *__this_01;
		System_Func_bool__o **ppSVar5;
		MethodInfo *extraout_x1;
		Wardraft_Match_MatchDirector_o *pWVar6;

		pWVar6 = this.director;
		pSVar4 = func_0x02600c80(System_Action_TypeInfo,method);
		System_Action.ctor(pSVar4,this, (longlong)Method_Wardraft_Match_MatchLocalFlow_OnMatchReset__);
		if (pWVar6 != null) {
			Wardraft_Match_MatchDirector.add_MatchReset(pWVar6,pSVar4);
			pWVar6 = this.director;
			__this_00 =  func_0x02600c80(System_Action<MatchPhase,_MatchPhase>_TypeInfo);
			System_Action<ByteEnum,_ByteEnum>.ctor(__this_00,this, (longlong)Method_Wardraft_Match_MatchLocalFlow_OnPhaseChanged__, 0x0);
			if (pWVar6 != null) {
				Wardraft_Match_MatchDirector.add_PhaseChanged(pWVar6,__this_00);
				pWVar6 = this.director;
				pSVar4 = func_0x02600c80(System_Action_TypeInfo);
				System_Action.ctor(pSVar4,this, (longlong)Method_Wardraft_Match_MatchLocalFlow_OnLobbyJoin__);
				if (pWVar6 != null) {
					Wardraft_Match_MatchDirector.add_LobbyJoin(pWVar6,pSVar4);
					pWVar6 = this.director;
					pSVar4 = func_0x02600c80(System_Action_TypeInfo);
					System_Action.ctor(pSVar4,this, (longlong)Method_Wardraft_Match_MatchLocalFlow_OnRejoinRefused__);
					if (pWVar6 != null) {
						Wardraft_Match_MatchDirector.add_RejoinRefused(pWVar6,pSVar4);
						pSVar4 = func_0x02600c80(System_Action_TypeInfo);
						System_Action.ctor(pSVar4,this, (longlong)Method_Wardraft_Match_MatchLocalFlow_OnRecentered__);
						Wardraft_Player_XrRecenter.add_Recentered(pSVar4);
						__this_01 = func_0x02600c80(System_Func<bool>_TypeInfo);
						System_Func<bool>.ctor(__this_01,this, (longlong)Method_Wardraft_Match_MatchLocalFlow_<Start>b__23_0__, 0x0);
						ppSVar5 = &Wardraft_Player_XrRecenter.WatchJumps;
						*ppSVar5 = __this_01;
						if (iRam0000000006032b30 != 0) {
							puVar1 = (ulong *)(((ulong)ppSVar5 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
							do {
								cVar2 = '\x01';
								bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
								if (bVar3) {
									*puVar1 = *puVar1 | 1L << ((ulong)ppSVar5 >> 0xc & 0x3f);
									cVar2 = ExclusiveMonitorsStatus();
								}
							} while (cVar2 != '\0');
						}
						return;
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	private void Enter()
	{
		System_String_o **ppSVar1;
		bool bVar2;
		int iVar3;
		Wardraft_Combat_ScreenFx_o *__this_00;
		System_String_o *pSVar4;
		Wardraft_Loading_LoadingScreen_c *method_00;
		undefined8 *puVar5;
		MethodInfo *extraout_x1;
		undefined8 extraout_x1_00;
		undefined8 extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *method_01;
		MethodInfo *extraout_x1_05;
		MethodInfo *extraout_x1_06;
		MethodInfo *pMVar6;
		MethodInfo *method_02;
		undefined8 extraout_x1_07;
		undefined8 extraout_x1_08;
		Wardraft_Loading_LoadingScreen_StaticFields *pWVar7;
		long lVar8;
		ulong uVar9;
		int *piVar10;
		System_String_o *str0;
		Wardraft_Loading_LoadingScreen_o *__this_01;
		Wardraft_Combat_LocalPlayerLife_o *x;
		UnityEngine_Material_o *__this_02;
		UnityEngine_ILogger_o *pUVar11;
		float fVar12;
		undefined8 uVar13;

		Wardraft_Match_MatchLocalFlow.Install(this,method);
		uVar13 = NEON_fmov(0xbf800000,4);
		this.where = 0;
		this.spawning = false;
		this.blackUntilPlaced = true;
		this.runningSince = (float)(int)uVar13;
		this.startedAt = (float)(int)((ulong)uVar13 >> 0x20);
		this.lastPhase = 0;
		if ((Wardraft_Combat_ScreenFx_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		__this_00 = Wardraft_Combat_ScreenFx.Get();
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar2 = UnityEngine_Object.op_Inequality(__this_00,null);
		if ((bVar2) && (bVar2 = Wardraft_CargoPlane_CloudFall.get_Active(), !bVar2)) {
			Wardraft_Combat_ScreenFx.SetFadeInstant(__this_00,1.0);
		}
		if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = Wardraft_Loading_LoadingScreen.get_Active();
		if (!bVar2) {
			return;
		}
		if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar4 = Wardraft_Loading_LoadingScreen.get_Line();
		bVar2 = System_String.op_Equality(pSVar4,"BOARDING THE PLANE");
		if (!bVar2) {
			return;
		}
		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = Wardraft_Match_MatchDirector.get_IsDeathmatch();
		ppSVar1 = &"DEPLOYING TO DEATHMATCH";
		if (!bVar2) {
			ppSVar1 = &"DEPLOYING TO DRAFT ZONE";
		}
		str0 = *ppSVar1;
		pSVar4 = Wardraft_Maps_MapNames.get_Match();
		pSVar4 = System_String.Concat(str0,"  -  ",pSVar4);
		if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Loading_LoadingScreen_TypeInfo);
		}
		uVar13 = 0;
		if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			uVar13 = extraout_x1_01;
		}
		if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		__this_01 = Wardraft_Loading_LoadingScreen._Instance_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar2 = UnityEngine_Object.op_Equality(__this_01,null);
		if (bVar2) {
			method_00 = Wardraft_Loading_LoadingScreen_TypeInfo;
			if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
				method_00 = func_0x02600b6c();
			}
			Wardraft_Loading_LoadingScreen.Install(method_00);
			if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			__this_01 = Wardraft_Loading_LoadingScreen._Instance_k__BackingField;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar2 = UnityEngine_Object.op_Equality(__this_01,null);
			if (bVar2) {
				return;
			}
		}
		bVar2 = System_String.IsNullOrEmpty(pSVar4);
		if (bVar2) {
			pMVar6 = extraout_x1_02;
			if (__this_01 == null) {
		LAB_02858810:
				ThrowNullReferenceException();
			}
		}
		else {
			if ((pSVar4 == null) || (pSVar4 = System_String.ToUpperInvariant(pSVar4), __this_01 == null)) goto LAB_02858810;
			__this_01.line = pSVar4;
			func_0x026009b8();
			pMVar6 = extraout_x1_03;
		}
		if (((__this_01.active != false) && (__this_01.exploding == false)) && (__this_01.fadeOutAt < 0.0)) {
			return;
		}
		Wardraft_Loading_LoadingScreen.Build(__this_01,pMVar6);
		Wardraft_Loading_LoadingScreen.ClearWarm(__this_01,method_01);
		__this_01.completeAsked = false;
		__this_01.exploding = false;
		__this_01.guardBegun = false;
		__this_01.active = true;
		__this_01.mapReadySince = -1.0;
		fVar12 = UnityEngine_Time.get_realtimeSinceStartup();
		__this_01.begunAt = fVar12;
		__this_01.readyAt = -1.0;
		__this_01.worstMs = 0.0;
		iVar3 = UnityEngine_Time.get_frameCount();
		__this_01.stageAt = __this_01.begunAt;
		__this_01.startFrame = iVar3;
		__this_01.shown = 0.0;
		__this_01.target = 0.02;
		__this_01.explodeAt = -1.0;
		__this_01.fadeOutAt = -1.0;
		__this_01.popPlayed = false;
		__this_01.tau = 1.4;
		__this_01.stage = 0;
		__this_01.floor = 0.02;
		__this_01.ceiling = 0.45;
		__this_01.pinPlayed = false;
		__this_01.whooshPlayed = false;
		if ((Wardraft_Combat_LocalPlayerLife_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Combat_LocalPlayerLife_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		x = Wardraft_Combat_LocalPlayerLife._Instance_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar2 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar2) {
			if (x == null) goto LAB_02858bbc;
			iVar3 = x._Respawns_k__BackingField;
		}
		else {
			iVar3 = 0;
		}
		__this_01.respawnsAtBegin = iVar3;
		__this_01.mapAtBegin = Wardraft_Maps_MapState._Current_k__BackingField;
		func_0x026009b8(&__this_01.mapAtBegin);
		__this_01.sawPending = Wardraft_Maps_MapState.Pending;
		if (__this_01.loadTuned == false) {
			if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iVar3 = UnityEngine_Application.get_backgroundLoadingPriority();
			__this_01.savedPriority = iVar3;
			__this_01.loadTuned = true;
		}
		if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		UnityEngine_Application.set_backgroundLoadingPriority(1);
		iVar3 = UnityEngine_QualitySettings.get_asyncUploadBufferSize();
		pMVar6 = extraout_x1_05;
		if (iVar3 < 0x40) {
			UnityEngine_QualitySettings.set_asyncUploadBufferSize(0x40);
			UnityEngine_QualitySettings.set_asyncUploadPersistentBuffer(true);
			pMVar6 = extraout_x1_06;
		}
		Wardraft_Loading_LoadingScreen.Mask(__this_01,pMVar6);
		__this_01.placed = false;
		__this_01.sliding = false;
		fVar12 = UnityEngine_Time.get_realtimeSinceStartup();
		__this_01.waitHeadSince = fVar12;
		__this_02 = __this_01.mat;
		if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if (__this_02 != null) {
			UnityEngine_Material.SetFloat(__this_02,Wardraft_Loading_LoadingScreen.FadeId,1.0);
			__this_01.fade = 1.0;
			if ((Wardraft_Loading_LoadingCompositorLayer_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			__this_01.submitsAtBegin = Wardraft_Loading_LoadingCompositorLayer.Submits;
			pWVar7 = Wardraft_Loading_LoadingScreen_TypeInfo.static_fields;
			pWVar7.LayerFrames = 0;
			pWVar7.EyeQuadFrames = 0;
			__this_01.longestMs = 0.0;
			if (__this_01.quad != null) {
				UnityEngine_Renderer.set_enabled(__this_01.quad,false);
				Wardraft_Loading_LoadingScreen.TryPlace(__this_01,method_02);
				if ((Wardraft_Loading_PlayerReady_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Loading_PlayerReady.SyncNow();
				pSVar4 = System_String.Concat("[Loading] up: '",__this_01.line,"'");
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Debug_TypeInfo);
				}
				uVar13 = 0;
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					uVar13 = extraout_x1_08;
				}
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pUVar11 = UnityEngine_Debug.s_Logger;
				lVar8 = *(long *)pUVar11;
				uVar9 = (ulong)*(ushort *)(lVar8 + 0x12e);
				if (uVar9 != 0) {
					piVar10 = (int *)(*(long *)(lVar8 + 0xb0) + 8);
					do {
						if (*(UnityEngine_ILogger_c **)(piVar10 + -2) == UnityEngine_ILogger_TypeInfo) {
							puVar5 = (undefined8 *)(lVar8 + (long)(*piVar10 + 3) * 0x10 + 0x138);
							goto LAB_05438b74;
						}
						uVar9 = uVar9 - 1;
						piVar10 = piVar10 + 4;
					} while (uVar9 != 0);
				}
				puVar5 = (undefined8 *)func_0x025e35b8(pUVar11,UnityEngine_ILogger_TypeInfo,3);
		LAB_05438b74:
				(*(code *)*puVar5)(pUVar11,3,pSVar4,puVar5[1]);
				return;
			}
		}
		LAB_02858bbc:
		ThrowNullReferenceException();
	}

	private void ReArrive()
	{
		Il2CppObject *arg0;
		System_String_o *message;
		System_Collections_IEnumerator_o *routine;
		MethodInfo *method_00;
		MethodInfo *method_01;
		UnityEngine_Coroutine_o *pUVar1;
		int iStack_34;

		iStack_34 = this.where;
		arg0 = func_0x02600b74(Wardraft_Match_MatchLocalFlow_Where_TypeInfo,&iStack_34);
		message = System_String.Format("[MatchFlow] new match session (was {0}): arriving fresh",arg0);
		if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Debug_TypeInfo);
		}
		UnityEngine_Debug.Log(message);
		pUVar1 = this.refusedBack;
		UnityEngine_MonoBehaviour.StopAllCoroutines(this);
		this.preparing = 0x0;
		func_0x026009b8(&this.preparing,0);
		if (pUVar1 == null) {
			pUVar1 = 0x0;
		}
		else {
			routine = Wardraft_Match_MatchLocalFlow.BackWhenTripEnds(this,method_00);
			pUVar1 = UnityEngine_MonoBehaviour.StartCoroutine(this,routine);
		}
		this.refusedBack = pUVar1;
		func_0x026009b8(&this.refusedBack);
		Wardraft_Match_MatchLocalFlow.Enter(this,method_01);
		return;
	}

	private void Exit()
	{
		Wardraft_Interaction_HandGrabber_c *method_00;
		Il2CppObject *__this_00;
		bool bVar1;
		System_Func_bool__o **ppSVar2;
		Wardraft_Combat_LocalPlayerLife_SpawnSpotProvider_o **ppWVar3;
		System_Action_o **ppSVar4;
		System_Action_List_NetworkedGrabbable___Vector3__o **ppSVar5;
		System_Func_float__o **ppSVar6;
		System_Func_int__bool__o **ppSVar7;
		System_Func_AnimationCurve__o **ppSVar8;
		Wardraft_Match_SupplyDrops_o *__this_01;
		Wardraft_Combat_CombatNetwork_o *__this_02;
		System_Collections_Generic_Dictionary_ValueCollection_TKey__TValue__o *__this_03;
		System_String_o *pSVar9;
		Wardraft_Holster_AmmoPouch_StaticFields *pWVar10;
		Wardraft_Network_Items_ItemNetwork_o *pWVar11;
		System_Func_NetworkedGrabbable__int__float__o **ppSVar12;
		Wardraft_Match_MatchBoard_o *x;
		Wardraft_Match_LaserPointer_o *x_00;
		Wardraft_Combat_LootDirector_o *x_01;
		System_Func_NetworkedGrabbable__int__float__o *d1;
		System_Collections_Generic_Dictionary_ValueCollection_Enumerator_TKey__TValue__o SStack_78;
		System_Collections_Generic_Dictionary_ValueCollection_Enumerator_TKey__TValue__o SStack_60;

		SStack_60._dictionary = 0x0;
		SStack_60._index = 0;
		SStack_60._version = 0;
		SStack_60._currentValue = 0x0;
		if (this.installed != false) {
			UnityEngine_MonoBehaviour.StopAllCoroutines(this);
			this.preparing = 0x0;
			func_0x026009b8(&this.preparing,0);
			*(undefined4 *)((long)&this.where + 3) = 0;
			this.where = 0;
			if ((Wardraft_Combat_LocalPlayerLife_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			ppSVar2 = &Wardraft_Combat_LocalPlayerLife.ModeHandlesSessionSpawn;
			*ppSVar2 = 0x0;
			func_0x026009b8(ppSVar2,0);
			ppWVar3 = &Wardraft_Combat_LocalPlayerLife.ModeSpawn;
			*ppWVar3 = 0x0;
			func_0x026009b8(ppWVar3,0);
			ppSVar4 = &Wardraft_Combat_LocalPlayerLife.ModeLoadout;
			*ppSVar4 = 0x0;
			func_0x026009b8(ppSVar4,0);
			ppSVar5 = &Wardraft_Combat_LocalPlayerLife.ModeDeathDrops;
			*ppSVar5 = 0x0;
			func_0x026009b8(ppSVar5,0);
			ppSVar6 = &Wardraft_Combat_LocalPlayerLife.ModeRespawnDelay;
			*ppSVar6 = 0x0;
			func_0x026009b8(ppSVar6,0);
			ppSVar4 = &Wardraft_Combat_LocalPlayerLife.ModeDied;
			*ppSVar4 = 0x0;
			func_0x026009b8(ppSVar4,0);
			ppSVar2 = &Wardraft_Combat_LocalPlayerLife.ModeRespawnReady;
			*ppSVar2 = 0x0;
			func_0x026009b8(ppSVar2,0);
			ppSVar2 = &Wardraft_Combat_LocalPlayerLife.ModeRespawnAllowed;
			*ppSVar2 = 0x0;
			func_0x026009b8(ppSVar2,0);
			if ((Wardraft_Holster_KnifeHolster_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			ppSVar2 = &Wardraft_Holster_KnifeHolster.ModeSuppressed;
			*ppSVar2 = 0x0;
			func_0x026009b8(ppSVar2,0);
			if ((Wardraft_Holster_AmmoPouch_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Holster_AmmoPouch_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar10 = Wardraft_Holster_AmmoPouch_TypeInfo.static_fields;
			(pWVar10._ModeOverride_k__BackingField).hasValue = false;
			*(undefined3 *)&(pWVar10._ModeOverride_k__BackingField).field_0x1 = 0;
			(pWVar10._ModeOverride_k__BackingField).value = 0;
			ppSVar2 = &Wardraft_Voice_VoiceSpeakerSetup.GlobalVoice;
			*ppSVar2 = 0x0;
			func_0x026009b8(ppSVar2,0);
			ppSVar7 = &Wardraft_Voice_VoiceSpeakerSetup.GlobalVoiceFor;
			*ppSVar7 = 0x0;
			func_0x026009b8(ppSVar7,0);
			ppSVar8 = &Wardraft_Voice_VoiceSpeakerSetup.ProximityRolloff;
			*ppSVar8 = 0x0;
			func_0x026009b8(ppSVar8,0);
			Wardraft_Maps_MapBoundsGuard.ModeSuppressed = 0x0;
			func_0x026009b8(Wardraft_Maps_MapBoundsGuard_TypeInfo.static_fields,0);
			if ((Wardraft_Rendering_LobbyViewFreeze_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Rendering_LobbyViewFreeze.Unfreeze();
			x = this.board;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(x,null);
			if (bVar1) {
				if (this.board == null) goto LAB_027f6f74;
				Wardraft_Match_MatchBoard.Show(this.board,false,false);
			}
			x_00 = this.laser;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(x_00,null);
			if (bVar1) {
				if (this.laser == null) goto LAB_027f6f74;
				this.laser.Active = false;
			}
			if (this.feed != null) {
				Wardraft_Match_KillFeed.Clear(this.feed);
			}
			__this_01 =  UnityEngine_Component.GetComponent<object>(this,  Method_UnityEngine_Component_GetComponent<SupplyDrops>__);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar1 = UnityEngine_Object.op_Inequality(__this_01,null);
			if (bVar1) {
				if (__this_01 == null) goto LAB_027f6f74;
				Wardraft_Match_SupplyDrops.ClearAll(__this_01);
			}
			x_01 = this.loot;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(x_01,null);
			if (bVar1) {
				if (this.loot == null) goto LAB_027f6f74;
				UnityEngine_Behaviour.set_enabled(this.loot,true);
			}
			pWVar11 = Wardraft_Network_Items_ItemNetwork._Main_k__BackingField;
			if (pWVar11 != null) {
				ppSVar12 = &pWVar11._LooseLifetimeFor_k__BackingField;
				d1 = *ppSVar12;
				if ((Wardraft_Match_MatchLocalFlow_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = System_Delegate.op_Equality(d1,  Wardraft_Match_MatchLocalFlow.LooseLifetimeFn);
				if (bVar1) {
					*ppSVar12 = 0x0;
					func_0x026009b8(ppSVar12,0);
				}
			}
			if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			__this_02 = Wardraft_Combat_CombatNetwork._Main_k__BackingField;
			if (__this_02 != null) {
				__this_03 =  Wardraft_Combat_CombatNetwork.get_Players(__this_02);
				if (__this_03 == null)
				{
		LAB_027f6f74:
					ThrowNullReferenceException();
				}
				System_Collections_Generic_Dictionary_ValueCollection<int,_object>.GetEnumerator(&SStack_78,__this_03,  Method_System_Collections_Generic_Dictionary_ValueCollection<int,_PlayerCombatState>_GetEnumerator__);
				SStack_60._index = SStack_78._index;
				SStack_60._version = SStack_78._version;
				SStack_60._dictionary = SStack_78._dictionary;
				SStack_60._currentValue = SStack_78._currentValue;
				while (bVar1 = System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_object>.MoveNext(&SStack_60,  Method_System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_PlayerCombatState>_MoveNext__), __this_00 = SStack_60._currentValue, bVar1) {
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar1 = UnityEngine_Object.op_Inequality(__this_00,null);
					if (bVar1) {
						Wardraft_Combat_PlayerCombatState.SetSpectator(__this_00,false);
					}
				}
				System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_object>.Dispose(&SStack_60,  Method_System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_PlayerCombatState>_Dispose__);
			}
			if ((Wardraft_Interaction_HandGrabber_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Interaction_HandGrabber_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			method_00 = Wardraft_Interaction_HandGrabber_TypeInfo;
			Wardraft_Interaction_HandGrabber._InputBlocked_k__BackingField = false;
			pSVar9 = Wardraft_Match_ModeNames.get_Current(method_00);
			pSVar9 = System_String.Concat("[MatchFlow] left ",pSVar9,": mode hooks removed");
			if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Debug_TypeInfo);
			}
			UnityEngine_Debug.Log(pSVar9);
		}
		return;
	}

	private void OnDestroy()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		System_Action_o *pSVar4;
		System_Action_T1__T2__o *__this_00;
		Wardraft_Match_MatchLocalFlow_o **ppWVar5;
		MethodInfo *extraout_x1;
		Wardraft_Match_MatchDirector_o *pWVar6;
		Wardraft_Combat_CombatNetwork_o *__this_01;
		Wardraft_Match_MatchLocalFlow_o *x;

		pWVar6 = this.director;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar3 = UnityEngine_Object.op_Inequality(pWVar6,null);
		if (bVar3) {
			pWVar6 = this.director;
			pSVar4 = func_0x02600c80(System_Action_TypeInfo);
			System_Action.ctor(pSVar4,this, (longlong)Method_Wardraft_Match_MatchLocalFlow_OnMatchReset__);
			if (pWVar6 != null) {
				Wardraft_Match_MatchDirector.remove_MatchReset(pWVar6,pSVar4);
				pWVar6 = this.director;
				__this_00 =  func_0x02600c80(System_Action<MatchPhase,_MatchPhase>_TypeInfo);
				System_Action<ByteEnum,_ByteEnum>.ctor(__this_00,this, (longlong)Method_Wardraft_Match_MatchLocalFlow_OnPhaseChanged__, 0x0);
				if (pWVar6 != null) {
					Wardraft_Match_MatchDirector.remove_PhaseChanged(pWVar6,__this_00);
					pWVar6 = this.director;
					pSVar4 = func_0x02600c80(System_Action_TypeInfo);
					System_Action.ctor(pSVar4,this, (longlong)Method_Wardraft_Match_MatchLocalFlow_OnLobbyJoin__);
					if (pWVar6 != null) {
						Wardraft_Match_MatchDirector.remove_LobbyJoin(pWVar6,pSVar4);
						pWVar6 = this.director;
						pSVar4 = func_0x02600c80(System_Action_TypeInfo);
						System_Action.ctor(pSVar4,this, (longlong)Method_Wardraft_Match_MatchLocalFlow_OnRejoinRefused__);
						if (pWVar6 != null) {
							Wardraft_Match_MatchDirector.remove_RejoinRefused(pWVar6,pSVar4);
							goto LAB_027f71cc;
						}
					}
				}
			}
			ThrowNullReferenceException();
		}
		LAB_027f71cc:
		__this_01 = this.hookedCore;
		if (__this_01 != null) {
			pSVar4 = func_0x02600c80(System_Action_TypeInfo);
			System_Action.ctor(pSVar4,this, (longlong)Method_Wardraft_Match_MatchLocalFlow_OnLocalRespawned__);
			Wardraft_Combat_CombatNetwork.remove_LocalRespawned(__this_01,pSVar4);
		}
		pSVar4 = func_0x02600c80(System_Action_TypeInfo);
		System_Action.ctor(pSVar4,this, (longlong)Method_Wardraft_Match_MatchLocalFlow_OnRecentered__);
		Wardraft_Player_XrRecenter.remove_Recentered(pSVar4);
		if ((Wardraft_Match_MatchLocalFlow_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Match_MatchLocalFlow_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		x = Wardraft_Match_MatchLocalFlow._Instance_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar3 = UnityEngine_Object.op_Equality(x,this);
		if (bVar3) {
			if ((Wardraft_Match_MatchLocalFlow_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Match_MatchLocalFlow_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			ppWVar5 = &Wardraft_Match_MatchLocalFlow._Instance_k__BackingField;
			*ppWVar5 = 0x0;
			if (iRam0000000006032b30 != 0) {
				puVar1 = (ulong *)(((ulong)ppWVar5 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
				do {
					cVar2 = '\x01';
					bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
					if (bVar3) {
						*puVar1 = *puVar1 | 1L << ((ulong)ppWVar5 >> 0xc & 0x3f);
						cVar2 = ExclusiveMonitorsStatus();
					}
				} while (cVar2 != '\0');
			}
			return;
		}
		return;
	}

	private void OnRecentered()
	{
		bool bVar1;
		System_Action_o *__this_00;
		System_String_o *pSVar2;
		MethodInfo *extraout_x1;

		if (((this.installed != false) && (this.where == 1)) && (this.spawning == false)) {
			if (this.director == null) {
				ThrowNullReferenceException(0,method);
			}
			bVar1 = Wardraft_Match_MatchDirector.get_Running(this.director);
			if (bVar1) {
				__this_00 = func_0x02600c80(System_Action_TypeInfo);
				System_Action.ctor(__this_00,this, (longlong)Method_Wardraft_Match_MatchLocalFlow_PlaceAtLobby__);
				if ((Wardraft_Match_MatchLocalFlow_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar2 = "recenter: re-place lobby";
				if (__this_00 != null) {
					(*(code *)__this_00.invoke_impl)(__this_00.method_code,__this_00.method);
					pSVar2 = System_String.Concat("[MatchFlow] ",pSVar2," done");
					if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					UnityEngine_Debug.Log(pSVar2);
					return;
				}
				ThrowNullReferenceException();
			}
		}
		return;
	}

	private void Install()
	{
		uint uVar1;
		MethodInfo *pMVar2;
		System_Nullable_Int32Enum__o SVar3;
		System_Nullable_Int32Enum__o SVar4;
		bool bVar5;
		System_Func_bool__o **ppSVar6;
		Wardraft_Combat_LocalPlayerLife_SpawnSpotProvider_o *__this_00;
		Wardraft_Combat_LocalPlayerLife_SpawnSpotProvider_o **ppWVar7;
		System_Action_o *pSVar8;
		System_Action_o **ppSVar9;
		System_Action_T1__T2__o *__this_01;
		System_Action_List_NetworkedGrabbable___Vector3__o **ppSVar10;
		System_Func_float__o **ppSVar11;
		System_Func_int__bool__o *__this_02;
		System_Func_int__bool__o **ppSVar12;
		System_Func_AnimationCurve__o *__this_03;
		System_Func_AnimationCurve__o **ppSVar13;
		UnityEngine_GameObject_o *pUVar14;
		Wardraft_Match_MatchBoard_o *pWVar15;
		Wardraft_Match_MatchHud_o *pWVar16;
		Wardraft_Match_KillFeed_o *pWVar17;
		Wardraft_Match_LaserPointer_o *pWVar18;
		Wardraft_Match_Leaderboard_o *pWVar19;
		System_Collections_Generic_List_ILaserPanel__o *pSVar20;
		Wardraft_Match_DeathmatchSettings_o *pWVar21;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		int value;
		Wardraft_Holster_AmmoPouch_StaticFields *pWVar22;
		Wardraft_Match_ILaserPanel_array *pWVar23;
		System_Func_bool__o *pSVar24;
		System_Func_float__o *__this_04;
		Wardraft_Match_MatchBoard_o **ppWVar25;
		Wardraft_Match_MatchLocalFlow___c_o *pWVar26;
		Wardraft_Match_LaserPointer_o **ppWVar27;
		Wardraft_Match_Leaderboard_o **ppWVar28;
		float fVar29;
		System_Nullable_Int32Enum__o SStack_48;

		if (this.installed == false) {
			this.installed = true;
			if ((Wardraft_Match_MatchLocalFlow_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Match_MatchLocalFlow_<>c_TypeInfo,method);
				method = extraout_x1_00;
			}
			pSVar24 = Wardraft_Match_MatchLocalFlow_<>c.__9__32_0;
			if (pSVar24 == null) {
				if ((Wardraft_Match_MatchLocalFlow_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Match_MatchLocalFlow_<>c_TypeInfo,method);
				}
				pWVar26 = Wardraft_Match_MatchLocalFlow_<>c.__9;
				pSVar24 = func_0x02600c80(System_Func<bool>_TypeInfo);
				System_Func<bool>.ctor(pSVar24,pWVar26, (longlong)Method_Wardraft_Match_MatchLocalFlow_<>c_<Install>b__32_0__, 0x0);
				ppSVar6 = &Wardraft_Match_MatchLocalFlow_<>c.__9__32_0;
				*ppSVar6 = pSVar24;
				func_0x026009b8(ppSVar6,pSVar24);
				method = extraout_x1_01;
			}
			if ((Wardraft_Combat_LocalPlayerLife_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Combat_LocalPlayerLife_TypeInfo,method);
			}
			ppSVar6 = &Wardraft_Combat_LocalPlayerLife.ModeHandlesSessionSpawn;
			*ppSVar6 = pSVar24;
			func_0x026009b8(ppSVar6,pSVar24);
			__this_00 =  func_0x02600c80(Wardraft_Combat_LocalPlayerLife_SpawnSpotProvider_TypeInfo);
			Wardraft_Combat_LocalPlayerLife_SpawnSpotProvider.ctor(__this_00,this, (longlong)Method_Wardraft_Match_MatchLocalFlow_ModeSpawn__);
			ppWVar7 = &Wardraft_Combat_LocalPlayerLife.ModeSpawn;
			*ppWVar7 = __this_00;
			func_0x026009b8(ppWVar7,__this_00);
			pSVar8 = func_0x02600c80(System_Action_TypeInfo);
			System_Action.ctor(pSVar8,0x0,(longlong)Method_Wardraft_Match_DeathmatchItems_Loadout__);
			ppSVar9 = &Wardraft_Combat_LocalPlayerLife.ModeLoadout;
			*ppSVar9 = pSVar8;
			func_0x026009b8(ppSVar9,pSVar8);
			__this_01 =  func_0x02600c80(System_Action<List<NetworkedGrabbable>,_Vector3>_TypeInfo);
			System_Action<object,_Vector3>.ctor(__this_01,0x0, (longlong)Method_Wardraft_Match_DeathmatchItems_DeathDrops__, 0x0);
			ppSVar10 = &Wardraft_Combat_LocalPlayerLife.ModeDeathDrops;
			*ppSVar10 = __this_01;
			func_0x026009b8(ppSVar10,__this_01);
			if ((Wardraft_Match_MatchLocalFlow_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			__this_04 = Wardraft_Match_MatchLocalFlow_<>c.__9__32_1;
			if (__this_04 == null) {
				if ((Wardraft_Match_MatchLocalFlow_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar26 = Wardraft_Match_MatchLocalFlow_<>c.__9;
				__this_04 = func_0x02600c80(System_Func<float>_TypeInfo);
				System_Func<float>.ctor(__this_04,pWVar26, (longlong)Method_Wardraft_Match_MatchLocalFlow_<>c_<Install>b__32_1__, 0x0);
				ppSVar11 = &Wardraft_Match_MatchLocalFlow_<>c.__9__32_1;
				*ppSVar11 = __this_04;
				func_0x026009b8(ppSVar11,__this_04);
			}
			if ((Wardraft_Combat_LocalPlayerLife_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			ppSVar11 = &Wardraft_Combat_LocalPlayerLife.ModeRespawnDelay;
			*ppSVar11 = __this_04;
			func_0x026009b8(ppSVar11,__this_04);
			pSVar8 = func_0x02600c80(System_Action_TypeInfo);
			System_Action.ctor(pSVar8,this, (longlong)Method_Wardraft_Match_MatchLocalFlow_<Install>b__32_2__);
			ppSVar9 = &Wardraft_Combat_LocalPlayerLife.ModeDied;
			*ppSVar9 = pSVar8;
			func_0x026009b8(ppSVar9,pSVar8);
			pSVar24 = func_0x02600c80(System_Func<bool>_TypeInfo);
			System_Func<bool>.ctor(pSVar24,this, (longlong)Method_Wardraft_Match_MatchLocalFlow_<Install>b__32_3__, 0x0);
			ppSVar6 = &Wardraft_Combat_LocalPlayerLife.ModeRespawnReady;
			*ppSVar6 = pSVar24;
			func_0x026009b8(ppSVar6,pSVar24);
			pSVar24 = func_0x02600c80(System_Func<bool>_TypeInfo);
			System_Func<bool>.ctor(pSVar24,this, (longlong)Method_Wardraft_Match_MatchLocalFlow_<Install>b__32_4__, 0x0);
			ppSVar6 = &Wardraft_Combat_LocalPlayerLife.ModeRespawnAllowed;
			*ppSVar6 = pSVar24;
			func_0x026009b8(ppSVar6,pSVar24);
			pSVar24 = func_0x02600c80(System_Func<bool>_TypeInfo);
			System_Func<bool>.ctor(pSVar24,this, (longlong)Method_Wardraft_Match_MatchLocalFlow_<Install>b__32_5__, 0x0);
			if ((Wardraft_Holster_KnifeHolster_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			ppSVar6 = &Wardraft_Holster_KnifeHolster.ModeSuppressed;
			*ppSVar6 = pSVar24;
			func_0x026009b8(ppSVar6,pSVar24);
			if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar5 = Wardraft_Match_MatchDirector.get_IsDeathmatch();
			SStack_48.hasValue = false;
			SStack_48._1_3_ = 0;
			SStack_48.value = 0;
			value = 0;
			if (!bVar5) {
				value = 2;
			}
			System_Nullable<Int32Enum>.ctor(&SStack_48,value,Method_System_Nullable<PouchMode>__ctor__);
			if ((Wardraft_Holster_AmmoPouch_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			SVar3 = SStack_48;
			if ((Wardraft_Holster_AmmoPouch_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			SVar4 = SStack_48;
			pWVar22 = Wardraft_Holster_AmmoPouch_TypeInfo.static_fields;
			SStack_48.hasValue = SVar3.hasValue;
			SStack_48._1_3_ = SVar3._1_3_;
			SStack_48.value = SVar3.value;
			(pWVar22._ModeOverride_k__BackingField).hasValue = SStack_48.hasValue;
			*(undefined3 *)&(pWVar22._ModeOverride_k__BackingField).field_0x1 = SStack_48._1_3_;
			(pWVar22._ModeOverride_k__BackingField).value = SStack_48.value;
			SStack_48 = SVar4;
			pSVar24 = func_0x02600c80(System_Func<bool>_TypeInfo);
			System_Func<bool>.ctor(pSVar24,this, (longlong)Method_Wardraft_Match_MatchLocalFlow_<Install>b__32_6__, 0x0);
			ppSVar6 = &Wardraft_Voice_VoiceSpeakerSetup.GlobalVoice;
			*ppSVar6 = pSVar24;
			func_0x026009b8(ppSVar6,pSVar24);
			__this_02 = func_0x02600c80(System_Func<int,_bool>_TypeInfo);
			System_Func<int,_bool>.ctor(__this_02,this, (longlong)Method_Wardraft_Match_MatchLocalFlow_GlobalVoiceFor__, 0x0);
			ppSVar12 = &Wardraft_Voice_VoiceSpeakerSetup.GlobalVoiceFor;
			*ppSVar12 = __this_02;
			func_0x026009b8(ppSVar12,__this_02);
			__this_03 =  func_0x02600c80(System_Func<AnimationCurve>_TypeInfo);
			System_Func<object>.ctor(__this_03,0x0, (longlong)Method_Wardraft_Match_MatchLocalFlow_MatchVoiceCurve__, 0x0);
			ppSVar13 = &Wardraft_Voice_VoiceSpeakerSetup.ProximityRolloff;
			*ppSVar13 = __this_03;
			func_0x026009b8(ppSVar13,__this_03);
			pSVar24 = func_0x02600c80(System_Func<bool>_TypeInfo);
			System_Func<bool>.ctor(pSVar24,this, (longlong)Method_Wardraft_Match_MatchLocalFlow_<Install>b__32_7__, 0x0);
			Wardraft_Maps_MapBoundsGuard.ModeSuppressed = pSVar24;
			func_0x026009b8(Wardraft_Maps_MapBoundsGuard_TypeInfo.static_fields,pSVar24);
			if (this.componentsAdded == false) {
				this.componentsAdded = true;
				pUVar14 = UnityEngine_Component.get_gameObject(this);
				if (pUVar14 != null) {
					pWVar15 =  UnityEngine_GameObject.AddComponent<object>(pUVar14, Method_UnityEngine_GameObject_AddComponent<MatchBoard>__);
					ppWVar25 = &this.board;
					*ppWVar25 = pWVar15;
					func_0x026009b8(ppWVar25,pWVar15);
					pUVar14 = UnityEngine_Component.get_gameObject(this);
					if (pUVar14 != null) {
						pWVar16 =  UnityEngine_GameObject.AddComponent<object>(pUVar14, Method_UnityEngine_GameObject_AddComponent<MatchHud>__);
						this.hud = pWVar16;
						func_0x026009b8();
						pUVar14 = UnityEngine_Component.get_gameObject(this);
						if (pUVar14 != null) {
							pWVar17 =  UnityEngine_GameObject.AddComponent<object>(pUVar14, Method_UnityEngine_GameObject_AddComponent<KillFeed>__);
							this.feed = pWVar17;
							func_0x026009b8();
							if ((Wardraft_Match_LaserPointer_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pWVar18 = Wardraft_Match_LaserPointer.Ensure();
							ppWVar27 = &this.laser;
							*ppWVar27 = pWVar18;
							func_0x026009b8(ppWVar27,pWVar18);
							pUVar14 = UnityEngine_Component.get_gameObject(this);
							if (pUVar14 != null) {
								pWVar19 =  UnityEngine_GameObject.AddComponent<object>(pUVar14, Method_UnityEngine_GameObject_AddComponent<Leaderboard>__);
								ppWVar28 = &this.leaderboard;
								*ppWVar28 = pWVar19;
								func_0x026009b8(ppWVar28,pWVar19);
								pMVar2 = Method_System_Collections_Generic_List<ILaserPanel>_Add__;
								if ((this.laser != null) && (pSVar20 = this.laser.Panels, pSVar20 != null)) {
									pWVar15 = *ppWVar25;
									pWVar23 = pSVar20._items;
									pSVar20._version = pSVar20._version + 1;
									if (pWVar23 != null) {
										uVar1 = pSVar20._size;
										if (uVar1 < (uint)pWVar23.Length) {
											pSVar20._size = uVar1 + 1;
											pWVar23[(int)uVar1] = pWVar15;
											func_0x026009b8(pWVar23.m_Items + (int)uVar1);
										}
										else {
											System_Collections_Generic_List<object>.AddWithResize(pSVar20, pWVar15, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
										}
										pMVar2 = Method_System_Collections_Generic_List<ILaserPanel>_Add__;
										if ((*ppWVar27 != null) && (pSVar20 = (*ppWVar27).Panels, pSVar20 != null)) {
											pWVar19 = *ppWVar28;
											pWVar23 = pSVar20._items;
											pSVar20._version = pSVar20._version + 1;
											if (pWVar23 != null) {
												uVar1 = pSVar20._size;
												if (uVar1 < (uint)pWVar23.Length) {
													pSVar20._size = uVar1 + 1;
													pWVar23[(int)uVar1] = pWVar19;
													func_0x026009b8(pWVar23.m_Items + (int)uVar1);
												}
												else {
													System_Collections_Generic_List<object>.AddWithResize(pSVar20, pWVar19, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
												}
												pUVar14 = UnityEngine_Component.get_gameObject(this);
												if (pUVar14 != null) {
													UnityEngine_GameObject.AddComponent<object>(pUVar14, Method_UnityEngine_GameObject_AddComponent<ScopeThermal>__);
													if ((Wardraft_Match_MatchLocalFlow_TypeInfo._2).cctor_finished == 0) {
														func_0x02600b6c();
													}
													pWVar21 = Wardraft_Match_DeathmatchSettings.Get();
													if (pWVar21 != null) {
														fVar29 = pWVar21.glassShardsDespawn;
														if ((Wardraft_Maps_MapBreakables_TypeInfo._2).cctor_finished == 0) {
															func_0x02600b6c();
														}
														Wardraft_Maps_MapBreakables.ShardLifetime = fVar29;
														return;
													}
												}
											}
										}
									}
								}
							}
						}
					}
				}
				ThrowNullReferenceException();
			}
		}
		return;
	}

	private bool get_GlobalVoice()
	{
		byte bVar1;
		bool bVar2;

		if (this.director != null) {
			bVar2 = Wardraft_Match_MatchDirector.get_Running(this.director);
			if (bVar2) {
				if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = Wardraft_Match_MatchDirector.get_IsDeathmatch();
				if (this.director == null) goto LAB_027f7764;
				bVar1 = this.director._Phase_k__BackingField;
				if (bVar2) {
					return bVar1 == 4;
				}
				if (bVar1 < 5) {
					return (bool)((byte)(0x13 >> (ulong)(bVar1 & 0x1f)) & 1);
				}
			}
			return false;
		}
		LAB_027f7764:
		ThrowNullReferenceException();
	}

	private bool GlobalVoiceFor(int actor)
	{
		bool bVar1;
		Wardraft_Match_MatchRoster_o *__this_00;
		Wardraft_Match_RosterEntry_o *pWVar2;
		MethodInfo *method_00;

		if (this.director == null) {
		LAB_027f7838:
			ThrowNullReferenceException();
		}
		bVar1 = Wardraft_Match_MatchDirector.get_Running(this.director);
		if (bVar1) {
			bVar1 = Wardraft_Match_MatchLocalFlow.get_GlobalVoice(this,method_00);
			if (!bVar1) {
				if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = Wardraft_Match_MatchDirector.get_IsDeathmatch();
				if (bVar1) goto LAB_027f77e4;
				if (actor < 1) {
					return false;
				}
				if (this.where == 2) {
					return false;
				}
				if ((this.director == null) || (__this_00 = this.director.Roster, __this_00 == null)) goto LAB_027f7838;
				pWVar2 = Wardraft_Match_MatchRoster.ByActor(__this_00,actor,method);
				if (pWVar2 != null) {
					return pWVar2.inMatch == false;
				}
			}
			bVar1 = true;
		}
		else {
		LAB_027f77e4:
			bVar1 = false;
		}
		return bVar1;
	}

	private static AnimationCurve MatchVoiceCurve()
	{
		float time;
		Wardraft_Match_DeathmatchSettings_o *pWVar1;
		UnityEngine_Keyframe_array *keys;
		UnityEngine_AnimationCurve_o **ppUVar2;
		UnityEngine_AnimationCurve_o *pUVar3;
		float time_00;
		float outTangent;
		UnityEngine_Keyframe_o UStack_e0;
		UnityEngine_Keyframe_o UStack_c0;
		UnityEngine_Keyframe_o UStack_a0;
		UnityEngine_Keyframe_o UStack_80;
		UnityEngine_Keyframe_o UStack_60;

		if ((Wardraft_Match_MatchLocalFlow_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Match_MatchLocalFlow_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			pUVar3 = Wardraft_Match_MatchLocalFlow.voiceCurve;
			if ((Wardraft_Match_MatchLocalFlow_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
		}
		else {
			pUVar3 = Wardraft_Match_MatchLocalFlow.voiceCurve;
		}
		if (pUVar3 != null) {
		LAB_027f7bf4:
			return Wardraft_Match_MatchLocalFlow.voiceCurve;
		}
		pWVar1 = Wardraft_Match_DeathmatchSettings.Get();
		if (pWVar1 != null) {
			time_00 = pWVar1.voiceFullDistance;
			pWVar1 = Wardraft_Match_DeathmatchSettings.Get();
			if (pWVar1 != null) {
				if (time_00 <= 0.1) {
					time_00 = 0.1;
				}
				time = time_00 + 0.5;
				if (time_00 + 0.5 <= pWVar1.voiceSilentDistance) {
					time = pWVar1.voiceSilentDistance;
				}
				keys = func_0x02600adc(UnityEngine_Keyframe___TypeInfo,3);
				UStack_60.m_Time = 0.0;
				UStack_60.m_Value = 0.0;
				UStack_60.m_InTangent = 0.0;
				UStack_60.m_OutTangent = 0.0;
				UStack_60.m_OutWeight = 0.0;
				UStack_60.m_WeightedMode = 0;
				UStack_60.m_InWeight = 0.0;
				UnityEngine_Keyframe.ctor(&UStack_60,0.0,1.0,0.0,0.0);
				if (keys != null) {
					UStack_80._20_8_ = CONCAT44(UStack_60.m_OutWeight,UStack_60.m_InWeight);
					UStack_80.m_InTangent = UStack_60.m_InTangent;
					UStack_80.m_Time = UStack_60.m_Time;
					UStack_80.m_Value = UStack_60.m_Value;
					UStack_80.m_OutTangent = UStack_60.m_OutTangent;
					UStack_80.m_WeightedMode = UStack_60.m_WeightedMode;
					if (*(int *)(keys + 0x18) != 0) {
						outTangent = -1.0 / (time - time_00);
						*(undefined8 *)(keys + 0x34) = UStack_80._20_8_;
						*(ulong *)(keys + 0x2c) = CONCAT44(UStack_60.m_WeightedMode,UStack_60.m_OutTangent);
						*(ulong *)(keys + 0x28) = CONCAT44(UStack_60.m_OutTangent,UStack_60.m_InTangent);
						*(undefined8 *)(keys + 0x20) = UStack_60._0_8_;
						UStack_a0.m_Time = 0.0;
						UStack_a0.m_Value = 0.0;
						UStack_a0.m_InTangent = 0.0;
						UStack_a0.m_OutTangent = 0.0;
						UStack_a0.m_OutWeight = 0.0;
						UStack_a0.m_WeightedMode = 0;
						UStack_a0.m_InWeight = 0.0;
						UnityEngine_Keyframe.ctor(&UStack_a0,time_00,1.0,0.0,outTangent);
						UStack_c0._20_8_ = CONCAT44(UStack_a0.m_OutWeight,UStack_a0.m_InWeight);
						UStack_c0.m_WeightedMode = UStack_a0.m_WeightedMode;
						UStack_c0.m_InTangent = UStack_a0.m_InTangent;
						UStack_c0.m_OutTangent = UStack_a0.m_OutTangent;
						UStack_c0.m_Time = UStack_a0.m_Time;
						UStack_c0.m_Value = UStack_a0.m_Value;
						if (1 < *(uint *)(keys + 0x18)) {
							*(undefined8 *)(keys + 0x50) = UStack_c0._20_8_;
							*(ulong *)(keys + 0x48) = CONCAT44(UStack_a0.m_WeightedMode,UStack_a0.m_OutTangent);
							*(ulong *)(keys + 0x44) = CONCAT44(UStack_a0.m_OutTangent,UStack_a0.m_InTangent);
							*(undefined8 *)(keys + 0x3c) = UStack_a0._0_8_;
							UStack_e0.m_Time = 0.0;
							UStack_e0.m_Value = 0.0;
							UStack_e0.m_InTangent = 0.0;
							UStack_e0.m_OutTangent = 0.0;
							UStack_e0.m_OutWeight = 0.0;
							UStack_e0.m_WeightedMode = 0;
							UStack_e0.m_InWeight = 0.0;
							UnityEngine_Keyframe.ctor(&UStack_e0,time,0.0,outTangent,0.0);
							if (2 < *(uint *)(keys + 0x18)) {
								*(ulong *)(keys + 0x6c) = CONCAT44(UStack_e0.m_OutWeight,UStack_e0.m_InWeight);
								*(ulong *)(keys + 100) = CONCAT44(UStack_e0.m_WeightedMode,UStack_e0.m_OutTangent);
								*(ulong *)(keys + 0x60) = CONCAT44(UStack_e0.m_OutTangent,UStack_e0.m_InTangent);
								*(undefined8 *)(keys + 0x58) = UStack_e0._0_8_;
								pUVar3 =  func_0x02600c80(UnityEngine_AnimationCurve_TypeInfo);
								UnityEngine_AnimationCurve.ctor(pUVar3,keys);
								ppUVar2 = &Wardraft_Match_MatchLocalFlow.voiceCurve;
								*ppUVar2 = pUVar3;
								func_0x026009b8(ppUVar2,pUVar3);
								goto LAB_027f7bf4;
							}
						}
					}
					ThrowIndexOutOfRangeException();
				}
			}
		}
		ThrowNullReferenceException();
	}

	public static AnimationCurve VoiceCurve()
	{
		float time;
		Wardraft_Match_DeathmatchSettings_o *pWVar1;
		UnityEngine_Keyframe_array *keys;
		UnityEngine_AnimationCurve_o **ppUVar2;
		UnityEngine_AnimationCurve_o *pUVar3;
		float time_00;
		float outTangent;
		UnityEngine_Keyframe_o UStack_e0;
		UnityEngine_Keyframe_o UStack_c0;
		UnityEngine_Keyframe_o UStack_a0;
		UnityEngine_Keyframe_o UStack_80;
		UnityEngine_Keyframe_o UStack_60;

		if ((Wardraft_Match_MatchLocalFlow_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			pUVar3 = Wardraft_Match_MatchLocalFlow.voiceCurve;
			if ((Wardraft_Match_MatchLocalFlow_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
		}
		else {
			pUVar3 = Wardraft_Match_MatchLocalFlow.voiceCurve;
		}
		if (pUVar3 != null) {
		LAB_027f7bf4:
			return Wardraft_Match_MatchLocalFlow.voiceCurve;
		}
		pWVar1 = Wardraft_Match_DeathmatchSettings.Get();
		if (pWVar1 != null) {
			time_00 = pWVar1.voiceFullDistance;
			pWVar1 = Wardraft_Match_DeathmatchSettings.Get();
			if (pWVar1 != null) {
				if (time_00 <= 0.1) {
					time_00 = 0.1;
				}
				time = time_00 + 0.5;
				if (time_00 + 0.5 <= pWVar1.voiceSilentDistance) {
					time = pWVar1.voiceSilentDistance;
				}
				keys = func_0x02600adc(UnityEngine_Keyframe___TypeInfo,3);
				UStack_60.m_Time = 0.0;
				UStack_60.m_Value = 0.0;
				UStack_60.m_InTangent = 0.0;
				UStack_60.m_OutTangent = 0.0;
				UStack_60.m_OutWeight = 0.0;
				UStack_60.m_WeightedMode = 0;
				UStack_60.m_InWeight = 0.0;
				UnityEngine_Keyframe.ctor(&UStack_60,0.0,1.0,0.0,0.0);
				if (keys != null) {
					UStack_80._20_8_ = CONCAT44(UStack_60.m_OutWeight,UStack_60.m_InWeight);
					UStack_80.m_InTangent = UStack_60.m_InTangent;
					UStack_80.m_Time = UStack_60.m_Time;
					UStack_80.m_Value = UStack_60.m_Value;
					UStack_80.m_OutTangent = UStack_60.m_OutTangent;
					UStack_80.m_WeightedMode = UStack_60.m_WeightedMode;
					if (*(int *)(keys + 0x18) != 0) {
						outTangent = -1.0 / (time - time_00);
						*(undefined8 *)(keys + 0x34) = UStack_80._20_8_;
						*(ulong *)(keys + 0x2c) = CONCAT44(UStack_60.m_WeightedMode,UStack_60.m_OutTangent);
						*(ulong *)(keys + 0x28) = CONCAT44(UStack_60.m_OutTangent,UStack_60.m_InTangent);
						*(undefined8 *)(keys + 0x20) = UStack_60._0_8_;
						UStack_a0.m_Time = 0.0;
						UStack_a0.m_Value = 0.0;
						UStack_a0.m_InTangent = 0.0;
						UStack_a0.m_OutTangent = 0.0;
						UStack_a0.m_OutWeight = 0.0;
						UStack_a0.m_WeightedMode = 0;
						UStack_a0.m_InWeight = 0.0;
						UnityEngine_Keyframe.ctor(&UStack_a0,time_00,1.0,0.0,outTangent);
						UStack_c0._20_8_ = CONCAT44(UStack_a0.m_OutWeight,UStack_a0.m_InWeight);
						UStack_c0.m_WeightedMode = UStack_a0.m_WeightedMode;
						UStack_c0.m_InTangent = UStack_a0.m_InTangent;
						UStack_c0.m_OutTangent = UStack_a0.m_OutTangent;
						UStack_c0.m_Time = UStack_a0.m_Time;
						UStack_c0.m_Value = UStack_a0.m_Value;
						if (1 < *(uint *)(keys + 0x18)) {
							*(undefined8 *)(keys + 0x50) = UStack_c0._20_8_;
							*(ulong *)(keys + 0x48) = CONCAT44(UStack_a0.m_WeightedMode,UStack_a0.m_OutTangent);
							*(ulong *)(keys + 0x44) = CONCAT44(UStack_a0.m_OutTangent,UStack_a0.m_InTangent);
							*(undefined8 *)(keys + 0x3c) = UStack_a0._0_8_;
							UStack_e0.m_Time = 0.0;
							UStack_e0.m_Value = 0.0;
							UStack_e0.m_InTangent = 0.0;
							UStack_e0.m_OutTangent = 0.0;
							UStack_e0.m_OutWeight = 0.0;
							UStack_e0.m_WeightedMode = 0;
							UStack_e0.m_InWeight = 0.0;
							UnityEngine_Keyframe.ctor(&UStack_e0,time,0.0,outTangent,0.0);
							if (2 < *(uint *)(keys + 0x18)) {
								*(ulong *)(keys + 0x6c) = CONCAT44(UStack_e0.m_OutWeight,UStack_e0.m_InWeight);
								*(ulong *)(keys + 100) = CONCAT44(UStack_e0.m_WeightedMode,UStack_e0.m_OutTangent);
								*(ulong *)(keys + 0x60) = CONCAT44(UStack_e0.m_OutTangent,UStack_e0.m_InTangent);
								*(undefined8 *)(keys + 0x58) = UStack_e0._0_8_;
								pUVar3 =  func_0x02600c80(UnityEngine_AnimationCurve_TypeInfo);
								UnityEngine_AnimationCurve.ctor(pUVar3,keys);
								ppUVar2 = &Wardraft_Match_MatchLocalFlow.voiceCurve;
								*ppUVar2 = pUVar3;
								func_0x026009b8(ppUVar2,pUVar3);
								goto LAB_027f7bf4;
							}
						}
					}
					ThrowIndexOutOfRangeException();
				}
			}
		}
		ThrowNullReferenceException();
	}

	public static float VoiceVolumeAt(float meters)
	{
		bool bVar1;
		Wardraft_Match_MatchLocalFlow_c *method_00;
		UnityEngine_AnimationCurve_o *this;
		float fVar2;

		method_00 = Wardraft_Match_MatchLocalFlow_TypeInfo;
		if ((Wardraft_Match_MatchLocalFlow_TypeInfo._2).cctor_finished == 0) {
			method_00 = func_0x02600b6c();
		}
		this = Wardraft_Match_MatchLocalFlow.VoiceCurve(method_00);
		if (this != null) {
			fVar2 = UnityEngine_AnimationCurve.Evaluate(this,meters);
			bVar1 = fVar2 < 0.0;
			if (1.0 < fVar2) {
				fVar2 = 1.0;
			}
			if (bVar1) {
				fVar2 = 0.0;
			}
			return fVar2;
		}
		ThrowNullReferenceException();
	}

	private void LobbyFreezeTick()
	{
		uint uVar1;
		MethodInfo *pMVar2;
		bool bVar3;
		UnityEngine_Camera_o *__this_00;
		Wardraft_Combat_ScreenFx_o *x;
		UnityEngine_Transform_o *pUVar4;
		System_Object_array *pSVar5;
		UnityEngine_LOD_array *pUVar6;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		undefined8 uVar7;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		undefined8 extraout_x1_05;
		undefined8 extraout_x1_06;
		MethodInfo *method_00;
		MethodInfo *method_01;
		int iVar8;
		System_Collections_Generic_List_LODGroup__o *pSVar9;
		ulong uVar10;
		UnityEngine_LODGroup_array *pUVar11;
		int iVar12;
		UnityEngine_LOD_array *pUVar13;
		Wardraft_Maps_MapDefinition_o *x_00;
		UnityEngine_Object_o *x_01;
		ulong uVar14;
		float fVar15;
		float fVar16;
		float fVar17;
		float fVar18;
		float fVar19;
		float fVar20;
		float fVar21;
		UnityEngine_Vector3_o UVar22;
		UnityEngine_Vector3_o UVar23;
		UnityEngine_Object_o *in_stack_ffffffffffffff98;

		if (this.where == 2) {
			if ((Wardraft_Rendering_LobbyViewFreeze_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Rendering_LobbyViewFreeze_TypeInfo,method);
				method = extraout_x1_02;
			}
			if ((Wardraft_Rendering_LobbyViewFreeze_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Rendering_LobbyViewFreeze_TypeInfo,method);
				method = extraout_x1_04;
			}
			if ((Wardraft_Rendering_LobbyViewFreeze._IsFrozen_k__BackingField != false) && (this.spawning == false)) {
				if ((Wardraft_Combat_ScreenFx_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Combat_ScreenFx_TypeInfo,method);
				}
				x = Wardraft_Combat_ScreenFx.Get();
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar3 = UnityEngine_Object.op_Equality(x,null);
				if (!bVar3) {
					if ((x.fade < 0.99) && (fVar15 = UnityEngine_Time.get_unscaledTime(), fVar15 - this.matchEnteredAt <= 2.5)) {
						return;
					}
				}
				if ((Wardraft_Rendering_LobbyViewFreeze_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Rendering_LobbyViewFreeze_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Rendering_LobbyViewFreeze_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if (Wardraft_Rendering_LobbyViewFreeze._IsFrozen_k__BackingField == false) {
					return;
				}
				if ((Wardraft_Rendering_LobbyViewFreeze_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Rendering_LobbyViewFreeze_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar9 = Wardraft_Rendering_LobbyViewFreeze.pinned;
				Wardraft_Rendering_LobbyViewFreeze._IsFrozen_k__BackingField = false;
				if (pSVar9 != null) {
					System_Collections_Generic_List<object>.GetEnumerator(&stack0xffffffffffffff88, pSVar9,  Method_System_Collections_Generic_List<LODGroup>_GetEnumerator__);
					while (bVar3 = System_Collections_Generic_List_Enumerator<object>.MoveNext( &stack0xffffffffffffffa0,  Method_System_Collections_Generic_List_Enumerator<LODGroup>_MoveNext__), bVar3) {
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar3 = UnityEngine_Object.op_Inequality(in_stack_ffffffffffffff98,null);
						if (bVar3) {
							UnityEngine_LODGroup.ForceLOD(in_stack_ffffffffffffff98,-1);
						}
					}
					System_Collections_Generic_List_Enumerator<object>.Dispose(&stack0xffffffffffffffa0,  Method_System_Collections_Generic_List_Enumerator<LODGroup>_Dispose__);
					if ((Wardraft_Rendering_LobbyViewFreeze_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar9 = Wardraft_Rendering_LobbyViewFreeze.pinned;
					if (pSVar9 != null) {
						iVar8 = pSVar9._size;
						pSVar9._size = 0;
						pSVar9._version = pSVar9._version + 1;
						if (0 < iVar8) {
							System_Array.Clear(pSVar9._items,0,iVar8);
						}
						if ((Wardraft_Maps_TreeLodSwitcher_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						Wardraft_Maps_TreeLodSwitcher.set_Frozen(false);
						Wardraft_Rendering_FarDetailCuller.set_Frozen(false,method_01);
						return;
					}
				}
				ThrowNullReferenceException();
			}
		}
		else if (((this.where == 1) && (this.spawning == false)) && (0.0 < this.lobbyPlacedAt)) {
			if ((Wardraft_Rendering_LobbyViewFreeze_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Rendering_LobbyViewFreeze_TypeInfo,method);
				method = extraout_x1_00;
			}
			if ((Wardraft_Rendering_LobbyViewFreeze_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Rendering_LobbyViewFreeze_TypeInfo,method);
			}
			if ((Wardraft_Rendering_LobbyViewFreeze._IsFrozen_k__BackingField == false) && (fVar15 = UnityEngine_Time.get_unscaledTime(), 0.4 < fVar15 - this.lobbyPlacedAt)) {
				__this_00 = UnityEngine_Camera.get_main();
				if ((Wardraft_Rendering_LobbyViewFreeze_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Rendering_LobbyViewFreeze_TypeInfo);
				}
				uVar7 = 0;
				if ((Wardraft_Rendering_LobbyViewFreeze_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					uVar7 = extraout_x1_06;
				}
				if ((Wardraft_Rendering_LobbyViewFreeze_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if (Wardraft_Rendering_LobbyViewFreeze._IsFrozen_k__BackingField == false) {
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar3 = UnityEngine_Object.op_Equality(__this_00,null);
					if (!bVar3) {
						if ((Wardraft_Rendering_LobbyViewFreeze_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						if ((Wardraft_Rendering_LobbyViewFreeze_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						Wardraft_Rendering_LobbyViewFreeze._IsFrozen_k__BackingField = true;
						if ((Wardraft_Maps_TreeLodSwitcher_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						Wardraft_Maps_TreeLodSwitcher.set_Frozen(true);
						Wardraft_Rendering_FarDetailCuller.set_Frozen(true,method_00);
						pSVar9 = Wardraft_Rendering_LobbyViewFreeze.pinned;
						if (pSVar9 != null) {
							iVar8 = pSVar9._size;
							pSVar9._size = 0;
							pSVar9._version = pSVar9._version + 1;
							if (0 < iVar8) {
								System_Array.Clear(pSVar9._items,0,iVar8);
							}
							x_00 = Wardraft_Maps_MapState._Current_k__BackingField;
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar3 = UnityEngine_Object.op_Equality(x_00,null);
							if (bVar3) {
								return;
							}
							if ((__this_00 != null) && (pUVar4 = UnityEngine_Component.get_transform(__this_00), pUVar4 != null)) {
								UVar22 = UnityEngine_Transform.get_position(pUVar4);
								fVar15 = UnityEngine_Camera.get_fieldOfView(__this_00);
								fVar15 = (float)func_0x05699b60(fVar15 * 0.5 * 0.017453292);
								fVar16 = UnityEngine_QualitySettings.get_lodBias();
								if ((x_00 != null) && (pSVar5 = UnityEngine_Component.GetComponentsInChildren<object>(x_00,  Method_UnityEngine_Component_GetComponentsInChildren<LODGroup>__), pSVar5 != null)) {
									if ((int)pSVar5.Length < 1) {
										return;
									}
									uVar14 = 0;
									uVar10 = pSVar5.Length & 0xffffffff;
									do {
										x_01 = pSVar5[uVar14];
										if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										bVar3 = UnityEngine_Object.op_Equality(x_01,null);
										if (!bVar3) {
											if (x_01 == null) break;
											bVar3 = UnityEngine_LODGroup.get_enabled(x_01);
											if (bVar3) {
												pUVar6 = UnityEngine_LODGroup.GetLODs(x_01);
												if (pUVar6 == null) break;
												if (*(long *)(pUVar6 + 0x18) != 0) {
													pUVar4 = UnityEngine_Component.get_transform(x_01);
													if (pUVar4 == null) break;
													UVar23 = UnityEngine_Transform.get_lossyScale(pUVar4);
													fVar17 = UnityEngine_LODGroup.get_size(x_01);
													fVar18 = ABS(UVar23.y);
													if (ABS(UVar23.y) <= ABS(UVar23.z)) {
														fVar18 = ABS(UVar23.z);
													}
													fVar21 = ABS(UVar23.x);
													if (ABS(UVar23.x) <= fVar18) {
														fVar21 = fVar18;
													}
													pUVar4 = UnityEngine_Component.get_transform(x_01);
													UVar23 = UnityEngine_LODGroup.get_localReferencePoint(x_01);
													if (pUVar4 == null) break;
													UVar23 = UnityEngine_Transform.TransformPoint(pUVar4,UVar23.x,UVar23.y,UVar23.z);
													if ((System_Math_TypeInfo._2).cctor_finished == 0) {
														func_0x02600b6c();
													}
													iVar12 = (int)*(ulong *)(pUVar6 + 0x18);
													iVar8 = iVar12 + -1;
													if (0 < iVar12) {
														fVar20 = UVar22.z - UVar23.z;
														fVar18 = UVar22.x - UVar23.x;
														fVar19 = UVar22.y - UVar23.y;
														fVar18 = SQRT(fVar20 * fVar20 + fVar18 * fVar18 + fVar19 * fVar19);
														if (fVar18 <= 0.01) {
															fVar18 = 0.01;
														}
														uVar10 = 0;
														pUVar13 = pUVar6 + 0x20;
														do {
															if (*(float *)pUVar13 <= fVar16 * (1.0 / (fVar15 + fVar15)) * ((fVar17 * fVar21) / fVar18)) {
																iVar8 = (int)uVar10;
																break;
															}
															uVar10 = uVar10 + 1;
															pUVar13 = pUVar13 + 0x10;
														} while ((*(ulong *)(pUVar6 + 0x18) & 0xffffffff) != uVar10);
													}
													UnityEngine_LODGroup.ForceLOD(x_01,iVar8);
													if ((Wardraft_Rendering_LobbyViewFreeze_TypeInfo._2).cctor_finished == 0) {
														func_0x02600b6c();
													}
													pMVar2 = Method_System_Collections_Generic_List<LODGroup>_Add__;
													pSVar9 = Wardraft_Rendering_LobbyViewFreeze.pinned;
													if (pSVar9 == null) break;
													pUVar11 = pSVar9._items;
													pSVar9._version = pSVar9._version + 1;
													if (pUVar11 == null) break;
													uVar1 = pSVar9._size;
													if (uVar1 < (uint)pUVar11.Length) {
														pSVar9._size = uVar1 + 1;
														pUVar11[(int)uVar1] = x_01;
														func_0x026009b8(pUVar11.m_Items + (int)uVar1,x_01);
													}
													else {
														System_Collections_Generic_List<object>.AddWithResize(pSVar9, x_01, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
													}
												}
											}
										}
										uVar1 = (uint)pSVar5.Length;
										uVar10 = (ulong)uVar1;
										uVar14 = uVar14 + 1;
										if ((long)(int)uVar1 <= (long)uVar14) {
											return;
										}
									} while( true );
								}
							}
						}
						ThrowNullReferenceException();
					}
				}
				return;
			}
		}
		return;
	}

	private bool ModeSpawn(out Vector3 feet, out float yaw)
	{
		ushort uVar1;
		bool bVar2;
		int except;
		Wardraft_Match_MatchDirector_c *method_00;
		Wardraft_Match_MatchDirector_o *__this_00;
		Wardraft_Match_SpawnSelector_PickResult_o *__this_01;
		System_Collections_IEnumerator_o *pSVar3;
		VirtualInvokeData *pVVar4;
		MethodInfo *in_x4;
		MethodInfo *method_01;
		System_Collections_IEnumerator_c *pSVar5;
		ulong uVar6;
		int *piVar7;
		System_Collections_Generic_List_Vector3__o *forwards;
		System_Collections_Generic_List_Vector3__o *living;
		Wardraft_Match_SpawnSelector_o *__this_02;
		float fVar8;
		float fVar9;

		if ((Wardraft_Rendering_LobbyViewFreeze_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Rendering_LobbyViewFreeze.Unfreeze();
		feet.z = 0.0;
		feet.x = 0.0;
		feet.y = 0.0;
		*yaw = 0.0;
		if (this.director != null) {
			bVar2 = Wardraft_Match_MatchDirector.get_Running(this.director);
			if (!bVar2) {
				return false;
			}
			__this_00 = this.director;
			if (__this_00 != null) {
				if (__this_00._HasGrant_k__BackingField == false) {
					feet.z = 0.0;
					feet.x = 0.0;
					feet.y = 0.0;
					*yaw = 0.0;
					if (__this_00.spawns == null) {
						return false;
					}
					except = Wardraft_Match_MatchNet.get_LocalActor();
					Wardraft_Match_MatchDirector.CollectThreats(__this_00,except,__this_00.headScratch,__this_00.forwardScratch,in_x4);
					__this_02 = __this_00.spawns;
					living = __this_00.headScratch;
					forwards = __this_00.forwardScratch;
					method_00 = Wardraft_Match_MatchDirector_TypeInfo;
					if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
						method_00 = func_0x02600b6c();
					}
					fVar8 = Wardraft_Match_MatchDirector.get_Clock(method_00);
					method_01 = 0x0;
					__this_01 =  func_0x02600c80(Wardraft_Match_SpawnSelector_PickResult_TypeInfo);
					Wardraft_Match_SpawnSelector_PickResult.ctor(__this_01);
					pSVar3 = Wardraft_Match_SpawnSelector.PickSteps(__this_02,living, forwards,fVar8, 0x0,__this_01,method_01);
					if (pSVar3 != null) {
						do {
							pSVar5 = pSVar3.klass;
							uVar1._0_1_ = (pSVar5._2).rank;
							uVar1._1_1_ = (pSVar5._2).minimumAlignment;
							uVar6 = (ulong)uVar1;
							if (uVar6 != 0) {
								piVar7 = &((pSVar5._1).interfaceOffsets).offset;
								do {
									if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar7 + -2)).interfaceType == System_Collections_IEnumerator_TypeInfo) {
										pVVar4 = pSVar5.vtable + *piVar7;
										goto LAB_02809c14;
									}
									uVar6 = uVar6 - 1;
									piVar7 = piVar7 + 4;
								} while (uVar6 != 0);
							}
							pVVar4 = (VirtualInvokeData *) func_0x025e35b8(pSVar3,System_Collections_IEnumerator_TypeInfo,0);
		LAB_02809c14:
							uVar6 = (*pVVar4.methodPtr)(pSVar3,pVVar4.method);
						} while ((uVar6 & 1) != 0);
						if (__this_01 != null) {
							fVar8 = (__this_01.spawn).x;
							fVar9 = (__this_01.spawn).y;
							feet.z = (__this_01.spawn).z;
							feet.x = fVar8;
							feet.y = fVar9;
							*yaw = __this_01.yaw;
							return __this_01.ok;
						}
					}
					ThrowNullReferenceException();
				}
				fVar8 = (__this_00._GrantPosition_k__BackingField).y;
				fVar9 = (__this_00._GrantPosition_k__BackingField).z;
				feet.x = (__this_00._GrantPosition_k__BackingField).x;
				feet.y = fVar8;
				feet.z = fVar9;
				if (this.director != null) {
					*yaw = this.director._GrantYaw_k__BackingField;
					return true;
				}
			}
		}
		ThrowNullReferenceException();
	}

	private void HookCore()
	{
		bool bVar1;
		System_Action_o *pSVar2;
		System_Delegate_o *pSVar3;
		System_Action_o *pSVar4;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		Wardraft_Combat_CombatNetwork_o **ppWVar5;
		System_Action_o **ppSVar6;
		Wardraft_Combat_CombatNetwork_o *pWVar7;
		System_Action_o *a;
		Wardraft_Combat_CombatNetwork_o *__this_00;

		if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_CombatNetwork_TypeInfo,method);
			method = extraout_x1_00;
		}
		if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_CombatNetwork_TypeInfo,method);
		}
		pWVar7 = Wardraft_Combat_CombatNetwork._Main_k__BackingField;
		ppWVar5 = &this.hookedCore;
		__this_00 = *ppWVar5;
		if (pWVar7 != __this_00) {
			if (__this_00 != null) {
				pSVar2 = func_0x02600c80(System_Action_TypeInfo);
				System_Action.ctor(pSVar2,this, (longlong)Method_Wardraft_Match_MatchLocalFlow_OnLocalRespawned__);
				Wardraft_Combat_CombatNetwork.remove_LocalRespawned(__this_00,pSVar2);
			}
			*ppWVar5 = pWVar7;
			func_0x026009b8(ppWVar5,pWVar7);
			pWVar7 = *ppWVar5;
			if (pWVar7 != null) {
				pSVar2 = func_0x02600c80(System_Action_TypeInfo);
				System_Action.ctor(pSVar2,this, (longlong)Method_Wardraft_Match_MatchLocalFlow_OnLocalRespawned__);
				ppSVar6 = &pWVar7.LocalRespawned;
				a = *ppSVar6;
				while ((pSVar3 = System_Delegate.Combine(a,pSVar2), pSVar3 == 0x0 || (pSVar3.klass == System_Action_TypeInfo))) {
					pSVar4 = func_0x025c3720(ppSVar6,pSVar3,a);
					bVar1 = a == pSVar4;
					a = pSVar4;
					if (bVar1) {
						return;
					}
				}
				ThrowInvalidCastException(pSVar3);
			}
		}
		return;
	}

	private void OnLocalRespawned()
	{
		int hp;
		bool bVar1;
		Wardraft_Combat_CombatNetwork_o *__this_00;
		Il2CppObject *arg0;
		System_String_o *message;
		MethodInfo *extraout_x1;
		Wardraft_Match_MatchDirector_o *pWVar2;
		int iStack_24;

		pWVar2 = this.director;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Equality(pWVar2,null);
		if (!bVar1) {
			pWVar2 = this.director;
			if (pWVar2 == null) {
		LAB_027f82c8:
				ThrowNullReferenceException();
			}
			if ((0 < pWVar2._PendingRejoinHp_k__BackingField) && (bVar1 = Wardraft_Match_MatchDirector.get_Running(pWVar2), bVar1)) {
				pWVar2 = this.director;
				if (pWVar2 == null) goto LAB_027f82c8;
				if (pWVar2._Phase_k__BackingField == 2) {
					bVar1 = Wardraft_Match_MatchDirector.get_LocalInMatch(pWVar2);
					if (bVar1) {
						pWVar2 = this.director;
						if (pWVar2 == null) goto LAB_027f82c8;
						hp = pWVar2._PendingRejoinHp_k__BackingField;
						pWVar2._PendingRejoinHp_k__BackingField = 0;
						if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						__this_00 = Wardraft_Combat_CombatNetwork._Main_k__BackingField;
						if (__this_00 != null) {
							Wardraft_Combat_CombatNetwork.RestoreLocalHealth(__this_00,hp);
						}
						iStack_24 = hp;
						arg0 = func_0x02600b74(int_TypeInfo,&iStack_24);
						message = System_String.Format("[MatchFlow] Rejoined the DRAFT ZONE round alive with {0} HP.",arg0);
						if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Debug_TypeInfo);
						}
						UnityEngine_Debug.Log(message);
					}
				}
			}
		}
		return;
	}

	private void OnRejoinRefused()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		int iVar4;
		int dest;
		System_Collections_IEnumerator_o *pSVar5;
		UnityEngine_Coroutine_o *pUVar6;
		Wardraft_CargoPlane_Destinations_c *pWVar7;
		ulong uVar8;
		undefined8 uVar9;
		undefined8 uVar10;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *in_x3;
		UnityEngine_Coroutine_o **ppUVar11;
		Wardraft_CargoPlane_PlaneFlow_o *__this_00;
		Wardraft_Maps_MapDefinition_o *pWVar12;

		if ((Wardraft_Loading_NetNotice_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Loading_NetNotice_TypeInfo,method);
		}
		Wardraft_Loading_NetNotice.Show("THIS ROUND IS CLOSED - FIND A NEW GAME",8.0);
		if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = Wardraft_CargoPlane_PlaneFlow.get_Busy();
		if (bVar3) {
			ppUVar11 = &this.refusedBack;
			if (*ppUVar11 != null) {
				return;
			}
			pSVar5 = Wardraft_Match_MatchLocalFlow.BackWhenTripEnds(this,method_00);
			pUVar6 = UnityEngine_MonoBehaviour.StartCoroutine(this,pSVar5);
			this.refusedBack = pUVar6;
			if (iRam0000000006032b30 != 0) {
				puVar1 = (ulong *)(((ulong)ppUVar11 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
				do {
					cVar2 = '\x01';
					bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
					if (bVar3) {
						*puVar1 = *puVar1 | 1L << ((ulong)ppUVar11 >> 0xc & 0x3f);
						cVar2 = ExclusiveMonitorsStatus();
					}
				} while (cVar2 != '\0');
			}
			return;
		}
		if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar7 = Wardraft_CargoPlane_Destinations_TypeInfo;
		if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
			pWVar7 = func_0x02600b6c();
		}
		dest = Wardraft_CargoPlane_Destinations.ReturnDestination(pWVar7);
		if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_PlaneFlow_TypeInfo);
		}
		if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		__this_00 = Wardraft_CargoPlane_PlaneFlow._Instance_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		method_01 = 0x0;
		bVar3 = UnityEngine_Object.op_Equality(__this_00,null);
		if (bVar3) {
			return;
		}
		if (__this_00 == null) {
		LAB_02cc02d4:
			ThrowNullReferenceException();
		}
		if (__this_00.travelling != false) {
			return;
		}
		if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if (Wardraft_CargoPlane_Destinations.Switcher != null) {
			pWVar7 = Wardraft_CargoPlane_Destinations_TypeInfo;
			if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
				pWVar7 = func_0x02600b6c();
			}
			iVar4 = Wardraft_CargoPlane_Destinations.get_Current(pWVar7);
			if ((dest != 3) && (iVar4 == dest)) {
				return;
			}
		}
		if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if (Wardraft_CargoPlane_Destinations.Switcher != null) {
			pWVar7 = Wardraft_CargoPlane_Destinations_TypeInfo;
			if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
				pWVar7 = func_0x02600b6c();
			}
			bVar3 = Wardraft_CargoPlane_Destinations.get_InPlane(pWVar7);
			if (bVar3) {
				if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((dest != 2) && (dest != 4)) {
					pWVar12 = Wardraft_Maps_MapState._Current_k__BackingField;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					method_01 = 0x0;
					bVar3 = UnityEngine_Object.op_Inequality(pWVar12,null);
					if (bVar3) {
						pWVar12 = Wardraft_Maps_MapState._Current_k__BackingField;
						if (pWVar12 == null) goto LAB_02cc02d4;
						if ((pWVar12.noDamage != false) && (__this_00.waitingForPlace == false)) {
							pSVar5 = Wardraft_CargoPlane_PlaneFlow.SeamlessRoutine(__this_00,dest,false,in_x3);
							goto LAB_02cc02a4;
						}
					}
				}
			}
		}
		pSVar5 = Wardraft_CargoPlane_PlaneFlow.TravelRoutine(__this_00,dest,method_01);
		LAB_02cc02a4:
		if (pSVar5 == null) {
			func_0x02600a20(&System_NullReferenceException_TypeInfo,0,0);
			uVar9 = func_0x02600c80();
			uVar10 = func_0x02600a20(&"routine is null");
			FUN_04b526d4(uVar9,uVar10,0);
		}
		else {
			if (pcRam0000000005e1aed0 == (code *)0x0) {
				pcRam0000000005e1aed0 = (code *)func_0x026009d0(&UNK_0116cc75 /* constant table: int[] {1953066581, 1735279993, 778399337, 1869508429} */);
			}
			uVar8 = (*pcRam0000000005e1aed0)(__this_00);
			if ((uVar8 & 1) != 0) {
				if (pcRam0000000005e1aee0 == (code *)0x0) {
					pcRam0000000005e1aee0 = (code *)func_0x026009d0(&UNK_01178275 /* constant table: int[] {1953066581, 1735279993, 778399337, 1869508429} */);
				}
				(*pcRam0000000005e1aee0)(__this_00,pSVar5);
				return;
			}
			func_0x02600a20(&System_ArgumentException_TypeInfo);
			uVar9 = func_0x02600c80();
			uVar10 = func_0x02600a20(&"Coroutines can only be stopped on a MonoBehaviour");
			FUN_04aa56bc(uVar9,uVar10,0);
		}
		uVar10 = func_0x02600a20(&Method_UnityEngine_MonoBehaviour_StartCoroutine__);
		FUN_02600b5c(uVar9,uVar10);
	}

	[IteratorStateMachine(typeof(MatchLocalFlow.<BackWhenTripEnds>d__50))]
	private IEnumerator BackWhenTripEnds()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Match_MatchLocalFlow_<BackWhenTripEnds>d__50_TypeInfo,method);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		return __this_00;
	}

	private void Update()
	{
		byte phase;
		bool bVar1;
		bool bVar2;
		bool bVar3;
		Wardraft_Match_MatchDirector_o *pWVar4;
		Il2CppObject *pIVar5;
		System_String_o *pSVar6;
		System_Collections_IEnumerator_o *routine;
		Il2CppObject *pIVar7;
		Il2CppObject *arg2;
		System_Action_o *__this_00;
		Wardraft_Match_MatchLocalFlow_c *__this_01;
		Wardraft_Combat_CombatNetwork_o *__this_02;
		System_Collections_Generic_Dictionary_ValueCollection_TKey__TValue__o *__this_03;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *method_03;
		MethodInfo *extraout_x1_05;
		MethodInfo *extraout_x1_06;
		MethodInfo *extraout_x1_07;
		MethodInfo *extraout_x1_08;
		MethodInfo *extraout_x1_09;
		MethodInfo *extraout_x1_10;
		MethodInfo *extraout_x1_11;
		MethodInfo *extraout_x1_12;
		MethodInfo *extraout_x1_13;
		MethodInfo *extraout_x1_14;
		MethodInfo *extraout_x1_15;
		MethodInfo *method_04;
		Il2CppObject *in_x2;
		MethodInfo *pMVar8;
		int iVar9;
		int iVar10;
		Wardraft_Network_Items_ItemNetwork_o *pWVar11;
		System_Func_NetworkedGrabbable__int__float__o **ppSVar12;
		System_Func_NetworkedGrabbable__int__float__o *d1;
		float fVar13;
		Wardraft_Combat_PlayerCombatState_o *unaff_d8;
		float fVar14;
		int iStack_6c;
		int iStack_68;
		int iStack_64;

		Wardraft_Match_MatchLocalFlow.HookCore(this,method);
		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = Wardraft_Match_MatchDirector.get_ModeActive();
		if (!bVar1) {
			if (this.installed != false) {
				Wardraft_Match_MatchLocalFlow.Exit(this,method_00);
			}
			pWVar4 = this.director;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(pWVar4,null);
			if (!bVar1) {
				return;
			}
			if (this.director != null) {
				this.director._PendingRejoinHp_k__BackingField = 0;
				return;
			}
			goto LAB_027f8d54;
		}
		if (this.installed == false) {
			Wardraft_Match_MatchLocalFlow.Enter(this,method_00);
		}
		if (this.director == null) goto LAB_027f8d54;
		bVar1 = Wardraft_Match_MatchDirector.get_Running(this.director);
		pMVar8 = extraout_x1_00;
		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Match_MatchDirector_TypeInfo);
			pMVar8 = extraout_x1_01;
		}
		if (Wardraft_Match_MatchDirector.SessionSwitching != false) {
			this.restAfterSwitch = true;
		}
		if (bVar1) {
			if (((this.directorWasRunning == false) && (this.restAfterSwitch != false)) && (this.where != 0)) {
				Wardraft_Match_MatchLocalFlow.ReArrive(this,pMVar8);
				pMVar8 = extraout_x1_05;
			}
			this.restAfterSwitch = false;
		}
		this.directorWasRunning = bVar1;
		pWVar11 = Wardraft_Network_Items_ItemNetwork._Main_k__BackingField;
		if (pWVar11 != null) {
			ppSVar12 = &pWVar11._LooseLifetimeFor_k__BackingField;
			d1 = *ppSVar12;
			if ((Wardraft_Match_MatchLocalFlow_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			in_x2 = 0x0;
			bVar1 = System_Delegate.op_Inequality(d1,  Wardraft_Match_MatchLocalFlow.LooseLifetimeFn);
			pMVar8 = extraout_x1_03;
			if (bVar1) {
				if ((Wardraft_Match_MatchLocalFlow_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				*ppSVar12 = Wardraft_Match_MatchLocalFlow.LooseLifetimeFn;
				func_0x026009b8(ppSVar12);
				pMVar8 = extraout_x1_04;
			}
		}
		Wardraft_Match_MatchLocalFlow.DisableLoot(this,pMVar8);
		Wardraft_Match_MatchLocalFlow.Failsafe(this,method_01);
		if (this.director == null) goto LAB_027f8d54;
		bVar1 = Wardraft_Match_MatchDirector.get_Running(this.director);
		if (bVar1) {
		LAB_027f8614:
			pWVar4 = this.director;
			if (pWVar4 == null) goto LAB_027f8d54;
			if (pWVar4._MatchStartMs_k__BackingField == 0) {
				this.enteredRoundStart = 0;
				this.lastResultsRoundStart = 0;
			}
		}
		else {
			if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = Wardraft_Match_MatchDirector.get_Rejoining();
			if (bVar1) goto LAB_027f8614;
			pWVar4 = this.director;
			this.enteredRoundStart = 0;
			this.lastResultsRoundStart = 0;
			if (pWVar4 == null) goto LAB_027f8d54;
		}
		bVar1 = Wardraft_Match_MatchDirector.get_Running(pWVar4);
		if (!bVar1) {
			if (this.notRunningSince < 0.0) {
				fVar13 = UnityEngine_Time.get_unscaledTime();
				this.notRunningSince = fVar13;
				return;
			}
			if (this.spectatorsCleared != false) {
				return;
			}
			fVar13 = UnityEngine_Time.get_unscaledTime();
			if (fVar13 - this.notRunningSince <= 4.0) {
				return;
			}
			this.spectatorsCleared = true;
			if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			__this_02 = Wardraft_Combat_CombatNetwork._Main_k__BackingField;
			if (__this_02 != null) {
				__this_03 =  Wardraft_Combat_CombatNetwork.get_Players(__this_02);
				if (__this_03 == null)
				{
					ThrowNullReferenceException();
				}
				System_Collections_Generic_Dictionary_ValueCollection<int,_object>.GetEnumerator(&iStack_68,__this_03,  Method_System_Collections_Generic_Dictionary_ValueCollection<int,_PlayerCombatState>_GetEnumerator__);
				iVar10 = 0;
				while (bVar1 = System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_object>.MoveNext(&stack0xffffffffffffffb0,  Method_System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_PlayerCombatState>_MoveNext__), bVar1) {
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar1 = UnityEngine_Object.op_Inequality(unaff_d8,null);
					if (bVar1) {
						if ((unaff_d8._IsLocal_k__BackingField == false) && (unaff_d8._Spectator_k__BackingField != false)) {
							Wardraft_Combat_PlayerCombatState.SetSpectator(unaff_d8,false);
							iVar10 = iVar10 + 1;
						}
					}
				}
				System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_object>.Dispose(&stack0xffffffffffffffb0,  Method_System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_PlayerCombatState>_Dispose__);
				if (0 < iVar10) {
					if ((Wardraft_Match_MatchLocalFlow_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_Match_MatchLocalFlow.StaleSpectatorClears = Wardraft_Match_MatchLocalFlow.StaleSpectatorClears + iVar10;
					iStack_68 = iVar10;
					pIVar5 = func_0x02600b74(int_TypeInfo,&iStack_68);
					pSVar6 = System_String.Format("[VisCheck] {0} remote player(s) still marked match spectator with no match running: shown.",pIVar5);
					if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Debug_TypeInfo);
					}
					UnityEngine_Debug.LogWarning(pSVar6);
				}
			}
			return;
		}
		this.notRunningSince = -1.0;
		this.spectatorsCleared = false;
		Wardraft_Match_MatchLocalFlow.UpdateSpectators(this,method_02);
		if (this.director == null) goto LAB_027f8d54;
		Wardraft_Match_MatchDirector.RetrySpawnIfStale(this.director);
		Wardraft_Match_MatchLocalFlow.RefreshSpawnBeforeRespawn(this,method_03);
		pWVar4 = this.director;
		if (pWVar4 == null) goto LAB_027f8d54;
		phase = pWVar4._Phase_k__BackingField;
		bVar1 = Wardraft_Match_MatchDirector.get_LocalInMatch(pWVar4);
		if (bVar1) {
		LAB_027f86f0:
			if (phase == 2) {
				bVar1 = true;
			}
			else {
				bVar1 = phase == 3;
			}
		}
		else {
			if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = Wardraft_Match_MatchDirector.get_IsDeathmatch();
			if (bVar1) goto LAB_027f86f0;
			bVar1 = false;
		}
		iVar10 = 1;
		if (bVar1) {
			iVar10 = 2;
		}
		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = Wardraft_Match_MatchDirector.get_IsDeathmatch();
		pMVar8 = extraout_x1_06;
		if ((Wardraft_Match_MatchLocalFlow_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			pMVar8 = extraout_x1_07;
		}
		__this_01 = Wardraft_Match_MatchLocalFlow_TypeInfo;
		if (Wardraft_Match_MatchLocalFlow.ResultsHold == false) {
		LAB_027f882c:
			this.resultsSeenAt = -1.0;
		}
		else {
			if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = Wardraft_Match_MatchDirector.get_IsDeathmatch();
			__this_01 = (ulong)bVar3;
			pMVar8 = extraout_x1_08;
			if (((!bVar3) || (phase != 4)) || ((bVar1 || ((this.where != 2 || (this.spawning != false)))))) goto LAB_027f882c;
			if (this.enteredRoundStart == 0) {
		LAB_027f8b30:
				if (this.resultsSeenAt < 0.0) {
					fVar13 = UnityEngine_Time.get_unscaledTime();
					this.resultsSeenAt = fVar13;
				}
				fVar13 = UnityEngine_Time.get_unscaledTime();
				fVar14 = this.resultsSeenAt;
				pMVar8 = extraout_x1_12;
				if ((Wardraft_Match_MatchLocalFlow_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar8 = extraout_x1_13;
				}
				__this_01 = Wardraft_Match_MatchLocalFlow_TypeInfo;
				if (fVar13 - fVar14 < Wardraft_Match_MatchLocalFlow.ResultsHoldSeconds) goto LAB_027f8b80;
			}
			else {
				if (this.director == null) goto LAB_027f8d54;
				iVar9 = this.director._MatchStartMs_k__BackingField;
				if ((iVar9 == 0) || (-0xfb < iVar9 - this.enteredRoundStart)) goto LAB_027f8b30;
				this.resultsSeenAt = -1.0;
		LAB_027f8b80:
				iVar10 = 2;
			}
		}
		iVar9 = this.where;
		if ((iVar10 == 2) && (iVar9 == 2)) {
			if ((phase != 2) || (this.spawning != false)) {
		LAB_027f888c:
				iVar9 = this.where;
				goto LAB_027f8890;
			}
			if (this.director == null) goto LAB_027f8d54;
			bVar3 = Wardraft_Match_MatchDirector.get_PhaseKnown(this.director);
			__this_01 = (ulong)bVar3;
			pMVar8 = extraout_x1_09;
			if ((!bVar3) || (this.enteredRoundStart == 0)) goto LAB_027f888c;
			pWVar4 = this.director;
			if (pWVar4 == null) goto LAB_027f8d54;
			if (pWVar4._MatchStartMs_k__BackingField - this.enteredRoundStart < 0xfb) goto LAB_027f888c;
			if ((Wardraft_Match_MatchLocalFlow_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar4 = this.director;
			}
			Wardraft_Match_MatchLocalFlow.RoundReentries = Wardraft_Match_MatchLocalFlow.RoundReentries + 1;
			if (pWVar4 == null) goto LAB_027f8d54;
			iStack_64 = pWVar4._MatchId_k__BackingField;
			pIVar5 = func_0x02600b74(int_TypeInfo,&iStack_64);
			if (this.director == null) goto LAB_027f8d54;
			iStack_68 = this.director._MatchStartMs_k__BackingField;
			pIVar7 = func_0x02600b74(int_TypeInfo,&iStack_68);
			iStack_6c = this.enteredRoundStart;
			arg2 = func_0x02600b74(int_TypeInfo,&iStack_6c);
			pSVar6 = System_String.Format("[MatchFlow] newer round {0} (start {1}, ours {2}): entering it (spawn + loadout).",pIVar5,pIVar7,arg2);
			if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Debug_TypeInfo);
			}
			UnityEngine_Debug.Log(pSVar6);
			__this_00 = func_0x02600c80(System_Action_TypeInfo);
			pMVar8 = Method_Wardraft_Match_DeathmatchItems_StripLocal__;
			System_Action.ctor(__this_00,0x0, (longlong)Method_Wardraft_Match_DeathmatchItems_StripLocal__);
			Wardraft_Match_MatchLocalFlow.Step("newer round: strip",__this_00,pMVar8);
			pMVar8 = extraout_x1_14;
		LAB_027f8c98:
			routine = Wardraft_Match_MatchLocalFlow.GoToMatch(this,pMVar8);
		LAB_027f8ca0:
			__this_01 =  UnityEngine_MonoBehaviour.StartCoroutine(this,routine);
			pMVar8 = extraout_x1_15;
		}
		else {
		LAB_027f8890:
			if ((iVar10 != iVar9) && ((phase == 4 || (bVar1 || !bVar2)) && this.spawning == false)) {
				if (iVar10 != 1) {
					if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar1 = Wardraft_Match_MatchDirector.get_IsDeathmatch();
					pMVar8 = extraout_x1_10;
					if ((bVar1) && (this.enteredRoundStart != 0)) {
						pWVar4 = this.director;
						if (pWVar4 == null) goto LAB_027f8d54;
						if (((pWVar4._MatchStartMs_k__BackingField == this.enteredRoundStart) && (phase == 2)) && (this.where == 1)) {
							if ((Wardraft_Match_MatchLocalFlow_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
								pWVar4 = this.director;
							}
							Wardraft_Match_MatchLocalFlow.RoundFlips = Wardraft_Match_MatchLocalFlow.RoundFlips + 1;
							if (pWVar4 == null) goto LAB_027f8d54;
							iStack_64 = pWVar4._MatchStartMs_k__BackingField;
							pIVar5 = func_0x02600b74(int_TypeInfo,&iStack_64);
							if (this.director == null) goto LAB_027f8d54;
							iStack_68 = this.director._MatchId_k__BackingField;
							pIVar7 = func_0x02600b74(int_TypeInfo,&iStack_68);
							pSVar6 = System_String.Format("[MatchFlow] B1 FLIP: back into round start {0} after its results (match {1}).",pIVar5,pIVar7);
							if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(UnityEngine_Debug_TypeInfo);
							}
							UnityEngine_Debug.LogWarning(pSVar6);
							pMVar8 = extraout_x1_11;
						}
					}
					goto LAB_027f8c98;
				}
				if (iVar9 == 2) {
					if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar1 = Wardraft_Match_MatchDirector.get_IsDeathmatch();
					if (bVar1) {
						if (this.lastResultsRoundStart != 0) {
							pWVar4 = this.director;
							if (pWVar4 == null) goto LAB_027f8d54;
							if (this.lastResultsRoundStart == pWVar4._MatchStartMs_k__BackingField) {
								if ((Wardraft_Match_MatchLocalFlow_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
									pWVar4 = this.director;
								}
								Wardraft_Match_MatchLocalFlow.RoundFlips = Wardraft_Match_MatchLocalFlow.RoundFlips + 1;
								if (pWVar4 == null) goto LAB_027f8d54;
								iStack_64 = pWVar4._MatchStartMs_k__BackingField;
								pIVar5 = func_0x02600b74(int_TypeInfo,&iStack_64);
								if (this.director == null) goto LAB_027f8d54;
								iStack_68 = this.director._MatchId_k__BackingField;
								in_x2 = func_0x02600b74(int_TypeInfo,&iStack_68);
								pSVar6 = System_String.Format("[MatchFlow] B1 FLIP: results of round start {0} shown again (match {1}).",pIVar5,in_x2);
								if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c(UnityEngine_Debug_TypeInfo);
								}
								UnityEngine_Debug.LogWarning(pSVar6);
							}
						}
						if (this.director == null) goto LAB_027f8d54;
						this.lastResultsRoundStart = this.director._MatchStartMs_k__BackingField;
						if ((Wardraft_Match_MatchLocalFlow_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						Wardraft_Match_MatchLocalFlow.ResultsShown = Wardraft_Match_MatchLocalFlow.ResultsShown + 1;
					}
				}
				routine = Wardraft_Match_MatchLocalFlow.GoToLobby(this,this.where == 2,in_x2);
				goto LAB_027f8ca0;
			}
		}
		if (this.where == 1) {
			Wardraft_Match_MatchLocalFlow.KeepInLobby(__this_01,pMVar8);
		}
		if (this.board != null) {
			pMVar8 = (ulong)(phase == 4);
			Wardraft_Match_MatchBoard.Show(this.board,this.where == 1,phase == 4);
			bVar1 = true;
			if (this.where != 1) {
				if (this.leaderboard == null) goto LAB_027f8d54;
				bVar1 = this.leaderboard.open != false;
			}
			if (this.laser != null) {
				this.laser.Active = bVar1;
				Wardraft_Match_MatchLocalFlow.LobbyFreezeTick(this,method_04);
				Wardraft_Match_MatchLocalFlow.PrepareForStart(this,phase,pMVar8);
				Wardraft_Match_MatchLocalFlow.TickCountdownSound(this,phase,pMVar8);
				this.lastPhase = phase;
				return;
			}
		}
		LAB_027f8d54:
		ThrowNullReferenceException();
	}

	[CompilerGenerated]
	public static int get_SpawnRefreshes()
	{
		if ((Wardraft_Match_MatchLocalFlow_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Match_MatchLocalFlow._SpawnRefreshes_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_SpawnRefreshes(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Match_MatchLocalFlow_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Match_MatchLocalFlow_TypeInfo,method);
		}
		Wardraft_Match_MatchLocalFlow._SpawnRefreshes_k__BackingField = value;
		return;
	}

	private void RefreshSpawnBeforeRespawn()
	{
		int iVar1;
		bool bVar2;
		System_String_o *pSVar3;
		System_Action_o *__this_00;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		Wardraft_Match_MatchDirector_o *object;
		Wardraft_Combat_LocalPlayerLife_o *__this_01;
		float fVar4;

		if ((Wardraft_Combat_LocalPlayerLife_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_LocalPlayerLife_TypeInfo,method);
			method = extraout_x1_00;
		}
		if ((Wardraft_Combat_LocalPlayerLife_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_LocalPlayerLife_TypeInfo,method);
			method = extraout_x1_02;
		}
		__this_01 = Wardraft_Combat_LocalPlayerLife._Instance_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar2 = UnityEngine_Object.op_Equality(__this_01,null);
		if (!bVar2) {
			bVar2 = Wardraft_Combat_LocalPlayerLife.get_IsDead(__this_01);
			if ((bVar2) && (this.where == 2)) {
				if (this.spawnRefreshed != false) {
					return;
				}
				if ((Wardraft_Match_MatchLocalFlow_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if (Wardraft_Match_MatchLocalFlow.SpawnRefreshEnabled == false) {
					return;
				}
				fVar4 = UnityEngine_Time.get_time();
				if (fVar4 < __this_01._RespawnAt_k__BackingField + -0.9) {
					return;
				}
				this.spawnRefreshed = true;
				if ((Wardraft_Match_MatchLocalFlow_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Match_MatchLocalFlow_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				iVar1 = Wardraft_Match_MatchLocalFlow._SpawnRefreshes_k__BackingField;
				if ((Wardraft_Match_MatchLocalFlow_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Match_MatchLocalFlow._SpawnRefreshes_k__BackingField = iVar1 + 1;
				object = this.director;
				__this_00 = func_0x02600c80(System_Action_TypeInfo);
				System_Action.ctor(__this_00,object, (longlong)Method_Wardraft_Match_MatchDirector_RefreshSpawn__);
				pSVar3 = "respawn: spawn asked again with the positions of now";
				(*(code *)__this_00.invoke_impl)(__this_00.method_code,__this_00.method);
				pSVar3 = System_String.Concat("[MatchFlow] ",pSVar3," done");
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				UnityEngine_Debug.Log(pSVar3);
				return;
			}
		}
		this.spawnRefreshed = false;
		return;
	}

	private void PrepareForStart(MatchPhase phase)
	{
		System_String_o *pSVar1;
		System_Collections_IEnumerator_o *routine;
		UnityEngine_Coroutine_o *pUVar2;
		System_Action_o *__this_00;
		MethodInfo *method_00;
		MethodInfo *extraout_x1;
		Wardraft_Match_MatchDirector_o *object;
		float fVar3;

		method_00 = (ulong)phase;
		if (phase != 1) {
			if (phase == 2) {
				return;
			}
			this.spawnAskedEarly = false;
			return;
		}
		if (this.lastPhase == 1) {
			if (this.mapPrepared != false) goto LAB_027fa2ec;
		}
		else {
			this.mapPrepared = false;
			this.spawnAskedEarly = false;
		}
		if (this.preparing == null) {
			routine = Wardraft_Match_MatchLocalFlow.PrepareMap(this,method_00);
			pUVar2 = UnityEngine_MonoBehaviour.StartCoroutine(this,routine);
			this.preparing = pUVar2;
			func_0x026009b8(&this.preparing,pUVar2);
		}
		LAB_027fa2ec:
		if (((this.spawnAskedEarly == false) && (this.where == 1)) && (this.spawning == false)) {
			fVar3 = Wardraft_Match_MatchDirector.get_SecondsLeft(this.director);
			if (fVar3 <= 1.2) {
				this.spawnAskedEarly = true;
				object = this.director;
				__this_00 = func_0x02600c80(System_Action_TypeInfo);
				System_Action.ctor(__this_00,object, (longlong)Method_Wardraft_Match_MatchDirector_RequestSpawn__);
				if ((Wardraft_Match_MatchLocalFlow_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar1 = "countdown: early spawn request";
				(*(code *)__this_00.invoke_impl)(__this_00.method_code,__this_00.method);
				pSVar1 = System_String.Concat("[MatchFlow] ",pSVar1," done");
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				UnityEngine_Debug.Log(pSVar1);
				return;
			}
		}
		return;
	}

	[IteratorStateMachine(typeof(MatchLocalFlow.<PrepareMap>d__64))]
	private IEnumerator PrepareMap()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Match_MatchLocalFlow_<PrepareMap>d__64_TypeInfo,method);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		return __this_00;
	}

	private void DisableLoot()
	{
		bool bVar1;
		MethodInfo *extraout_x1;
		Wardraft_Combat_LootDirector_o **ppWVar2;
		Wardraft_Combat_LootDirector_o *pWVar3;

		ppWVar2 = &this.loot;
		pWVar3 = *ppWVar2;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Equality(pWVar3,null);
		if (bVar1) {
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar3 =  UnityEngine_Object.FindObjectOfType<object>( Method_UnityEngine_Object_FindObjectOfType<LootDirector>__);
			*ppWVar2 = pWVar3;
			func_0x026009b8(ppWVar2,pWVar3);
		}
		pWVar3 = *ppWVar2;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar3,null);
		if (!bVar1) {
			return;
		}
		if (*ppWVar2 != null) {
			bVar1 = UnityEngine_Behaviour.get_enabled(*ppWVar2);
			if (!bVar1) {
				return;
			}
			pWVar3 = *ppWVar2;
			if (pWVar3 != null) {
				if (pcRam0000000005e1ad28 == (code *)0x0) {
					pcRam0000000005e1ad28 = (code *)func_0x026009d0(&UNK_01171856 /* constant table: int[] {1953066581, 1735279993, 778399337, 1634231618} */);
				}
				(*pcRam0000000005e1ad28)(pWVar3,0);
				return;
			}
		}
		ThrowNullReferenceException();
	}

	public static bool get_LocalPlaced()
	{
		bool bVar1;
		Wardraft_Match_MatchLocalFlow_o *x;
		Wardraft_Combat_LocalPlayerLife_o *this;
		Wardraft_Match_MatchDirector_o *__this_00;

		if ((Wardraft_Match_MatchLocalFlow_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Match_MatchLocalFlow_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		x = Wardraft_Match_MatchLocalFlow._Instance_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Equality(x,null);
		if (!bVar1) {
			if (x == null) {
		LAB_027fa9d0:
				ThrowNullReferenceException();
			}
			if (x.installed != false) {
				if ((Wardraft_Combat_LocalPlayerLife_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Combat_LocalPlayerLife_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if (x.spawning != false) {
					return false;
				}
				this = Wardraft_Combat_LocalPlayerLife._Instance_k__BackingField;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar1 = UnityEngine_Object.op_Inequality(this,null);
				if (bVar1) {
					if (this == null) goto LAB_027fa9d0;
					bVar1 = Wardraft_Combat_LocalPlayerLife.get_Placing(this);
					if (bVar1) {
						return false;
					}
				}
				if (x.where != 2) {
					__this_00 = x.director;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar1 = UnityEngine_Object.op_Inequality(__this_00,null);
					if (bVar1) {
						if (__this_00 == null) goto LAB_027fa9d0;
						bVar1 = Wardraft_Match_MatchDirector.get_Running(__this_00);
						if (((bVar1) && (bVar1 = Wardraft_Match_MatchDirector.get_LocalInMatch(__this_00), bVar1)) && ((__this_00._Phase_k__BackingField & 0xfe) == 2)) {
							return false;
						}
					}
				}
				if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = Wardraft_Match_MatchDirector.get_IsDeathmatch();
				if (bVar1) {
					return x.where == 2;
				}
			}
		}
		return true;
	}

	private void ClearStaleSpectators()
	{
		bool bVar1;
		Wardraft_Combat_CombatNetwork_o *__this_00;
		System_Collections_Generic_Dictionary_ValueCollection_TKey__TValue__o *__this_01;
		Il2CppObject *pIVar2;
		System_String_o *message;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		int iVar3;
		System_Collections_Generic_Dictionary_ValueCollection_Enumerator_TKey__TValue__o SStack_68;
		System_Collections_Generic_Dictionary_ValueCollection_Enumerator_TKey__TValue__o SStack_50;

		SStack_50._dictionary = 0x0;
		SStack_50._index = 0;
		SStack_50._version = 0;
		SStack_50._currentValue = 0x0;
		this.spectatorsCleared = true;
		if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_CombatNetwork_TypeInfo,method);
			method = extraout_x1_00;
		}
		if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_CombatNetwork_TypeInfo,method);
		}
		__this_00 = Wardraft_Combat_CombatNetwork._Main_k__BackingField;
		if (__this_00 != null) {
			__this_01 =  Wardraft_Combat_CombatNetwork.get_Players(__this_00);
			System_Collections_Generic_Dictionary_ValueCollection<int,_object>.GetEnumerator(&SStack_68,__this_01,  Method_System_Collections_Generic_Dictionary_ValueCollection<int,_PlayerCombatState>_GetEnumerator__);
			iVar3 = 0;
			SStack_50._index = SStack_68._index;
			SStack_50._version = SStack_68._version;
			SStack_50._currentValue = SStack_68._currentValue;
			while (bVar1 = System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_object>.MoveNext(&SStack_50,  Method_System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_PlayerCombatState>_MoveNext__), pIVar2 = SStack_50._currentValue, bVar1) {
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Inequality(pIVar2,null);
				if (bVar1) {
					if ((*(bool *)((long)pIVar2 + 0x54) == false) && (*(bool *)((long)pIVar2 + 0x72) != false))
					{
						Wardraft_Combat_PlayerCombatState.SetSpectator(pIVar2,false);
						iVar3 = iVar3 + 1;
					}
				}
			}
			System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_object>.Dispose(&SStack_50,  Method_System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_PlayerCombatState>_Dispose__);
			if (0 < iVar3) {
				if ((Wardraft_Match_MatchLocalFlow_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Match_MatchLocalFlow.StaleSpectatorClears = Wardraft_Match_MatchLocalFlow.StaleSpectatorClears + iVar3;
				SStack_68._dictionary._0_4_ = iVar3;
				pIVar2 = func_0x02600b74(int_TypeInfo,&SStack_68);
				message = System_String.Format("[VisCheck] {0} remote player(s) still marked match spectator with no match running: shown.",pIVar2);
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Debug_TypeInfo);
				}
				UnityEngine_Debug.LogWarning(message);
			}
		}
		return;
	}

	private void UpdateSpectators()
	{
		byte bVar1;
		byte bVar2;
		int iVar3;
		Il2CppObject *p;
		bool bVar4;
		bool bVar5;
		MethodInfo *pMVar6;
		System_Collections_Generic_Dictionary_ValueCollection_TKey__TValue__o *__this_00;
		Wardraft_Match_MatchRoster_o *__this_01;
		Wardraft_Match_MatchLocalFlow_c *pWVar7;
		Wardraft_Match_MatchLocalFlow_c *__this_02;
		System_Object_array *args;
		Il2CppObject *pIVar8;
		long lVar9;
		UnityEngine_Transform_o *__this_03;
		System_String_o *pSVar10;
		undefined8 uVar11;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		byte bVar12;
		System_String_o **ppSVar13;
		Wardraft_Combat_CombatNetwork_o *__this_04;
		System_Collections_Generic_Dictionary_int__float__o *__this_05;
		byte bVar14;
		System_String_o *pSVar15;
		float fVar16;
		UnityEngine_Vector3_o UVar17;
		undefined1 auStack_a8 [8];
		float fStack_a0;
		Wardraft_Combat_PlayerCombatState_o *pWStack_98;
		System_Collections_Generic_Dictionary_ValueCollection_Enumerator_TKey__TValue__o SStack_90;
		byte abStack_68 [4];
		float fStack_64;

		SStack_90._dictionary = 0x0;
		SStack_90._index = 0;
		SStack_90._version = 0;
		SStack_90._currentValue = 0x0;
		fStack_64 = 0.0;
		if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_CombatNetwork_TypeInfo,method);
			method = extraout_x1_00;
		}
		if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_CombatNetwork_TypeInfo,method);
			method = extraout_x1_02;
		}
		__this_04 = Wardraft_Combat_CombatNetwork._Main_k__BackingField;
		if (__this_04 == null) {
			return;
		}
		if (this.director != null) {
			bVar1 = this.director._Phase_k__BackingField & 0xfe;
			if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Match_MatchDirector_TypeInfo,method);
			}
			bVar4 = Wardraft_Match_MatchDirector.get_IsDeathmatch();
			pMVar6 = (ulong)bVar4;
			if ((Wardraft_Match_MatchLocalFlow_TypeInfo._2).cctor_finished == 0) {
				pMVar6 = func_0x02600b6c(Wardraft_Match_MatchLocalFlow_TypeInfo);
			}
			if (Wardraft_Match_MatchLocalFlow.HideUntilPlaced == false) {
				bVar2 = 0;
			}
			else {
				if ((Wardraft_Match_MatchLocalFlow_TypeInfo._2).cctor_finished == 0) {
					pMVar6 = func_0x02600b6c(Wardraft_Match_MatchLocalFlow_TypeInfo);
				}
				bVar5 = Wardraft_Match_MatchLocalFlow.get_LocalPlaced(pMVar6);
				bVar2 = ~bVar5 & 1;
			}
			__this_00 =  Wardraft_Combat_CombatNetwork.get_Players(__this_04);
			if (__this_00 != null) {
				System_Collections_Generic_Dictionary_ValueCollection<int,_object>.GetEnumerator(auStack_a8,__this_00,  Method_System_Collections_Generic_Dictionary_ValueCollection<int,_PlayerCombatState>_GetEnumerator__);
				SStack_90._currentValue = pWStack_98;
				do {
					do {
						do {
							bVar5 = System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_object>.MoveNext(&SStack_90,  Method_System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_PlayerCombatState>_MoveNext__);
							p = SStack_90._currentValue;
							if (!bVar5) {
								System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_object>.Dispose(&SStack_90,  Method_System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_PlayerCombatState>_Dispose__);
								return;
							}
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pMVar6 = 0x0;
							bVar5 = UnityEngine_Object.op_Equality(p,null);
						} while (bVar5);
					} while (*(bool *)((long)p + 0x1c4) != false);
					__this_01 = this.director.Roster;
					pWVar7 =  Wardraft_Match_MatchRoster.ByActor(__this_01,*(int *)((long)p + 0x50),pMVar6);
					if (bVar1 == 2) {
						if (!bVar4) {
							if (pWVar7 == null) goto LAB_027f9798;
							bVar12 = *(byte *)((long)&(pWVar7._1).byval_arg.bits + 1);
							bVar14 = bVar12 ^ 1;
							if ((bVar2 != 0) && (bVar12 != 0)) goto LAB_027f978c;
							goto LAB_027f979c;
						}
						if (bVar2 != 0) {
		LAB_027f978c:
							bVar14 = *(bool *)((long)p + 0x54) ^ 1;
							goto LAB_027f979c;
						}
						if (*(bool *)((long)p + 0x54) == false) goto LAB_027f9b88;
		LAB_027f97a8:
						bVar5 = this.where != 2;
		LAB_027f9b8c:
						if (this.visHiddenSince == null)
						{
							ThrowNullReferenceException();
						}
						System_Collections_Generic_Dictionary<int,_float>.Remove(this.visHiddenSince,*(int *)((long)p + 0x50),  Method_System_Collections_Generic_Dictionary<int,_float>_Remove__);
						if (((pWVar7 != null) && (*(bool *)((long)p + 0x54) == false)) && (*(char *)((long)&(pWVar7._1).byval_arg.bits + 1) != '\0')) {
							System_Collections_Generic_HashSet<int>.Remove(this.visUnhidden,*(int *)((long)p + 0x50), Method_System_Collections_Generic_HashSet<int>_Remove__);
						}
					}
					else {
		LAB_027f9798:
						bVar14 = 1;
		LAB_027f979c:
						if (*(bool *)((long)p + 0x54) != false) goto LAB_027f97a8;
						if (bVar14 == 0) {
							bVar12 = 0;
							__this_02 = pWVar7;
						}
						else {
							if ((Wardraft_Match_MatchLocalFlow_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar12 = Wardraft_Match_MatchLocalFlow.VisSelfCheck;
							__this_02 = Wardraft_Match_MatchLocalFlow_TypeInfo;
						}
						if (((!bVar4 && ((bVar12 & bVar1 == 2) != 0 && bVar2 == 0)) && (this.where == 2)) && (bVar5 = Wardraft_Match_MatchLocalFlow.InFieldByPose(__this_02, p,pMVar6), bVar5)) {
							bVar5 = System_Collections_Generic_Dictionary<int,_float>.TryGetValue(this.visHiddenSince,*(int *)((long)p + 0x50),&fStack_64,  Method_System_Collections_Generic_Dictionary<int,_float>_TryGetValue__);
							if (!bVar5) {
								__this_05 = this.visHiddenSince;
								iVar3 = *(int *)((long)p + 0x50);
								fVar16 = UnityEngine_Time.get_unscaledTime();
								System_Collections_Generic_Dictionary<int,_float>.set_Item(__this_05,iVar3,fVar16,  Method_System_Collections_Generic_Dictionary<int,_float>_set_Item__);
								fStack_64 = UnityEngine_Time.get_unscaledTime();
							}
							fVar16 = UnityEngine_Time.get_unscaledTime();
							if (1.5 <= fVar16 - fStack_64) {
								bVar5 = System_Collections_Generic_HashSet<int>.Contains(this.visUnhidden,*(int *)((long)p + 0x50),  Method_System_Collections_Generic_HashSet<int>_Contains__);
								if (!bVar5) {
									System_Collections_Generic_HashSet<int>.Add(this.visUnhidden,*(int *)((long)p + 0x50),  Method_System_Collections_Generic_HashSet<int>_Add__);
									if ((Wardraft_Match_MatchLocalFlow_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									if ((Wardraft_Match_MatchLocalFlow_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									iVar3 = Wardraft_Match_MatchLocalFlow. _VisUnhides_k__BackingField;
									if ((Wardraft_Match_MatchLocalFlow_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									Wardraft_Match_MatchLocalFlow._VisUnhides_k__BackingField = iVar3 + 1;
									args = func_0x02600adc(object___TypeInfo,4);
									auStack_a8._0_4_ = *(int *)((long)p + 0x50);
									pIVar8 = func_0x02600b74(int_TypeInfo,auStack_a8);
									args[0] = pIVar8;
									func_0x026009b8(args.m_Items,pIVar8);
									pSVar10 = "[VisCheck] unhid {0} reason={1} head={2:F0} phase={3}";
									if (pWVar7 == null) {
										ppSVar13 = &"no-roster-entry";
									}
									else {
										ppSVar13 = &"roster-not-inMatch";
										if (*(char *)((long)&(pWVar7._1).byval_arg.bits + 2) != '\0') {
											ppSVar13 = &"roster-eliminated";
										}
									}
									pSVar15 = *ppSVar13;
									args[1] = pSVar15;
									func_0x026009b8(args.m_Items + 1,pSVar15);
									__this_03 = Wardraft_Combat_PlayerCombatState.get_Head(p);
									UVar17 = UnityEngine_Transform.get_position(__this_03);
									fStack_a0 = UVar17.z;
									auStack_a8._4_4_ = UVar17.y;
									auStack_a8._0_4_ = UVar17.x;
									pIVar8 = func_0x02600b74(UnityEngine_Vector3_TypeInfo,auStack_a8);
									args[2] = pIVar8;
									func_0x026009b8(args.m_Items + 2,pIVar8);
									abStack_68[0] = this.director._Phase_k__BackingField;
									pIVar8 =  func_0x02600b74(Wardraft_Match_MatchPhase_TypeInfo,abStack_68);
									args[3] = pIVar8;
									func_0x026009b8(args.m_Items + 3,pIVar8);
									pSVar10 = System_String.Format(pSVar10,args);
									if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									UnityEngine_Debug.LogWarning(pSVar10);
								}
								goto LAB_027f9b88;
							}
						}
						if (bVar14 == 0) {
		LAB_027f9b88:
							bVar5 = false;
							goto LAB_027f9b8c;
						}
						bVar5 = true;
						if (*(bool *)((long)p + 0x54) != false) goto LAB_027f9b8c;
					}
					Wardraft_Combat_PlayerCombatState.SetSpectator(p,bVar5);
				} while( true );
			}
		}
		ThrowNullReferenceException();
	}

	[CompilerGenerated]
	public static int get_VisUnhides()
	{
		if ((Wardraft_Match_MatchLocalFlow_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Match_MatchLocalFlow._VisUnhides_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_VisUnhides(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Match_MatchLocalFlow_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Match_MatchLocalFlow_TypeInfo,method);
		}
		Wardraft_Match_MatchLocalFlow._VisUnhides_k__BackingField = value;
		return;
	}

	private bool InFieldByPose(PlayerCombatState p)
	{
		bool bVar1;
		UnityEngine_Transform_o *pUVar2;
		Wardraft_Match_DeathmatchSettings_o *pWVar3;
		float fVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		UnityEngine_Vector3_o UVar8;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(p,null);
		if (!bVar1) {
			if (p == null) {
		LAB_027fab48:
				ThrowNullReferenceException();
			}
			if ((p._IsDead_k__BackingField == false) && (p._IsLeaverBody_k__BackingField == false)) {
				pUVar2 = Wardraft_Combat_PlayerCombatState.get_Head(p);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar1 = UnityEngine_Object.op_Equality(pUVar2,null);
				if (!bVar1) {
					pUVar2 = Wardraft_Combat_PlayerCombatState.get_Head(p);
					if (pUVar2 != null) {
						UVar8 = UnityEngine_Transform.get_position(pUVar2);
						fVar5 = UVar8.y;
						if ((Wardraft_Match_MatchLocalFlow_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pWVar3 = Wardraft_Match_DeathmatchSettings.Get();
						if (pWVar3 != null) {
							fVar4 = UVar8.x - (pWVar3.lobbyEye).x;
							fVar6 = fVar5 - (pWVar3.lobbyEye).y;
							fVar7 = UVar8.z - (pWVar3.lobbyEye).z;
							if (fVar4 * fVar4 + fVar6 * fVar6 + fVar7 * fVar7 < 1600.0) {
								return false;
							}
							return -20.0 < fVar5 && fVar5 < 60.0;
						}
					}
					goto LAB_027fab48;
				}
			}
		}
		return false;
	}

	private static bool Step(string what, Action action)
	{
		System_String_o *message;

		if (action != null) {
			(*(code *)action.invoke_impl)(action.method_code,action.method);
			message = System_String.Concat("[MatchFlow] ",what," done");
			if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UnityEngine_Debug.Log(message);
			return true;
		}
		ThrowNullReferenceException();
	}

	[IteratorStateMachine(typeof(MatchLocalFlow.<WaitReal>d__94))]
	private static IEnumerator WaitReal(float seconds, int maxFrames)
	{
		System_Collections_IEnumerator_o *this;
		MethodInfo *extraout_x1;

		this =  func_0x02600c80(Wardraft_Match_MatchLocalFlow_<WaitReal>d__94_TypeInfo,method);
		System_Object.ctor(this);
		*(undefined4 *)&this.field_0x10 = 0;
		*(float *)&this[1].monitor = seconds;
		*(int *)((long)&this[1].monitor + 4) = maxFrames;
		return this;
	}

	[IteratorStateMachine(typeof(MatchLocalFlow.<GoToLobby>d__95))]
	private IEnumerator GoToLobby(bool fromMatch)
	{
		System_Collections_IEnumerator_o *__this_00;

		__this_00 =  func_0x02600c80(Wardraft_Match_MatchLocalFlow_<GoToLobby>d__95_TypeInfo);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		__this_00[1].field_0x10 = fromMatch;
		return __this_00;
	}

	private void FadeIn(string what)
	{
		bool bVar1;
		System_Action_o **ppSVar2;
		Wardraft_CargoPlane_CloudFall_o *pWVar3;
		System_Action_o *__this_00;
		UnityEngine_Object_o *x;
		UnityEngine_Camera_o *pUVar4;
		Wardraft_Match_MatchLocalFlow___c_o *object;
		float fVar5;

		this.blackUntilPlaced = false;
		if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Loading_LoadingScreen.Complete();
		if ((Wardraft_Match_MatchLocalFlow_<>c_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		__this_00 = Wardraft_Match_MatchLocalFlow_<>c.__9__96_0;
		if (__this_00 == null) {
			if ((Wardraft_Match_MatchLocalFlow_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			object = Wardraft_Match_MatchLocalFlow_<>c.__9;
			__this_00 = func_0x02600c80(System_Action_TypeInfo);
			method = Method_Wardraft_Match_MatchLocalFlow_<>c_<FadeIn>b__96_0__;
			System_Action.ctor(__this_00,object, (longlong)Method_Wardraft_Match_MatchLocalFlow_<>c_<FadeIn>b__96_0__);
			ppSVar2 = &Wardraft_Match_MatchLocalFlow_<>c.__9__96_0;
			*ppSVar2 = __this_00;
			func_0x026009b8(ppSVar2,__this_00);
		}
		if ((Wardraft_Match_MatchLocalFlow_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Match_MatchLocalFlow.Step(what,__this_00,method);
		pWVar3 = Wardraft_CargoPlane_CloudFall.instance;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar3,null);
		if (bVar1) {
			pWVar3 = Wardraft_CargoPlane_CloudFall.instance;
			if (pWVar3.active != false) {
				if (pWVar3.active == false) {
					return;
				}
				pWVar3.releasing = true;
				pWVar3.target = 0.0;
				x = pWVar3.wind;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Inequality(x,null);
				if (bVar1) {
					fVar5 = UnityEngine_AudioSource.get_volume(pWVar3.wind);
				}
				else {
					fVar5 = 0.3;
				}
				if (fVar5 <= 0.05) {
					fVar5 = 0.05;
				}
				pWVar3.rate = fVar5 / 1.4;
				if (pWVar3.masked != false) {
					pWVar3.masked = false;
					pUVar4 = pWVar3.cam;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar1 = UnityEngine_Object.op_Equality(pUVar4,null);
					if (!bVar1) {
						if (pWVar3.cam != null) {
							UnityEngine_Camera.set_cullingMask(pWVar3.cam,pWVar3.savedMask);
							if (pWVar3.cam != null) {
								UnityEngine_Camera.set_clearFlags(pWVar3.cam,pWVar3.savedClear);
								pUVar4 = pWVar3.cam;
								if (pUVar4 != null) {
									if (pcRam0000000005e19cd8 == (code *)0x0) {
										pcRam0000000005e19cd8 = (code *)func_0x026009d0(&UNK_0116e73a /* constant table: int[] {1953066581, 1735279993, 778399337, 1701667139} */,0);
									}
									(*pcRam0000000005e19cd8)(pUVar4,&stack0xffffffffffffffd0);
									return;
								}
							}
						}
						ThrowNullReferenceException();
					}
				}
				return;
			}
		}
		return;
	}

	private void Failsafe()
	{
		System_String_o *what;
		bool bVar1;
		bool bVar2;
		System_Action_o *pSVar3;
		System_Collections_IEnumerator_o *pSVar4;
		System_Action_o **ppSVar5;
		ulong uVar6;
		undefined8 uVar7;
		undefined8 uVar8;
		MethodInfo *method_00;
		MethodInfo *in_x2;
		Wardraft_CargoPlane_CloudFall_o *pWVar9;
		UnityEngine_Object_o *x;
		UnityEngine_Camera_o *pUVar10;
		Wardraft_Match_MatchLocalFlow___c_o *object;
		float fVar11;

		if (this.startedAt < 0.0) {
			fVar11 = UnityEngine_Time.get_realtimeSinceStartup();
			this.startedAt = fVar11;
		}
		if (this.blackUntilPlaced == false) {
			return;
		}
		if (this.director == null) goto LAB_027f9160;
		bVar1 = Wardraft_Match_MatchDirector.get_Running(this.director);
		fVar11 = this.runningSince;
		if ((bVar1) && (fVar11 < 0.0)) {
			fVar11 = UnityEngine_Time.get_realtimeSinceStartup();
			this.runningSince = fVar11;
		}
		if (((fVar11 < 0.0) || (fVar11 = UnityEngine_Time.get_realtimeSinceStartup(), fVar11 - this.runningSince <= 4.0)) && (fVar11 = UnityEngine_Time.get_realtimeSinceStartup(), fVar11 - this.startedAt <= 30.0)) {
			return;
		}
		if (this.director == null) goto LAB_027f9160;
		bVar1 = Wardraft_Match_MatchDirector.get_Running(this.director);
		if (bVar1) {
			if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = Wardraft_Match_MatchDirector.get_IsDeathmatch();
			if (!bVar1) goto LAB_027f8fc8;
			if (this.director == null) goto LAB_027f9160;
			bVar1 = Wardraft_Match_MatchDirector.get_PhaseKnown(this.director);
			if (bVar1) goto LAB_027f8fc8;
			fVar11 = UnityEngine_Time.get_realtimeSinceStartup();
			if (fVar11 - this.startedAt <= 30.0) {
				return;
			}
			bVar1 = true;
		}
		else {
		LAB_027f8fc8:
			bVar1 = false;
		}
		if (this.director != null) {
			bVar2 = Wardraft_Match_MatchDirector.get_Running(this.director);
			if (bVar2) {
				if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = Wardraft_Match_MatchDirector.get_IsDeathmatch();
				if (!bVar1 && ((bVar2 ^ 0xffU) & 1) == 0) {
					if (this.director == null) goto LAB_027f9160;
					if (this.director._Phase_k__BackingField != 4) {
						if (this.spawning != false) {
							return;
						}
						if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						UnityEngine_Debug.LogWarning("[MatchFlow] failsafe: DEATHMATCH state late, spawning now");
						pSVar4 = Wardraft_Match_MatchLocalFlow.GoToMatch(this,method_00);
						if (pSVar4 == null) {
							func_0x02600a20(&System_NullReferenceException_TypeInfo,0,0);
							uVar7 = func_0x02600c80();
							uVar8 = func_0x02600a20(&"routine is null");
							FUN_04b526d4(uVar7,uVar8,0);
						}
						else {
							if (pcRam0000000005e1aed0 == (code *)0x0) {
								pcRam0000000005e1aed0 = (code *)func_0x026009d0(&UNK_0116cc75 /* constant table: int[] {1953066581, 1735279993, 778399337, 1869508429} */);
							}
							uVar6 = (*pcRam0000000005e1aed0)(this);
							if ((uVar6 & 1) != 0) {
								if (pcRam0000000005e1aee0 == (code *)0x0) {
									pcRam0000000005e1aee0 = (code *)func_0x026009d0(&UNK_01178275 /* constant table: int[] {1953066581, 1735279993, 778399337, 1869508429} */);
								}
								(*pcRam0000000005e1aee0)(this,pSVar4);
								return;
							}
							func_0x02600a20(&System_ArgumentException_TypeInfo);
							uVar7 = func_0x02600c80();
							uVar8 = func_0x02600a20(&"Coroutines can only be stopped on a MonoBehaviour");
							FUN_04aa56bc(uVar7,uVar8,0);
						}
						uVar8 = func_0x02600a20(&Method_UnityEngine_MonoBehaviour_StartCoroutine__);
						FUN_02600b5c(uVar7,uVar8);
					}
				}
			}
			if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UnityEngine_Debug.LogWarning("[MatchFlow] failsafe: not placed at the lobby in time, placing + fading in now");
			UnityEngine_MonoBehaviour.StopAllCoroutines(this);
			this.spawning = false;
			if (this.director != null) {
				bVar1 = Wardraft_Match_MatchDirector.get_Running(this.director);
				if (bVar1) {
					pSVar3 = func_0x02600c80(System_Action_TypeInfo);
					in_x2 = Method_Wardraft_Match_MatchLocalFlow_PlaceAtLobby__;
					System_Action.ctor(pSVar3,this, (longlong)Method_Wardraft_Match_MatchLocalFlow_PlaceAtLobby__);
					if ((Wardraft_Match_MatchLocalFlow_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_Match_MatchLocalFlow.Step("failsafe: place",pSVar3,in_x2);
					this.where = 1;
				}
				what = "failsafe: fade-in";
				this.blackUntilPlaced = false;
				if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Loading_LoadingScreen.Complete();
				if ((Wardraft_Match_MatchLocalFlow_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar3 = Wardraft_Match_MatchLocalFlow_<>c.__9__96_0;
				if (pSVar3 == null) {
					if ((Wardraft_Match_MatchLocalFlow_<>c_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					object = Wardraft_Match_MatchLocalFlow_<>c.__9;
					pSVar3 = func_0x02600c80(System_Action_TypeInfo);
					in_x2 = Method_Wardraft_Match_MatchLocalFlow_<>c_<FadeIn>b__96_0__;
					System_Action.ctor(pSVar3,object, (longlong)Method_Wardraft_Match_MatchLocalFlow_<>c_<FadeIn>b__96_0__);
					ppSVar5 = &Wardraft_Match_MatchLocalFlow_<>c.__9__96_0;
					*ppSVar5 = pSVar3;
					func_0x026009b8(ppSVar5,pSVar3);
				}
				if ((Wardraft_Match_MatchLocalFlow_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Match_MatchLocalFlow.Step(what,pSVar3,in_x2);
				pWVar9 = Wardraft_CargoPlane_CloudFall.instance;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Inequality(pWVar9,null);
				if (bVar1) {
					pWVar9 = Wardraft_CargoPlane_CloudFall.instance;
					if (pWVar9.active != false) {
						if (pWVar9.active == false) {
							return;
						}
						pWVar9.releasing = true;
						pWVar9.target = 0.0;
						x = pWVar9.wind;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar1 = UnityEngine_Object.op_Inequality(x,null);
						if (bVar1) {
							fVar11 = UnityEngine_AudioSource.get_volume(pWVar9.wind);
						}
						else {
							fVar11 = 0.3;
						}
						if (fVar11 <= 0.05) {
							fVar11 = 0.05;
						}
						pWVar9.rate = fVar11 / 1.4;
						if (pWVar9.masked != false) {
							pWVar9.masked = false;
							pUVar10 = pWVar9.cam;
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar1 = UnityEngine_Object.op_Equality(pUVar10,null);
							if (!bVar1) {
								if (pWVar9.cam != null) {
									UnityEngine_Camera.set_cullingMask(pWVar9.cam,pWVar9.savedMask);
									if (pWVar9.cam != null) {
										UnityEngine_Camera.set_clearFlags(pWVar9.cam,pWVar9.savedClear);
										pUVar10 = pWVar9.cam;
										if (pUVar10 != null) {
											if (pcRam0000000005e19cd8 == (code *)0x0) {
												pcRam0000000005e19cd8 = (code *)func_0x026009d0(&UNK_0116e73a /* constant table: int[] {1953066581, 1735279993, 778399337, 1701667139} */,0);
											}
											(*pcRam0000000005e19cd8)(pUVar10,&stack0xffffffffffffffd0);
											return;
										}
									}
								}
								ThrowNullReferenceException();
							}
						}
						return;
					}
				}
				return;
			}
		}
		LAB_027f9160:
		ThrowNullReferenceException();
	}

	private void OnApplicationFocus(bool focus)
	{
		bool bVar1;
		System_String_o *pSVar2;
		System_Action_o *__this_00;
		Wardraft_Combat_ScreenFx_o *__this_01;
		MethodInfo *method_00;
		Wardraft_Combat_LocalPlayerLife_o *pWVar3;
		Wardraft_Match_MatchLocalFlow_Where_c *pWStack_48;
		undefined8 uStack_40;
		int iStack_38;

		if ((focus) && (this.installed != false)) {
			pWStack_48 = Wardraft_Match_MatchLocalFlow_Where_TypeInfo;
			uStack_40 = 0xffffffffffffffff;
			iStack_38 = this.where;
			pSVar2 = System_Enum.ToString(&pWStack_48);
			pSVar2 = System_String.Concat("[MatchFlow] focus back (",pSVar2,")");
			if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Debug_TypeInfo);
			}
			UnityEngine_Debug.Log(pSVar2);
			if ((this.where == 1) && (this.spawning == false)) {
				__this_00 = func_0x02600c80(System_Action_TypeInfo);
				method_00 = Method_Wardraft_Match_MatchLocalFlow_PlaceAtLobby__;
				System_Action.ctor(__this_00,this, (longlong)Method_Wardraft_Match_MatchLocalFlow_PlaceAtLobby__);
				if ((Wardraft_Match_MatchLocalFlow_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Match_MatchLocalFlow.Step("focus: re-place lobby",__this_00,method_00);
			}
			if (((this.spawning == false) && (this.blackUntilPlaced == false)) && (this.where != 0)) {
				if ((Wardraft_Combat_ScreenFx_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				__this_01 = Wardraft_Combat_ScreenFx.Get();
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar1 = UnityEngine_Object.op_Inequality(__this_01,null);
				if (bVar1) {
					if (__this_01 == null) {
		LAB_027fb134:
						ThrowNullReferenceException();
					}
					if (0.01 < __this_01.fade) {
						if ((Wardraft_Combat_LocalPlayerLife_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						if ((Wardraft_Combat_LocalPlayerLife_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pWVar3 = Wardraft_Combat_LocalPlayerLife. _Instance_k__BackingField;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Object_TypeInfo);
						}
						bVar1 = UnityEngine_Object.op_Inequality(pWVar3,null);
						if (bVar1) {
							if ((Wardraft_Combat_LocalPlayerLife_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							if ((Wardraft_Combat_LocalPlayerLife_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pWVar3 = Wardraft_Combat_LocalPlayerLife. _Instance_k__BackingField;
							if (pWVar3 == null) goto LAB_027fb134;
							bVar1 = Wardraft_Combat_LocalPlayerLife.get_IsDead(pWVar3);
							if (!bVar1) {
								Wardraft_Combat_ScreenFx.FadeTo(__this_01,0.0,0.3);
							}
						}
					}
				}
			}
		}
		return;
	}

	private void OnApplicationPause(bool paused)
	{
		bool bVar1;
		System_String_o *pSVar2;
		System_Action_o *__this_00;
		Wardraft_Combat_ScreenFx_o *__this_01;
		MethodInfo *method_00;
		Wardraft_Combat_LocalPlayerLife_o *pWVar3;
		Wardraft_Match_MatchLocalFlow_Where_c *pWStack_48;
		undefined8 uStack_40;
		int iStack_38;

		if (paused) {
			return;
		}
		if (this.installed != false) {
			pWStack_48 = Wardraft_Match_MatchLocalFlow_Where_TypeInfo;
			uStack_40 = 0xffffffffffffffff;
			iStack_38 = this.where;
			pSVar2 = System_Enum.ToString(&pWStack_48);
			pSVar2 = System_String.Concat("[MatchFlow] focus back (",pSVar2,")");
			if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Debug_TypeInfo);
			}
			UnityEngine_Debug.Log(pSVar2);
			if ((this.where == 1) && (this.spawning == false)) {
				__this_00 = func_0x02600c80(System_Action_TypeInfo);
				method_00 = Method_Wardraft_Match_MatchLocalFlow_PlaceAtLobby__;
				System_Action.ctor(__this_00,this, (longlong)Method_Wardraft_Match_MatchLocalFlow_PlaceAtLobby__);
				if ((Wardraft_Match_MatchLocalFlow_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Match_MatchLocalFlow.Step("focus: re-place lobby",__this_00,method_00);
			}
			if (((this.spawning == false) && (this.blackUntilPlaced == false)) && (this.where != 0)) {
				if ((Wardraft_Combat_ScreenFx_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				__this_01 = Wardraft_Combat_ScreenFx.Get();
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar1 = UnityEngine_Object.op_Inequality(__this_01,null);
				if (bVar1) {
					if (__this_01 == null) {
		LAB_027fb134:
						ThrowNullReferenceException();
					}
					if (0.01 < __this_01.fade) {
						if ((Wardraft_Combat_LocalPlayerLife_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						if ((Wardraft_Combat_LocalPlayerLife_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pWVar3 = Wardraft_Combat_LocalPlayerLife. _Instance_k__BackingField;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Object_TypeInfo);
						}
						bVar1 = UnityEngine_Object.op_Inequality(pWVar3,null);
						if (bVar1) {
							if ((Wardraft_Combat_LocalPlayerLife_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							if ((Wardraft_Combat_LocalPlayerLife_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pWVar3 = Wardraft_Combat_LocalPlayerLife. _Instance_k__BackingField;
							if (pWVar3 == null) goto LAB_027fb134;
							bVar1 = Wardraft_Combat_LocalPlayerLife.get_IsDead(pWVar3);
							if (!bVar1) {
								Wardraft_Combat_ScreenFx.FadeTo(__this_01,0.0,0.3);
							}
						}
					}
				}
			}
		}
		return;
	}

	private void PlaceAtLobby()
	{
		UnityEngine_Vector3_o UVar1;
		bool bVar2;
		Wardraft_Match_DeathmatchSettings_o *pWVar3;
		MethodInfo *extraout_x1;
		GorillaLocomotion_Player_o *player;
		Wardraft_Match_MatchBoard_o *__this_00;
		float fVar4;

		player = GorillaLocomotion_Player._instance;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Equality(player,null);
		if (bVar2) {
			return;
		}
		if ((Wardraft_Player_LocomotionTeleport_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Player_LocomotionTeleport.SetFrozen(player,true);
		if ((Wardraft_Match_MatchLocalFlow_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar3 = Wardraft_Match_DeathmatchSettings.Get();
		if (pWVar3 != null) {
			UVar1 = pWVar3.lobbyEye;
			pWVar3 = Wardraft_Match_DeathmatchSettings.Get();
			if (pWVar3 != null) {
				Wardraft_Player_LocomotionTeleport.TeleportHead(player,UVar1,pWVar3.lobbyYaw);
				if ((Wardraft_Interaction_HandGrabber_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Interaction_HandGrabber_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Interaction_HandGrabber._InputBlocked_k__BackingField = true;
				__this_00 = this.board;
				pWVar3 = Wardraft_Match_DeathmatchSettings.Get();
				if (pWVar3 != null) {
					UVar1 = pWVar3.lobbyEye;
					pWVar3 = Wardraft_Match_DeathmatchSettings.Get();
					if ((pWVar3 != null) && (__this_00 != null)) {
						Wardraft_Match_MatchBoard.PlaceInFront(__this_00,UVar1,pWVar3.lobbyYaw);
						if ((Wardraft_Rendering_LobbyViewFreeze_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						Wardraft_Rendering_LobbyViewFreeze.Unfreeze();
						fVar4 = UnityEngine_Time.get_unscaledTime();
						this.lobbyPlacedAt = fVar4;
						return;
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	private void KeepInLobby()
	{
		int iVar1;
		bool bVar2;
		UnityEngine_Object_o *x;
		Wardraft_Player_LocomotionTeleport_StaticFields *pWVar3;
		GorillaLocomotion_Player_o **ppGVar4;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		GorillaLocomotion_Player_o *x_00;

		if ((Wardraft_Interaction_HandGrabber_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Interaction_HandGrabber_TypeInfo,method);
			method = extraout_x1_00;
		}
		if ((Wardraft_Interaction_HandGrabber_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Interaction_HandGrabber_TypeInfo,method);
		}
		Wardraft_Interaction_HandGrabber._InputBlocked_k__BackingField = true;
		x_00 = GorillaLocomotion_Player._instance;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Inequality(x_00,null);
		if (bVar2) {
			bVar2 = UnityEngine_Behaviour.get_enabled(x_00);
			if (bVar2) {
				if ((Wardraft_Player_LocomotionTeleport_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Object.op_Equality(x_00,null);
				if (bVar2) {
					return;
				}
				if ((Wardraft_Loading_PlayerReady_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = Wardraft_Loading_PlayerReady.get_Frozen();
				if (bVar2) {
					if ((Wardraft_Player_LocomotionTeleport_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pWVar3 = Wardraft_Player_LocomotionTeleport_TypeInfo.static_fields;
					ppGVar4 = &pWVar3.deferredPlayer;
					*ppGVar4 = 0x0;
					pWVar3.deferredUnfreeze = false;
					func_0x026009b8(ppGVar4,0);
				}
				if ((Wardraft_Player_LocomotionTeleport_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Object.op_Equality(x_00,null);
				if (bVar2) {
					return;
				}
				if ((Wardraft_Player_LocomotionTeleport_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Player_LocomotionTeleport_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				iVar1 = Wardraft_Player_LocomotionTeleport. _FreezeChanges_k__BackingField;
				if ((Wardraft_Player_LocomotionTeleport_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Player_LocomotionTeleport._FreezeChanges_k__BackingField = iVar1 + 1;
				if (x_00 != null) {
					x =  UnityEngine_Component.GetComponent<object>(x_00, Method_UnityEngine_Component_GetComponent<Rigidbody>__);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					bVar2 = UnityEngine_Object.op_Inequality(x,null);
					if (bVar2) {
						if (x == null) goto LAB_02b9f8d8;
						bVar2 = UnityEngine_Rigidbody.get_isKinematic(x);
						if (!bVar2) {
							UnityEngine_Rigidbody.set_velocity(x, UnityEngine_Vector3.zeroVector);
							UnityEngine_Rigidbody.set_angularVelocity(x, UnityEngine_Vector3.zeroVector);
						}
						UnityEngine_Rigidbody.set_isKinematic(x,true);
					}
					if (pcRam0000000005e1ad28 == (code *)0x0) {
						pcRam0000000005e1ad28 = (code *)func_0x026009d0(&UNK_01171856 /* constant table: int[] {1953066581, 1735279993, 778399337, 1634231618} */);
					}
					(*pcRam0000000005e1ad28)(x_00,0);
					return;
				}
		LAB_02b9f8d8:
				ThrowNullReferenceException();
			}
		}
		return;
	}

	[IteratorStateMachine(typeof(MatchLocalFlow.<GoToMatch>d__104))]
	private IEnumerator GoToMatch()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Match_MatchLocalFlow_<GoToMatch>d__104_TypeInfo,method);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		return __this_00;
	}

	private void OnPhaseChanged(MatchPhase old, MatchPhase now)
	{
		Il2CppObject *item;
		bool bVar1;
		int iVar2;
		System_Collections_Generic_List_NetworkedGrabbable__o *__this_00;
		System_String_o *a;
		Wardraft_Match_DeathmatchItems_c *method_00;
		Wardraft_Match_DeathmatchSettings_o *pWVar3;
		MethodInfo *method_01;
		Wardraft_Network_Items_ItemNetwork_o *__this_01;
		Wardraft_Interaction_Grabbable_o *__this_02;
		Wardraft_Network_Items_NetworkedGun_o *x;
		System_Collections_Generic_List_Enumerator_T__o SStack_88;
		System_Collections_Generic_List_Enumerator_T__o aSStack_70 [2];

		if (now != 3) {
			if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = Wardraft_Match_MatchDirector.get_IsDeathmatch();
			if (old != 2) {
				return;
			}
			if (now != 4) {
				return;
			}
			if (!bVar1) {
				return;
			}
		}
		if (this.where == 2) {
			if ((Wardraft_Match_DeathmatchItems_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Match_DeathmatchItems.StripLocal();
		}
		bVar1 = Wardraft_Match_MatchDirector.get_IsAuthority(this.director);
		if (!bVar1) {
			return;
		}
		if ((Wardraft_Match_DeathmatchItems_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		aSStack_70[0]._list = 0x0;
		aSStack_70[0]._index = 0;
		aSStack_70[0]._version = 0;
		aSStack_70[0]._current = 0x0;
		__this_01 = Wardraft_Network_Items_ItemNetwork._Main_k__BackingField;
		if (__this_01 != null) {
			if ((Wardraft_Match_DeathmatchItems_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Network_Items_ItemNetwork.GetRuntimeItems(__this_01,Wardraft_Match_DeathmatchItems.scratch);
			__this_00 = Wardraft_Match_DeathmatchItems.scratch;
			System_Collections_Generic_List<object>.GetEnumerator(&SStack_88,__this_00,  Method_System_Collections_Generic_List<NetworkedGrabbable>_GetEnumerator__);
			aSStack_70[0]._index = SStack_88._index;
			aSStack_70[0]._version = SStack_88._version;
			aSStack_70[0]._list = SStack_88._list;
			aSStack_70[0]._current = SStack_88._current;
		LAB_027aa984:
			bVar1 = System_Collections_Generic_List_Enumerator<object>.MoveNext(aSStack_70,  Method_System_Collections_Generic_List_Enumerator<NetworkedGrabbable>_MoveNext__);
			item = aSStack_70[0]._current;
			if (bVar1) {
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Equality(item,null);
				if (!bVar1) {
					__this_02 = *(Wardraft_Interaction_Grabbable_o **)((long)item + 0x28);
					bVar1 = Wardraft_Interaction_Grabbable.get_IsHeld(__this_02);
					if ((((!bVar1) && (__this_02._HeldElsewhere_k__BackingField == false)) && (__this_02._IsAttached_k__BackingField == false)) && ((__this_02._IsStowed_k__BackingField == false && (iVar2 = Wardraft_Network_Items_ItemNetwork.RuntimeTag(__this_01,item), iVar2 != 0x385)))) {
						if (__this_02.holdStill != false) {
							x = *(Wardraft_Network_Items_NetworkedGun_o **)((long)item + 0x30);
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar1 = UnityEngine_Object.op_Inequality(x,null);
							if (bVar1) {
								a = Wardraft_Network_Items_ItemNetwork.RuntimeKey(__this_01,item);
								method_00 = Wardraft_Match_DeathmatchItems_TypeInfo;
								if ((Wardraft_Match_DeathmatchItems_TypeInfo._2).cctor_finished == 0) {
									method_00 = func_0x02600b6c();
								}
								pWVar3 = Wardraft_Match_DeathmatchSettings.Get(method_00);
								method_01 = 0x0;
								bVar1 = System_String.op_Equality(a,pWVar3.pistolKey);
								if (bVar1) {
									if ((Wardraft_Match_DeathmatchItems_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									bVar1 = Wardraft_Match_DeathmatchItems.PistolLifeOn(__this_01,item, method_01);
									if (bVar1) goto LAB_027aa984;
								}
							}
						}
						Wardraft_Network_Items_ItemNetwork.Despawn(__this_01,item);
					}
				}
				goto LAB_027aa984;
			}
			System_Collections_Generic_List_Enumerator<object>.Dispose(aSStack_70,  Method_System_Collections_Generic_List_Enumerator<NetworkedGrabbable>_Dispose__);
			Wardraft_Network_Items_ItemNetwork.FlushSpawns(__this_01);
		}
		return;
	}

	private void OnMatchReset()
	{
		bool bVar1;
		UnityEngine_Transform_o *__this_00;
		UnityEngine_GameObject_o *__this_01;
		Wardraft_Match_SupplyDrops_o *__this_02;
		Wardraft_Match_KillFeed_o *pWVar2;
		UnityEngine_Coroutine_o *routine;
		Wardraft_Match_KillFeed_Row_array *pWVar3;
		ulong uVar4;
		Wardraft_Maps_MapDoors_o *__this_03;
		Wardraft_Maps_MapBreakables_o *__this_04;

		if (this.director != null) {
			bVar1 = Wardraft_Match_MatchDirector.get_IsAuthority(this.director);
			if (bVar1) {
				if ((Wardraft_Match_DeathmatchItems_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Match_DeathmatchItems.ClearWorld();
			}
			if (this.mapPrepared == false) {
				routine = this.preparing;
				if (routine != null) {
					UnityEngine_MonoBehaviour.StopCoroutine(this,routine);
					this.preparing = 0x0;
					func_0x026009b8(&this.preparing,0);
				}
				if ((Wardraft_Maps_MapDoors_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Maps_MapDoors_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				__this_03 = Wardraft_Maps_MapDoors._Current_k__BackingField;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar1 = UnityEngine_Object.op_Inequality(__this_03,null);
				if (bVar1) {
					if (__this_03 == null) goto LAB_027fb700;
					Wardraft_Maps_MapDoors.ResetAll(__this_03);
				}
				if ((Wardraft_Maps_MapBreakables_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Maps_MapBreakables_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				__this_04 = Wardraft_Maps_MapBreakables._Current_k__BackingField;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar1 = UnityEngine_Object.op_Inequality(__this_04,null);
				if (bVar1) {
					if (__this_04 == null) goto LAB_027fb700;
					Wardraft_Maps_MapBreakables.ResetAll(__this_04);
				}
				__this_02 =  UnityEngine_Component.GetComponent<object>(this,  Method_UnityEngine_Component_GetComponent<SupplyDrops>__);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar1 = UnityEngine_Object.op_Inequality(__this_02,null);
				if (bVar1) {
					if (__this_02 == null) goto LAB_027fb700;
					Wardraft_Match_SupplyDrops.ClearAll(__this_02);
				}
				pWVar2 = this.feed;
				if (pWVar2 != null) {
					uVar4 = 0;
					while (pWVar3 = pWVar2.rows, pWVar3 != null) {
						if (pWVar3[uVar4] != null) {
							__this_00 = pWVar3[uVar4].t;
							if ((__this_00 == null) || (__this_01 = UnityEngine_Component.get_gameObject(__this_00), __this_01 == null)) break;
							UnityEngine_GameObject.SetActive(__this_01,false);
						}
						uVar4 = uVar4 + 1;
						if (uVar4 == 6) {
							return;
						}
					}
					ThrowNullReferenceException();
				}
			}
			else {
				this.mapPrepared = false;
			}
			return;
		}
		LAB_027fb700:
		ThrowNullReferenceException();
	}

	private void OnLobbyJoin()
	{
		bool bVar1;
		Wardraft_Match_DeathmatchSettings_o *pWVar2;
		Wardraft_Audio_SoundSet_o *__this_00;
		UnityEngine_AudioClip_o *value;
		UnityEngine_AudioSource_o *__this_01;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		MethodInfo *extraout_x1_00;
		System_Action_AudioSource__SoundSet__o *pSVar3;
		float fVar4;
		float fVar5;

		if (this.where != 1) {
			return;
		}
		if ((Wardraft_Match_MatchLocalFlow_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Match_MatchLocalFlow_TypeInfo,method);
		}
		pWVar2 = Wardraft_Match_DeathmatchSettings.Get();
		__this_00 = pWVar2.joinCheck;
		method_00 = 0x2;
		if (__this_00 != null) {
			value = Wardraft_Audio_SoundSet.Pick(__this_00,method_00);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar1 = UnityEngine_Object.op_Equality(value,null);
			if (!bVar1) {
				__this_01 = Wardraft_Audio_SfxPool.Next();
				UnityEngine_AudioSource.set_spatialBlend(__this_01,0.0);
				UnityEngine_AudioSource.set_panStereo(__this_01,0.0);
				UnityEngine_AudioSource.set_clip(__this_01,value);
				fVar5 = __this_00.pitch;
				fVar4 = UnityEngine_Random.Range(-__this_00.pitchRandom,__this_00.pitchRandom);
				UnityEngine_AudioSource.set_pitch(__this_01,fVar5 * (fVar4 + 1.0));
				fVar5 = __this_00.volume;
				fVar4 = UnityEngine_Random.Range(0.0,__this_00.volumeRandom);
				fVar4 = fVar5 * 1.0 * (1.0 - fVar4);
				if (1.0 < fVar4) {
					fVar4 = 1.0;
				}
				UnityEngine_AudioSource.set_volume(__this_01,fVar4);
				if ((Wardraft_Audio_AudioMix_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Audio_AudioMix.Route(__this_01,2);
				UnityEngine_AudioSource.Play(__this_01);
				pSVar3 = Wardraft_Audio_SfxPool.Played;
				if (pSVar3 != null) {
					(*(code *)pSVar3.invoke_impl)(pSVar3.method_code,__this_01,__this_00,pSVar3.method);
					return;
				}
			}
		}
		return;
	}

	private void TickCountdownSound(MatchPhase phase)
	{
		int iVar1;
		bool bVar2;
		Wardraft_Match_DeathmatchSettings_o *pWVar3;
		Wardraft_Audio_SoundSet_o *__this_00;
		UnityEngine_AudioClip_o *value;
		UnityEngine_AudioSource_o *__this_01;
		MethodInfo *method_00;
		MethodInfo *extraout_x1;
		int iVar4;
		UnityEngine_AudioClip_array *pUVar5;
		Wardraft_Audio_SoundSet_o **ppWVar6;
		System_Action_AudioSource__SoundSet__o *pSVar7;
		float fVar8;
		float fVar9;

		if (this.director == null) goto LAB_027fa654;
		fVar8 = Wardraft_Match_MatchDirector.get_SecondsLeft(this.director);
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		iVar1 = -0x80000000;
		if ((float)(int)fVar8 != INFINITY) {
			iVar1 = (int)fVar8;
		}
		if (phase == 2) {
			if ((Wardraft_Match_MatchLocalFlow_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar3 = Wardraft_Match_DeathmatchSettings.Get();
			if (pWVar3 == null) goto LAB_027fa654;
			iVar4 = -1;
			if ((0.0 < fVar8) && (fVar8 <= (float)pWVar3.finalCountdown)) {
		LAB_027fa4d4:
				iVar4 = iVar1;
				if (iVar1 != this.lastTick) {
					if ((Wardraft_Match_MatchLocalFlow_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pWVar3 = Wardraft_Match_DeathmatchSettings.Get();
					if (pWVar3 == null) goto LAB_027fa654;
					Wardraft_Audio_SfxPool.Play2D(pWVar3.countdownTick,1.0,2);
				}
			}
		}
		else {
			iVar4 = -1;
			if (((0.0 < fVar8) && (phase == 1)) && (fVar8 <= 3.05)) {
				if (this.where == 1) goto LAB_027fa4d4;
				iVar4 = -1;
			}
		}
		this.lastTick = iVar4;
		if ((this.lastPhase != 1) || (phase != 2)) {
			if (this.lastPhase != 2) {
				return;
			}
			if (phase != 3) {
				if (phase != 4) {
					return;
				}
				if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = Wardraft_Match_MatchDirector.get_IsDeathmatch();
				if (!bVar2) {
					return;
				}
			}
		}
		if ((Wardraft_Match_MatchLocalFlow_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar3 = Wardraft_Match_DeathmatchSettings.Get();
		if ((pWVar3 != null) && (pWVar3.countdownGo != null)) {
			if (pWVar3.countdownGo.clips != null) {
				if ((Wardraft_Match_MatchLocalFlow_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar3 = Wardraft_Match_DeathmatchSettings.Get();
				if (((pWVar3 == null) || (pWVar3.countdownGo == null)) || (pUVar5 = pWVar3.countdownGo.clips, pUVar5 == null)) goto LAB_027fa654;
				if (pUVar5.Length != 0) {
					if ((Wardraft_Match_MatchLocalFlow_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pWVar3 = Wardraft_Match_DeathmatchSettings.Get();
					if (pWVar3 == null) goto LAB_027fa654;
					ppWVar6 = &pWVar3.countdownGo;
					goto LAB_027fa630;
				}
			}
			if ((Wardraft_Match_MatchLocalFlow_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar3 = Wardraft_Match_DeathmatchSettings.Get();
			if (pWVar3 != null) {
				ppWVar6 = &pWVar3.countdownTick;
		LAB_027fa630:
				__this_00 = *ppWVar6;
				method_00 = 0x2;
				if (__this_00 != null) {
					value = Wardraft_Audio_SoundSet.Pick(__this_00,method_00);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					bVar2 = UnityEngine_Object.op_Equality(value,null);
					if (!bVar2) {
						__this_01 = Wardraft_Audio_SfxPool.Next();
						UnityEngine_AudioSource.set_spatialBlend(__this_01,0.0);
						UnityEngine_AudioSource.set_panStereo(__this_01,0.0);
						UnityEngine_AudioSource.set_clip(__this_01,value);
						fVar9 = __this_00.pitch;
						fVar8 = UnityEngine_Random.Range(-__this_00.pitchRandom,__this_00.pitchRandom);
						UnityEngine_AudioSource.set_pitch(__this_01,fVar9 * (fVar8 + 1.0));
						fVar9 = __this_00.volume;
						fVar8 = UnityEngine_Random.Range(0.0,__this_00.volumeRandom);
						fVar8 = fVar9 * 1.0 * (1.0 - fVar8);
						if (1.0 < fVar8) {
							fVar8 = 1.0;
						}
						UnityEngine_AudioSource.set_volume(__this_01,fVar8);
						if ((Wardraft_Audio_AudioMix_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						Wardraft_Audio_AudioMix.Route(__this_01,2);
						UnityEngine_AudioSource.Play(__this_01);
						pSVar7 = Wardraft_Audio_SfxPool.Played;
						if (pSVar7 != null) {
							(*(code *)pSVar7.invoke_impl)(pSVar7.method_code,__this_01,__this_00,pSVar7.method);
							return;
						}
					}
				}
				return;
			}
		}
		LAB_027fa654:
		ThrowNullReferenceException();
	}

	public void .ctor()
	{
		System_Collections_Generic_Dictionary_int__float__o *__this_00;
		System_Collections_Generic_HashSet_int__o *__this_01;
		MethodInfo *extraout_x1;
		undefined8 uVar1;

		uVar1 = NEON_fmov(0xbf800000,4);
		this.blackUntilPlaced = true;
		this.lastTick = -1;
		this.lobbyPlacedAt = -1.0;
		this.resultsSeenAt = (float)(int)uVar1;
		this.notRunningSince = (float)(int)((ulong)uVar1 >> 0x20);
		__this_00 =  func_0x02600c80(System_Collections_Generic_Dictionary<int,_float>_TypeInfo,method);
		System_Collections_Generic_Dictionary<int,_float>.ctor(__this_00, Method_System_Collections_Generic_Dictionary<int,_float>__ctor__);
		this.visHiddenSince = __this_00;
		func_0x026009b8(&this.visHiddenSince,__this_00);
		__this_01 =  func_0x02600c80(System_Collections_Generic_HashSet<int>_TypeInfo);
		System_Collections_Generic_HashSet<int>.ctor(__this_01,Method_System_Collections_Generic_HashSet<int>__ctor__);
		this.visUnhidden = __this_01;
		func_0x026009b8(&this.visUnhidden,__this_01);
		this.runningSince = (float)(int)uVar1;
		this.startedAt = (float)(int)((ulong)uVar1 >> 0x20);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}

	private static void .cctor()
	{
		System_Func_NetworkedGrabbable__int__float__o *this;
		Wardraft_Match_MatchLocalFlow_StaticFields *pWVar1;

		this =  func_0x02600c80(System_Func<NetworkedGrabbable,_int,_float>_TypeInfo);
		System_Func<object,_int,_float>.ctor(this,0x0, (longlong)Method_Wardraft_Match_DeathmatchItems_LooseLifetime__, 0x0);
		Wardraft_Match_MatchLocalFlow.LooseLifetimeFn = this;
		func_0x026009b8(Wardraft_Match_MatchLocalFlow_TypeInfo.static_fields,this);
		pWVar1 = Wardraft_Match_MatchLocalFlow_TypeInfo.static_fields;
		pWVar1.SpawnRefreshEnabled = true;
		pWVar1.ResultsHold = true;
		pWVar1.ResultsHoldSeconds = 1.0;
		pWVar1.HideUntilPlaced = true;
		pWVar1.VisSelfCheck = true;
		return;
	}

	[CompilerGenerated]
	private bool <Start>b__23_0()
	{
		bool bVar1;
		MethodInfo *extraout_x1;
		Wardraft_Match_Leaderboard_o *x;

		if (this.installed != false) {
			if ((this.where == 1) && (this.spawning == false)) {
				return true;
			}
			x = this.leaderboard;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
			}
			bVar1 = UnityEngine_Object.op_Inequality(x,null);
			if (bVar1) {
				if (this.leaderboard != null) {
					return this.leaderboard.open != false;
				}
				ThrowNullReferenceException();
			}
		}
		return false;
	}

	[CompilerGenerated]
	private bool <Start>b__23_1()
	{
		if (this.installed != false) {
			return this.blackUntilPlaced != false;
		}
		return false;
	}

	[CompilerGenerated]
	private void <Install>b__32_2()
	{
		bool bVar1;
		int iVar2;
		int iVar3;
		Wardraft_Match_MatchDirector_c *method_00;
		System_Byte_array *data;
		MethodInfo *pMVar4;
		Wardraft_Match_MatchDirector_o *__this_00;
		undefined8 *puVar5;
		MethodInfo *method_01;
		System_Byte_array *method_02;
		Wardraft_Match_MatchNet_StaticFields *pWVar6;
		long lVar7;
		ulong uVar8;
		int *piVar9;
		System_Action_int__MatchMessage__byte____o *pSVar10;
		Wardraft_Match_IMatchTransport_o *pWVar11;
		float fVar12;
		Wardraft_Network_Items_NetReader_o WStack_80;

		__this_00 = this.director;
		__this_00._HasGrant_k__BackingField = false;
		__this_00.spawnRequestId = __this_00.spawnRequestId + 1;
		method_00 = Wardraft_Match_MatchDirector_TypeInfo;
		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			method_00 = func_0x02600b6c();
		}
		fVar12 = Wardraft_Match_MatchDirector.get_Clock(method_00);
		__this_00.requestedAt = fVar12;
		if (__this_00.w == null) {
		LAB_027ebe28:
			ThrowNullReferenceException();
		}
		Wardraft_Network_Items_NetWriter.Clear(__this_00.w);
		if (__this_00.w == null) goto LAB_027ebe28;
		Wardraft_Network_Items_NetWriter.Int(__this_00.w,__this_00.spawnRequestId);
		if (__this_00.w == null) goto LAB_027ebe28;
		data = Wardraft_Network_Items_NetWriter.ToArray(__this_00.w);
		iVar3 = __this_00.deputyActor;
		if (((iVar3 != 0) && (bVar1 = Wardraft_Match_MatchNet.get_Online(), bVar1)) && (bVar1 = Wardraft_Match_MatchNet.get_IsAuthority(), !bVar1)) {
			iVar2 = Wardraft_Match_MatchNet.get_LocalActor();
			if (iVar3 == iVar2) {
				iVar3 = Wardraft_Match_MatchNet.get_LocalActor();
				method_02 = data;
				WStack_80.data = 0x0;
				WStack_80.position = 0;
				WStack_80.failed = false;
				WStack_80._13_3_ = 0;
				Wardraft_Network_Items_NetReader.ctor(&WStack_80,data);
				iVar2 = Wardraft_Network_Items_NetReader.Int(&WStack_80);
				if ((WStack_80.failed == false) && ((bVar1 = Wardraft_Match_MatchNet.get_IsAuthority(), bVar1 || (bVar1 = Wardraft_Match_MatchDirector.get_IsDeputy(__this_00,method_01), bVar1)))) {
					Wardraft_Match_MatchDirector.GrantSpawn(__this_00,iVar3,iVar2,method_02);
				}
				return;
			}
			pWVar11 = Wardraft_Match_MatchNet.Transport;
			if (pWVar11 != null) {
				lVar7 = *(long *)pWVar11;
				uVar8 = (ulong)*(ushort *)(lVar7 + 0x12e);
				if (uVar8 != 0) {
					piVar9 = (int *)(*(long *)(lVar7 + 0xb0) + 8);
					do {
						if (*(Wardraft_Match_IMatchTransport_c **)(piVar9 + -2) == Wardraft_Match_IMatchTransport_TypeInfo) {
							puVar5 = (undefined8 *)(lVar7 + (long)(*piVar9 + 4) * 0x10 + 0x138);
							goto LAB_027ebf54;
						}
						uVar8 = uVar8 - 1;
						piVar9 = piVar9 + 4;
					} while (uVar8 != 0);
				}
				puVar5 = (undefined8 *)func_0x025e35b8(pWVar11,Wardraft_Match_IMatchTransport_TypeInfo,4);
		LAB_027ebf54:
				uVar8 = (*(code *)*puVar5)(pWVar11,iVar3,puVar5[1]);
				if ((uVar8 & 1) != 0) goto Wardraft_Match_MatchNet__Send;
			}
		}
		pMVar4 = 0xb8;
		bVar1 = Wardraft_Match_MatchNet.get_IsAuthority(pMVar4);
		if (bVar1) {
			pSVar10 = Wardraft_Match_MatchNet.Receiver;
			if (pSVar10 == null) {
				return;
			}
			iVar3 = Wardraft_Match_MatchNet.get_LocalActor(0x1);
			(**(code **)(pSVar10 + 0x18)) (*(undefined8 *)(pSVar10 + 0x40),iVar3,0xb8,data,*(undefined8 *)(pSVar10 + 0x28));
			return;
		}
		pWVar11 = Wardraft_Match_MatchNet.Transport;
		lVar7 = *(long *)pWVar11;
		uVar8 = (ulong)*(ushort *)(lVar7 + 0x12e);
		if (uVar8 != 0) {
			piVar9 = (int *)(*(long *)(lVar7 + 0xb0) + 8);
			do {
				if (*(Wardraft_Match_IMatchTransport_c **)(piVar9 + -2) == Wardraft_Match_IMatchTransport_TypeInfo) {
					puVar5 = (undefined8 *)(lVar7 + (long)(*piVar9 + 2) * 0x10 + 0x138);
					goto LAB_027fd9bc;
				}
				uVar8 = uVar8 - 1;
				piVar9 = piVar9 + 4;
			} while (uVar8 != 0);
		}
		puVar5 = (undefined8 *)func_0x025e35b8(pWVar11,Wardraft_Match_IMatchTransport_TypeInfo,2);
		LAB_027fd9bc:
		iVar3 = (*(code *)*puVar5)(pWVar11,puVar5[1]);
		Wardraft_Match_MatchNet__Send:
		pMVar4 = 0xb8;
		bVar1 = Wardraft_Match_MatchNet.get_Online(pMVar4);
		if (!bVar1) {
			return;
		}
		pWVar6 = Wardraft_Match_MatchNet_TypeInfo.static_fields;
		iVar2 = pWVar6._Sent_k__BackingField;
		if (cRam0000000005e099bf == '\0') {
			func_0x02600a0c(&Wardraft_Match_MatchNet_TypeInfo);
			cRam0000000005e099bf = '\x01';
			pWVar6 = Wardraft_Match_MatchNet_TypeInfo.static_fields;
		}
		pWVar11 = pWVar6.Transport;
		pWVar6._Sent_k__BackingField = iVar2 + 1;
		lVar7 = *(long *)pWVar11;
		uVar8 = (ulong)*(ushort *)(lVar7 + 0x12e);
		if (uVar8 != 0) {
			piVar9 = (int *)(*(long *)(lVar7 + 0xb0) + 8);
			do {
				if (*(Wardraft_Match_IMatchTransport_c **)(piVar9 + -2) == Wardraft_Match_IMatchTransport_TypeInfo) {
					puVar5 = (undefined8 *)(lVar7 + (long)(*piVar9 + 6) * 0x10 + 0x138);
					goto LAB_027fd890;
				}
				uVar8 = uVar8 - 1;
				piVar9 = piVar9 + 4;
			} while (uVar8 != 0);
		}
		puVar5 = (undefined8 *)func_0x025e35b8(pWVar11,Wardraft_Match_IMatchTransport_TypeInfo,6);
		LAB_027fd890:
		(*(code *)*puVar5)(pWVar11,0xb8,data,iVar3,puVar5[1]);
		return;
	}

	[CompilerGenerated]
	private bool <Install>b__32_3()
	{
		if (this.director != null) {
			return this.director._HasGrant_k__BackingField;
		}
		ThrowNullReferenceException();
	}

	[CompilerGenerated]
	private bool <Install>b__32_4()
	{
		bool bVar1;
		int iVar2;
		Wardraft_Match_MatchDirector_o *__this_00;
		Wardraft_CargoPlane_Destinations_c *method_00;

		if (this.where == 2) {
			if (this.director == null) {
		LAB_027fbb0c:
				ThrowNullReferenceException();
			}
			bVar1 = Wardraft_Match_MatchDirector.get_Running(this.director);
			if (bVar1) {
				__this_00 = this.director;
				if (__this_00 == null) goto LAB_027fbb0c;
				if (__this_00._Phase_k__BackingField == 2) {
					bVar1 = Wardraft_Match_MatchDirector.get_LocalInMatch(__this_00);
					if (bVar1) {
						return true;
					}
					if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					method_00 = Wardraft_CargoPlane_Destinations_TypeInfo;
					if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
						method_00 = func_0x02600b6c();
					}
					iVar2 = Wardraft_CargoPlane_Destinations.get_Current(method_00);
					return iVar2 == 4;
				}
			}
		}
		return false;
	}

	[CompilerGenerated]
	private bool <Install>b__32_5()
	{
		bool bVar1;

		if (this.where == 2) {
			bVar1 = this.director._Phase_k__BackingField != 2;
		}
		else {
			bVar1 = true;
		}
		return bVar1;
	}

	[CompilerGenerated]
	private bool <Install>b__32_6()
	{
		byte bVar1;
		bool bVar2;

		if (this.director != null) {
			bVar2 = Wardraft_Match_MatchDirector.get_Running(this.director);
			if (bVar2) {
				if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = Wardraft_Match_MatchDirector.get_IsDeathmatch();
				if (this.director == null) goto LAB_027f7764;
				bVar1 = this.director._Phase_k__BackingField;
				if (bVar2) {
					return bVar1 == 4;
				}
				if (bVar1 < 5) {
					return (bool)((byte)(0x13 >> (ulong)(bVar1 & 0x1f)) & 1);
				}
			}
			return false;
		}
		LAB_027f7764:
		ThrowNullReferenceException();
	}

	[CompilerGenerated]
	private bool <Install>b__32_7()
	{
		bool bVar1;
		MethodInfo *extraout_x1;
		float fVar2;

		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Match_MatchDirector_TypeInfo,method);
		}
		bVar1 = Wardraft_Match_MatchDirector.get_ModeActive();
		if (bVar1) {
			if ((this.where == 2) && (this.spawning == false)) {
				fVar2 = UnityEngine_Time.get_unscaledTime();
				bVar1 = fVar2 < this.boundsGraceUntil;
			}
			else {
				bVar1 = true;
			}
		}
		else {
			bVar1 = false;
		}
		return bVar1;
	}

	[CompilerGenerated]
	private void <PrepareMap>b__64_2()
	{
		uint uVar1;
		MethodInfo *pMVar2;
		Il2CppObject *__this_00;
		bool bVar3;
		UnityEngine_Object_o *x;
		System_Collections_Generic_Dictionary_ValueCollection_TKey__TValue__o *__this_01;
		System_Collections_Generic_List_object__o *__this_02;
		MethodInfo *method_00;
		System_Object_array *pSVar4;
		System_Collections_Generic_Dictionary_ValueCollection_Enumerator_TKey__TValue__o SStack_78;
		System_Collections_Generic_Dictionary_ValueCollection_Enumerator_TKey__TValue__o aSStack_60 [2];

		x =  UnityEngine_Component.GetComponent<object>(this, Method_UnityEngine_Component_GetComponent<SupplyDrops>__);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar3 = UnityEngine_Object.op_Inequality(x,null);
		if (!bVar3) {
			return;
		}
		aSStack_60[0]._dictionary = 0x0;
		aSStack_60[0]._index = 0;
		aSStack_60[0]._version = 0;
		aSStack_60[0]._currentValue = 0x0;
		if ((x[2].klass != null) && (__this_01 = System_Collections_Generic_Dictionary<int,_object>.get_Values(x[2].klass,  Method_System_Collections_Generic_Dictionary<int,_DropView>_get_Values__), __this_01 != null)) {
			System_Collections_Generic_Dictionary_ValueCollection<int,_object>.GetEnumerator(&SStack_78,__this_01,  Method_System_Collections_Generic_Dictionary_ValueCollection<int,_DropView>_GetEnumerator__);
			aSStack_60[0]._index = SStack_78._index;
			aSStack_60[0]._version = SStack_78._version;
			aSStack_60[0]._dictionary = SStack_78._dictionary;
			aSStack_60[0]._currentValue = SStack_78._currentValue;
			while( true ) {
				bVar3 = System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_object>.MoveNext(aSStack_60,  Method_System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_DropView>_MoveNext__);
				__this_00 = aSStack_60[0]._currentValue;
				if (!bVar3) break;
				*(Wardraft_Match_DropRecord_o **)((long)aSStack_60[0]._currentValue + 0x10) = 0x0;
				func_0x026009b8((Wardraft_Match_DropRecord_o **)((long)aSStack_60[0]._currentValue + 0x10),0);
				Wardraft_Match_DropView.Hide(__this_00,method_00);
				pMVar2 = Method_System_Collections_Generic_List<DropView>_Add__;
				__this_02 = x[1].m_CachedPtr;
				pSVar4 = __this_02._items;
				__this_02._version = __this_02._version + 1;
				uVar1 = __this_02._size;
				if (uVar1 < (uint)pSVar4.Length) {
					__this_02._size = uVar1 + 1;
					pSVar4[(int)uVar1] = __this_00;
					func_0x026009b8(pSVar4.m_Items + (int)uVar1,__this_00);
				}
				else {
					System_Collections_Generic_List<object>.AddWithResize(__this_02,__this_00, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
				}
			}
			System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_object>.Dispose(aSStack_60,  Method_System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_DropView>_Dispose__);
			if (x[2].klass != null) {
				System_Collections_Generic_Dictionary<int,_object>.Clear(x[2].klass,  Method_System_Collections_Generic_Dictionary<int,_DropView>_Clear__);
				return;
			}
		}
		ThrowNullReferenceException();
	}
}

