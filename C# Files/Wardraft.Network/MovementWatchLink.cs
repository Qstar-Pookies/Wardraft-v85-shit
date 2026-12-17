// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class MovementWatchLink.<>c // TypeDefIndex: 442
{
	// Fields
	public static readonly MovementWatchLink.<>c <>9; // 0x0
	public static Func<string> <>9__0_0; // 0x8
	public static Func<int> <>9__0_1; // 0x10
	public static Func<int> <>9__0_2; // 0x18
	public static Func<bool> <>9__0_3; // 0x20
	public static Action<List<WatchedPlayer>> <>9__0_4; // 0x28

	// Methods

	private static void .cctor()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Network_MovementWatchLink___c_o *this;
		Wardraft_Network_MovementWatchLink___c_StaticFields *pWVar4;

		this =  func_0x02600c80(Wardraft_Network_MovementWatchLink_<>c_TypeInfo);
		System_Object.ctor(this);
		Wardraft_Network_MovementWatchLink_<>c.__9 = this;
		pWVar4 = Wardraft_Network_MovementWatchLink_<>c_TypeInfo.static_fields;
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

	internal string <Install>b__0_0()
	{
		bool bVar1;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		longlong *plVar2;
		System_Action_NetworkRunner__o *pSVar3;
		Wardraft_Network_FusionSession_o *__this_00;
		Fusion_NetworkRunner_o *x;

		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Network_FusionSession_TypeInfo,method);
			method = extraout_x1_00;
		}
		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Network_FusionSession_TypeInfo,method);
			method = extraout_x1_02;
		}
		__this_00 = Wardraft_Network_FusionSession._Main_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(__this_00,null);
		if (bVar1) {
			bVar1 = Wardraft_Network_FusionSession.get_InOnlineSession(__this_00);
			if (bVar1) {
				x = __this_00._Runner_k__BackingField;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Inequality(x,null);
				if (bVar1) {
					pSVar3 = __this_00._Runner_k__BackingField[1]._onGameStartAction;
					plVar2 = (longlong *)&"";
					if ((pSVar3 != null) && ((char)pSVar3.delegate_trampoline != '\0')) {
						plVar2 = &pSVar3.method_ptr;
					}
				}
				else {
					plVar2 = (longlong *)&"";
				}
				return *plVar2;
			}
		}
		return "";
	}

	internal int <Install>b__0_1()
	{
		bool bVar1;
		int iVar2;
		int iVar3;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		Wardraft_Network_FusionSession_o *__this_00;
		Fusion_NetworkRunner_o *x;

		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Network_FusionSession_TypeInfo,method);
			method = extraout_x1_00;
		}
		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Network_FusionSession_TypeInfo,method);
			method = extraout_x1_02;
		}
		__this_00 = Wardraft_Network_FusionSession._Main_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(__this_00,null);
		if (bVar1) {
			if (__this_00 != null) {
				x = __this_00._Runner_k__BackingField;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Inequality(x,null);
				if (!bVar1) {
					return 0;
				}
				if (__this_00._Runner_k__BackingField != null) {
					iVar2 = UnityEngine_Object.GetInstanceID(__this_00._Runner_k__BackingField);
					iVar3 = Wardraft_Network_FusionSession.get_LocalActor(__this_00);
					return iVar3 + iVar2 * 0x18d;
				}
			}
			ThrowNullReferenceException();
		}
		return 0;
	}

	internal int <Install>b__0_2()
	{
		bool bVar1;
		Fusion_PlayerRef_o key;
		System_Nullable_int__o SVar2;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		Wardraft_Network_FusionSession_o *__this_00;
		Fusion_NetworkRunner_o *pFVar3;
		Fusion_PlayerRef_o FStack_28;
		int iStack_24;

		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Network_FusionSession_TypeInfo,method);
			method = extraout_x1_00;
		}
		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Network_FusionSession_TypeInfo,method);
			method = extraout_x1_02;
		}
		__this_00 = Wardraft_Network_FusionSession._Main_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(__this_00,null);
		if (!bVar1) {
			return 0;
		}
		bVar1 = Wardraft_Network_FusionSession.get_InOnlineSession(__this_00);
		if (!bVar1) {
			return 0;
		}
		pFVar3 = __this_00._Runner_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(pFVar3,null);
		if (bVar1) {
			return 0;
		}
		if (__this_00._Runner_k__BackingField == null) {
		LAB_027452e8:
			ThrowNullReferenceException();
		}
		bVar1 = Fusion_NetworkRunner.get_IsRunning(__this_00._Runner_k__BackingField);
		if (!bVar1) {
			return 0;
		}
		if (__this_00._Runner_k__BackingField == null) goto LAB_027452e8;
		bVar1 = Fusion_NetworkRunner.get_IsSinglePlayer(__this_00._Runner_k__BackingField);
		if (bVar1) {
			pFVar3 = __this_00._Runner_k__BackingField;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(pFVar3,null);
			if (!bVar1) {
				return 0;
			}
			if (__this_00._Runner_k__BackingField == null) {
		LAB_02745390:
				ThrowNullReferenceException();
			}
			bVar1 = Fusion_NetworkRunner.get_IsRunning(__this_00._Runner_k__BackingField);
			if (!bVar1) {
				return 0;
			}
			if (__this_00._Runner_k__BackingField == null) goto LAB_02745390;
			key = Fusion_NetworkRunner.get_LocalPlayer(__this_00._Runner_k__BackingField);
		}
		else {
			if (__this_00._Runner_k__BackingField == null) goto LAB_027452e8;
			key = Fusion_NetworkRunner.GetMasterClient(__this_00._Runner_k__BackingField);
		}
		FStack_28.Raw = key.Raw;
		iStack_24 = 0;
		if ((Fusion_PlayerRef_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if (key.Raw == 0) {
			return 0;
		}
		if ((Fusion_PlayerRef_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if (key.Raw < 1) {
			return 0;
		}
		if (__this_00.actors == null) goto LAB_0274d294;
		bVar1 = System_Collections_Generic_Dictionary<PlayerRef,_int>.TryGetValue(__this_00.actors,key,&iStack_24,  Method_System_Collections_Generic_Dictionary<PlayerRef,_int>_TryGetValue__);
		if (bVar1) {
			return iStack_24;
		}
		pFVar3 = __this_00._Runner_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pFVar3,null);
		if (bVar1) {
			if (__this_00._Runner_k__BackingField == null) goto LAB_0274d294;
			bVar1 = Fusion_NetworkRunner.get_IsSinglePlayer(__this_00._Runner_k__BackingField);
			if (bVar1) goto LAB_0274d1ac;
			if (__this_00._Runner_k__BackingField == null) goto LAB_0274d294;
			SVar2 = Fusion_NetworkRunner.GetPlayerActorId(__this_00._Runner_k__BackingField,FStack_28);
			iStack_24 = SVar2.value;
			if (iStack_24 < 1) {
				return 0;
			}
		}
		else {
		LAB_0274d1ac:
			iStack_24 = 0;
			if ((Fusion_PlayerRef_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iStack_24 = Fusion_PlayerRef.get_PlayerId(&FStack_28);
			if (iStack_24 < 2) {
				iStack_24 = 1;
			}
		}
		pFVar3 = __this_00._Runner_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pFVar3,null);
		if (!bVar1) {
			return iStack_24;
		}
		if (__this_00._Runner_k__BackingField != null) {
			bVar1 = Fusion_NetworkRunner.IsPlayerValid(__this_00._Runner_k__BackingField,FStack_28);
			if (!bVar1) {
				return iStack_24;
			}
			if (__this_00.departedRefs != null) {
				bVar1 = System_Collections_Generic_HashSet<PlayerRef>.Contains(__this_00.departedRefs,FStack_28,  Method_System_Collections_Generic_HashSet<PlayerRef>_Contains__);
				if (bVar1) {
					return iStack_24;
				}
				if (__this_00.actors != null) {
					System_Collections_Generic_Dictionary<PlayerRef,_int>.set_Item(__this_00.actors,FStack_28,iStack_24,  Method_System_Collections_Generic_Dictionary<PlayerRef,_int>_set_Item__);
					return iStack_24;
				}
			}
		}
		LAB_0274d294:
		ThrowNullReferenceException();
	}

	internal bool <Install>b__0_3()
	{
		bool bVar1;
		Fusion_NetworkRunner_o *pFVar2;
		ulong uVar3;
		long lVar4;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		Wardraft_Network_FusionSession_o *__this_00;

		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Network_FusionSession_TypeInfo,method);
			method = extraout_x1_00;
		}
		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Network_FusionSession_TypeInfo,method);
			method = extraout_x1_02;
		}
		__this_00 = Wardraft_Network_FusionSession._Main_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(__this_00,null);
		if (!bVar1) {
			return false;
		}
		if (__this_00 != null) {
			bVar1 = Wardraft_Network_FusionSession.get_InOnlineSession(__this_00);
			if (!bVar1) {
				return false;
			}
			pFVar2 = __this_00._Runner_k__BackingField;
			if (pFVar2 != null) {
				if (((*(int *)&pFVar2[1]._remoteDestroyQueue != 2) || (uVar3 = FUN_02d879ec(pFVar2,0), (uVar3 & 1) == 0)) || (lVar4 = *(long *)&pFVar2[1]._sceneInfoInitial, lVar4 == 0)) {
					return false;
				}
				uVar3 = FUN_02d3c074(lVar4,0);
				if ((uVar3 & 1) == 0) {
					return false;
				}
				if (((*(long *)(lVar4 + 0x38) != 0) && (lVar4 = *(long *)(*(long *)(lVar4 + 0x38) + 0x38), lVar4 != 0)) && (lVar4 = *(long *)(lVar4 + 0xf8), lVar4 != 0)) {
					if (*(long *)(lVar4 + 0x10) == 0) {
						return false;
					}
					return *(int *)(lVar4 + 0x18) == *(int *)(*(long *)(lVar4 + 0x10) + 0x48);
				}
				ThrowNullReferenceException();
			}
		}
		ThrowNullReferenceException();
	}

	internal void <Install>b__0_4(List<WatchedPlayer> list)
	{
		ushort uVar1;
		uint uVar2;
		bool bVar3;
		int iVar4;
		Wardraft_Network_NetworkedPlayer_c *method_00;
		System_Collections_Generic_IEnumerable_NetworkedPlayer__o *pSVar5;
		VirtualInvokeData *pVVar6;
		long *plVar7;
		undefined8 *puVar8;
		Wardraft_Network_NetworkedPlayer_o *__this_00;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *pMVar9;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *method_03;
		System_Collections_Generic_IEnumerable_NetworkedPlayer__c *pSVar10;
		long lVar11;
		Wardraft_Player_WatchedPlayer_array *pWVar12;
		ulong uVar13;
		int *piVar14;
		MethodInfo_35D1EF0 *method_04;
		Fusion_NetworkObject_o *pFVar15;
		UnityEngine_Transform_o *pUVar16;
		Fusion_NetworkRunner_o *exists;
		float fVar17;
		float fVar18;
		float fVar19;
		UnityEngine_Vector3_o UVar20;
		undefined1 auVar21 [16];
		UnityEngine_Quaternion_o UVar22;
		undefined1 auStack_1e0 [96];
		undefined8 uStack_180;
		undefined8 uStack_178;
		undefined8 uStack_170;
		undefined8 uStack_168;
		undefined8 uStack_160;
		undefined8 uStack_158;
		undefined8 uStack_150;
		undefined8 uStack_148;
		System_String_o *pSStack_140;
		System_String_o *pSStack_138;
		System_String_o *pSStack_130;
		UnityEngine_Transform_o *pUStack_128;
		undefined1 auStack_120 [96];
		Wardraft_Player_WatchedPlayer_o WStack_c0;

		pSStack_138 = 0x0;
		pSStack_140 = 0x0;
		pUStack_128 = 0x0;
		pSStack_130 = 0x0;
		uStack_158 = 0;
		uStack_160 = 0;
		uStack_148 = 0;
		uStack_150 = 0;
		uStack_178 = 0;
		uStack_180 = 0;
		uStack_168 = 0;
		uStack_170 = 0;
		method_00 = Wardraft_Network_NetworkedPlayer_TypeInfo;
		if ((Wardraft_Network_NetworkedPlayer_TypeInfo._2).cctor_finished == 0) {
			method_00 = func_0x02600b6c();
		}
		pSVar5 = Wardraft_Network_NetworkedPlayer.get_All(method_00);
		pSVar10 = pSVar5.klass;
		uVar1._0_1_ = (pSVar10._2).rank;
		uVar1._1_1_ = (pSVar10._2).minimumAlignment;
		uVar13 = (ulong)uVar1;
		if (uVar13 != 0) {
			piVar14 = &((pSVar10._1).interfaceOffsets).offset;
			do {
				if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar14 + -2)).interfaceType == System_Collections_Generic_IEnumerable<NetworkedPlayer>_TypeInfo) {
					pVVar6 = pSVar10.vtable + *piVar14;
					goto LAB_0277c5f4;
				}
				uVar13 = uVar13 - 1;
				piVar14 = piVar14 + 4;
			} while (uVar13 != 0);
		}
		pVVar6 = (VirtualInvokeData *) func_0x025e35b8(pSVar5,System_Collections_Generic_IEnumerable<NetworkedPlayer>_TypeInfo,0);
		LAB_0277c5f4:
		plVar7 = (long *)(*pVVar6.methodPtr)(pSVar5,pVVar6.method);
		do {
			lVar11 = *plVar7;
			uVar13 = (ulong)*(ushort *)(lVar11 + 0x12e);
			if (uVar13 != 0) {
				piVar14 = (int *)(*(long *)(lVar11 + 0xb0) + 8);
				do {
					if (*(System_Collections_IEnumerator_c **)(piVar14 + -2) == System_Collections_IEnumerator_TypeInfo) {
						puVar8 = (undefined8 *)(lVar11 + (long)*piVar14 * 0x10 + 0x138);
						goto LAB_0277c690;
					}
					uVar13 = uVar13 - 1;
					piVar14 = piVar14 + 4;
				} while (uVar13 != 0);
			}
			puVar8 = (undefined8 *)func_0x025e35b8(plVar7,System_Collections_IEnumerator_TypeInfo,0);
		LAB_0277c690:
			uVar13 = (*(code *)*puVar8)(plVar7,puVar8[1]);
			if ((uVar13 & 1) == 0) {
				if (plVar7 == (long *)0x0) {
					return;
				}
				lVar11 = *plVar7;
				uVar13 = (ulong)*(ushort *)(lVar11 + 0x12e);
				if (uVar13 == 0) goto LAB_0277ca54;
				piVar14 = (int *)(*(long *)(lVar11 + 0xb0) + 8);
				break;
			}
			lVar11 = *plVar7;
			uVar13 = (ulong)*(ushort *)(lVar11 + 0x12e);
			if (uVar13 != 0) {
				piVar14 = (int *)(*(long *)(lVar11 + 0xb0) + 8);
				do {
					if (*(System_Collections_Generic_IEnumerator_NetworkedPlayer__c **)(piVar14 + -2) == System_Collections_Generic_IEnumerator<NetworkedPlayer>_TypeInfo) {
						puVar8 = (undefined8 *)(lVar11 + (long)*piVar14 * 0x10 + 0x138);
						goto LAB_0277c6ec;
					}
					uVar13 = uVar13 - 1;
					piVar14 = piVar14 + 4;
				} while (uVar13 != 0);
			}
			puVar8 = (undefined8 *) func_0x025e35b8(plVar7,System_Collections_Generic_IEnumerator<NetworkedPlayer>_TypeInfo,0);
		LAB_0277c6ec:
			__this_00 = (*(code *)*puVar8)(plVar7,puVar8[1]);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = UnityEngine_Object.op_Equality(__this_00,null);
			if (!bVar3) {
				pFVar15 = __this_00._object;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar3 = UnityEngine_Object.op_Equality(pFVar15,null);
				if (!bVar3) {
					pFVar15 = __this_00._object;
					exists = pFVar15._runner;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar3 = UnityEngine_Object.op_Implicit(exists);
					if (bVar3) {
						auVar21 = func_0x026bdfb8(pFVar15._runner,pFVar15,0);
						if ((((auVar21._0_8_ & 1) != 0) && (bVar3 = Wardraft_Network_NetworkedPlayer.get_IsLocal(__this_00,auVar21._8_8_), !bVar3)) && (0 < *(int *)&__this_00.writtenPf)) {
							pUVar16 = __this_00.Head;
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar3 = UnityEngine_Object.op_Equality(pUVar16,null);
							if (!bVar3) {
								pSStack_138 = 0x0;
								pSStack_140 = 0x0;
								pUStack_128 = 0x0;
								pSStack_130 = 0x0;
								uStack_158 = 0;
								uStack_160 = 0;
								uStack_148 = 0;
								uStack_150 = 0;
								uStack_178 = 0;
								uStack_168 = 0;
								uStack_170 = 0;
								uStack_180 = (ulong)*(uint *)&__this_00.writtenPf;
								iVar4 = UnityEngine_Object.GetInstanceID(__this_00);
								uStack_180 = CONCAT44(iVar4,(undefined4)uStack_180);
								UVar20 = UnityEngine_Transform.get_position(__this_00.Head);
								uStack_178 = UVar20._0_8_;
								uStack_170 = CONCAT44(uStack_170._4_4_,UVar20.z);
								UVar22 = UnityEngine_Transform.get_rotation(__this_00.Head);
								uStack_158 = CONCAT44(UVar22.x,(undefined4)uStack_158);
								uStack_150 = UVar22._4_8_;
								uStack_148 = CONCAT44(uStack_148._4_4_,UVar22.w);
								pUVar16 = __this_00.LeftHand;
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar3 = UnityEngine_Object.op_Inequality(pUVar16,null);
								if (bVar3) {
									UVar20 = UnityEngine_Transform.get_position(__this_00.LeftHand);
									fVar19 = UVar20.z;
									fVar18 = UVar20.y;
									fVar17 = UVar20.x;
								}
								else {
									UVar20 = UnityEngine_Transform.get_position(__this_00.Head);
									fVar19 = UVar20.z;
									fVar18 = UVar20.y;
									fVar17 = UVar20.x;
								}
								uStack_170 = CONCAT44(fVar17,(undefined4)uStack_170);
								uStack_168 = CONCAT44(fVar19,fVar18);
								pUVar16 = __this_00.RightHand;
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar3 = UnityEngine_Object.op_Inequality(pUVar16,null);
								if (bVar3) {
									UVar20 = UnityEngine_Transform.get_position(__this_00.RightHand);
									fVar19 = UVar20.z;
									fVar18 = UVar20.y;
									fVar17 = UVar20.x;
									pMVar9 = extraout_x1;
								}
								else {
									UVar20 = UnityEngine_Transform.get_position(__this_00.Head);
									fVar19 = UVar20.z;
									fVar18 = UVar20.y;
									fVar17 = UVar20.x;
									pMVar9 = extraout_x1_00;
								}
								uStack_160 = CONCAT44(fVar18,fVar17);
								uStack_158 = CONCAT44(uStack_158._4_4_,fVar19);
								iVar4 = Wardraft_Network_NetworkedPlayer.get_HeadTeleportKey(__this_00,pMVar9);
								uStack_148 = CONCAT44(iVar4,(undefined4)uStack_148);
								pSStack_140 = Wardraft_Network_NetworkedPlayer.get_PhotonUserId(__this_00,method_01);
								func_0x026009b8(&pSStack_140);
								pSStack_138 = Wardraft_Network_NetworkedPlayer.get_PlayFabId(__this_00,method_02);
								func_0x026009b8(&pSStack_138);
								pSStack_130 = Wardraft_Network_NetworkedPlayer.get_NickName(__this_00,method_03);
								func_0x026009b8(&pSStack_130);
								pUVar16 = UnityEngine_Component.get_transform(__this_00);
								pUStack_128 = UnityEngine_Transform.get_root(pUVar16);
								func_0x026009b8(&pUStack_128);
								func_0x05699ae0(auStack_1e0,&uStack_180,0x60);
								pMVar9 = Method_System_Collections_Generic_List<WatchedPlayer>_Add__;
								func_0x05699ae0(auStack_120,auStack_1e0,0x60);
								pWVar12 = list._items;
								list._version = list._version + 1;
								uVar2 = list._size;
								if (uVar2 < (uint)pWVar12.Length) {
									list._size = uVar2 + 1;
									func_0x05699ae0(pWVar12.m_Items + (int)uVar2,auStack_120,0x60);
									func_0x026009b8(&pWVar12[(int)uVar2].photonUserId,0);
								}
								else {
									method_04 = *(MethodInfo_35D1EF0 **) (*(long *)(*(long *)(pMVar9 + 0x20) + 0xc0) + 0x70);
									func_0x05699ae0(&WStack_c0,auStack_120,0x60);
									System_Collections_Generic_List<WatchedPlayer>.AddWithResize(list,&WStack_c0,method_04);
								}
							}
						}
					}
				}
			}
		} while( true );
		while( true ) {
			uVar13 = uVar13 - 1;
			piVar14 = piVar14 + 4;
			if (uVar13 == 0) break;
			if (*(System_IDisposable_c **)(piVar14 + -2) == System_IDisposable_TypeInfo) {
				puVar8 = (undefined8 *)(lVar11 + (long)*piVar14 * 0x10 + 0x138);
				goto LAB_0277ca70;
			}
		}
		LAB_0277ca54:
		puVar8 = (undefined8 *)func_0x025e35b8(plVar7,System_IDisposable_TypeInfo,0);
		LAB_0277ca70:
		(*(code *)*puVar8)(plVar7,puVar8[1]);
		return;
	}
}

// Namespace: Wardraft.Network
internal static class MovementWatchLink // TypeDefIndex: 443
{
	// Methods

	[RuntimeInitializeOnLoadMethod(1)]
	private static void Install()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		System_Func_string__o **ppSVar4;
		System_Func_int__o **ppSVar5;
		System_Func_bool__o **ppSVar6;
		System_Action_object__o *this;
		System_Func_string__o *pSVar7;
		System_Func_int__o *pSVar8;
		System_Func_bool__o *pSVar9;
		System_Action_List_WatchedPlayer___o *pSVar10;
		Wardraft_Network_MovementWatchLink___c_o *pWVar11;

		if ((Wardraft_Network_MovementWatchLink_<>c_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar7 = Wardraft_Network_MovementWatchLink_<>c.__9__0_0;
		if (pSVar7 == null) {
			if ((Wardraft_Network_MovementWatchLink_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar11 = Wardraft_Network_MovementWatchLink_<>c.__9;
			pSVar7 = func_0x02600c80(System_Func<string>_TypeInfo);
			System_Func<object>.ctor(pSVar7,pWVar11, (longlong)Method_Wardraft_Network_MovementWatchLink_<>c_<Install>b__0_0__, 0x0);
			ppSVar4 = &Wardraft_Network_MovementWatchLink_<>c.__9__0_0;
			*ppSVar4 = pSVar7;
		}
		else {
			Wardraft_Player_MovementWatchHooks.SessionName = pSVar7;
			func_0x026009b8(Wardraft_Player_MovementWatchHooks_TypeInfo.static_fields,pSVar7);
			if ((Wardraft_Network_MovementWatchLink_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar8 = Wardraft_Network_MovementWatchLink_<>c.__9__0_1;
			if (pSVar8 == null) {
				if ((Wardraft_Network_MovementWatchLink_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar11 = Wardraft_Network_MovementWatchLink_<>c.__9;
				pSVar8 = func_0x02600c80(System_Func<int>_TypeInfo);
				System_Func<int>.ctor(pSVar8,pWVar11, (longlong)Method_Wardraft_Network_MovementWatchLink_<>c_<Install>b__0_1__, 0x0);
				ppSVar4 = (System_Func_string__o **) &Wardraft_Network_MovementWatchLink_<>c.__9__0_1;
				*ppSVar4 = pSVar8;
			}
			else {
				ppSVar5 = &Wardraft_Player_MovementWatchHooks.SessionStamp;
				*ppSVar5 = pSVar8;
				func_0x026009b8(ppSVar5,pSVar8);
				if ((Wardraft_Network_MovementWatchLink_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar8 = Wardraft_Network_MovementWatchLink_<>c.__9__0_2;
				if (pSVar8 == null) {
					if ((Wardraft_Network_MovementWatchLink_<>c_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pWVar11 = Wardraft_Network_MovementWatchLink_<>c.__9;
					pSVar8 = func_0x02600c80(System_Func<int>_TypeInfo);
					System_Func<int>.ctor(pSVar8,pWVar11, (longlong)Method_Wardraft_Network_MovementWatchLink_<>c_<Install>b__0_2__, 0x0);
					ppSVar4 = (System_Func_string__o **) &Wardraft_Network_MovementWatchLink_<>c.__9__0_2;
					*ppSVar4 = pSVar8;
				}
				else {
					ppSVar5 = &Wardraft_Player_MovementWatchHooks.HostActor;
					*ppSVar5 = pSVar8;
					func_0x026009b8(ppSVar5,pSVar8);
					if ((Wardraft_Network_MovementWatchLink_<>c_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar9 = Wardraft_Network_MovementWatchLink_<>c.__9__0_3;
					if (pSVar9 == null) {
						if ((Wardraft_Network_MovementWatchLink_<>c_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pWVar11 = Wardraft_Network_MovementWatchLink_<>c.__9;
						pSVar9 = func_0x02600c80(System_Func<bool>_TypeInfo);
						System_Func<bool>.ctor(pSVar9,pWVar11, (longlong)Method_Wardraft_Network_MovementWatchLink_<>c_<Install>b__0_3__, 0x0);
						ppSVar4 = (System_Func_string__o **) &Wardraft_Network_MovementWatchLink_<>c.__9__0_3;
						*ppSVar4 = pSVar9;
					}
					else {
						ppSVar6 = &Wardraft_Player_MovementWatchHooks.LocalIsHost;
						*ppSVar6 = pSVar9;
						func_0x026009b8(ppSVar6,pSVar9);
						if ((Wardraft_Network_MovementWatchLink_<>c_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pSVar10 = Wardraft_Network_MovementWatchLink_<>c.__9__0_4;
						if (pSVar10 == null) {
							if ((Wardraft_Network_MovementWatchLink_<>c_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pWVar11 = Wardraft_Network_MovementWatchLink_<>c.__9;
							this =  func_0x02600c80(System_Action<List<WatchedPlayer>>_TypeInfo);
							System_Action<object>.ctor(this,pWVar11, (longlong)Method_Wardraft_Network_MovementWatchLink_<>c_<Install>b__0_4__, 0x0);
							ppSVar4 = (System_Func_string__o **) &Wardraft_Network_MovementWatchLink_<>c.__9__0_4;
							*ppSVar4 = this;
						}
						else {
							ppSVar4 = (System_Func_string__o **) &Wardraft_Player_MovementWatchHooks.CollectRemotes;
							*ppSVar4 = pSVar10;
						}
					}
				}
			}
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
}

