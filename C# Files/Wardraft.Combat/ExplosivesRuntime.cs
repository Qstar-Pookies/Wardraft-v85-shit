// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Combat
[DefaultExecutionOrder(-40)]
public class ExplosivesRuntime : MonoBehaviour // TypeDefIndex: 1666
{
	// Fields
	private static ExplosivesRuntime instance; // 0x0
	private CombatNetwork attached; // 0x20

	// Methods

	[RuntimeInitializeOnLoadMethod(0)]
	private static void Boot()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		UnityEngine_Object_o *target;
		Wardraft_Combat_ExplosivesRuntime_StaticFields *pWVar4;
		Wardraft_Combat_ExplosivesRuntime_o *pWVar5;

		pWVar5 = Wardraft_Combat_ExplosivesRuntime.instance;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Inequality(pWVar5,null);
		if (bVar3) {
			return;
		}
		target = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
		UnityEngine_GameObject.ctor(target,"[Explosives]");
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		UnityEngine_Object.DontDestroyOnLoad(target);
		if (target != null) {
			pWVar5 =  UnityEngine_GameObject.AddComponent<object>(target,  Method_UnityEngine_GameObject_AddComponent<ExplosivesRuntime>__);
			Wardraft_Combat_ExplosivesRuntime.instance = pWVar5;
			pWVar4 = Wardraft_Combat_ExplosivesRuntime_TypeInfo.static_fields;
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
		ThrowNullReferenceException();
	}

	private void Start()
	{
		uint uVar1;
		bool bVar2;
		Wardraft_Weapons_ExplosiveSettings_o *pWVar3;
		UnityEngine_GameObject_o *__this_00;
		Wardraft_Effects_ExplosionFx_o *item;
		Wardraft_Effects_FirePatchFx_o *item_00;
		Wardraft_Effects_ScorchMark_o *item_01;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *extraout_x1_05;
		MethodInfo *extraout_x1_06;
		MethodInfo *extraout_x1_07;
		MethodInfo *extraout_x1_08;
		MethodInfo *extraout_x1_09;
		MethodInfo *pMVar4;
		MethodInfo *extraout_x1_10;
		MethodInfo *extraout_x1_11;
		System_Object_array *pSVar5;
		UnityEngine_Transform_o *pUVar6;
		System_Collections_Generic_List_object__o *pSVar7;
		UnityEngine_Object_o *pUVar8;
		int iVar9;

		if ((Wardraft_Effects_ExplosivePools_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Effects_ExplosivePools_TypeInfo,method);
			method = extraout_x1_11;
		}
		if ((Wardraft_Effects_ExplosivePools_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Effects_ExplosivePools_TypeInfo,method);
			method = extraout_x1_00;
		}
		pUVar6 = Wardraft_Effects_ExplosivePools.root;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar2 = UnityEngine_Object.op_Inequality(pUVar6,null);
		if (bVar2) {
			return;
		}
		pWVar3 = Wardraft_Weapons_ExplosiveSettings.Get();
		if (pWVar3 != null) {
			pUVar8 = pWVar3.flameMaterial;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Equality(pUVar8,null);
			if (bVar2) {
				return;
			}
			__this_00 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
			UnityEngine_GameObject.ctor(__this_00,"[ExplosivePools]");
			if (__this_00 != null) {
				pUVar6 = UnityEngine_GameObject.get_transform(__this_00);
				if ((Wardraft_Effects_ExplosivePools_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Effects_ExplosivePools_TypeInfo);
				}
				Wardraft_Effects_ExplosivePools.root = pUVar6;
				func_0x026009b8(Wardraft_Effects_ExplosivePools_TypeInfo.static_fields,pUVar6);
				pUVar6 = Wardraft_Effects_ExplosivePools.root;
				if (pUVar6 != null) {
					pUVar8 =  UnityEngine_Component.get_gameObject(pUVar6);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					UnityEngine_Object.DontDestroyOnLoad(pUVar8);
					iVar9 = pWVar3.poolSize;
					pMVar4 = extraout_x1_01;
					if (iVar9 < 2) {
						iVar9 = 1;
					}
					while( true ) {
						if ((Wardraft_Effects_ExplosivePools_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
							pMVar4 = extraout_x1_02;
						}
						pSVar7 =  Wardraft_Effects_ExplosivePools.explosions;
						item = Wardraft_Effects_ExplosionFx.Create(Wardraft_Effects_ExplosivePools.root,pMVar4);
						pMVar4 = Method_System_Collections_Generic_List<ExplosionFx>_Add__;
						if (pSVar7 == null) break;
						pSVar5 = pSVar7._items;
						pSVar7._version = pSVar7._version + 1;
						if (pSVar5 == null) break;
						uVar1 = pSVar7._size;
						if (uVar1 < (uint)pSVar5.Length) {
							pSVar7._size = uVar1 + 1;
							pSVar5[(int)uVar1] = item;
							func_0x026009b8();
							pMVar4 = extraout_x1_03;
						}
						else {
							System_Collections_Generic_List<object>.AddWithResize(pSVar7,item, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar4 + 0x20) + 0xc0) + 0x70));
							pMVar4 = extraout_x1_04;
						}
						pSVar7 =  Wardraft_Effects_ExplosivePools.fires;
						item_00 = Wardraft_Effects_FirePatchFx.Create(Wardraft_Effects_ExplosivePools.root,pMVar4);
						pMVar4 = Method_System_Collections_Generic_List<FirePatchFx>_Add__;
						if (pSVar7 == null) break;
						pSVar5 = pSVar7._items;
						pSVar7._version = pSVar7._version + 1;
						if (pSVar5 == null) break;
						uVar1 = pSVar7._size;
						if (uVar1 < (uint)pSVar5.Length) {
							pSVar7._size = uVar1 + 1;
							pSVar5[(int)uVar1] = item_00;
							func_0x026009b8();
							pMVar4 = extraout_x1_05;
						}
						else {
							System_Collections_Generic_List<object>.AddWithResize(pSVar7,item_00, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar4 + 0x20) + 0xc0) + 0x70));
							pMVar4 = extraout_x1_06;
						}
						pSVar7 =  Wardraft_Effects_ExplosivePools.scorches;
						pUVar6 = Wardraft_Effects_ExplosivePools.root;
						if ((Wardraft_Effects_ScorchMark_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
							pMVar4 = extraout_x1_07;
						}
						item_01 = Wardraft_Effects_ScorchMark.Create(pUVar6,pMVar4);
						pMVar4 = Method_System_Collections_Generic_List<ScorchMark>_Add__;
						if (pSVar7 == null) break;
						pSVar5 = pSVar7._items;
						pSVar7._version = pSVar7._version + 1;
						if (pSVar5 == null) break;
						uVar1 = pSVar7._size;
						if (uVar1 < (uint)pSVar5.Length) {
							pSVar7._size = uVar1 + 1;
							pSVar5[(int)uVar1] = item_01;
							func_0x026009b8();
							pMVar4 = extraout_x1_08;
						}
						else {
							System_Collections_Generic_List<object>.AddWithResize(pSVar7,item_01, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar4 + 0x20) + 0xc0) + 0x70));
							pMVar4 = extraout_x1_09;
						}
						iVar9 = iVar9 + -1;
						if (iVar9 == 0) {
							return;
						}
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	private void Update()
	{
		int attacker;
		int iVar1;
		char cVar2;
		UnityEngine_Vector3_o localNormal;
		UnityEngine_Vector3_o origin;
		Il2CppObject *pIVar3;
		bool bVar4;
		int iVar5;
		Wardraft_Weapons_ExplosiveSettings_o *pWVar6;
		System_Collections_Generic_List_object__o *pSVar7;
		Il2CppObject *pIVar8;
		Wardraft_Combat_FireSystem_c *method_00;
		MethodInfo *method_01;
		System_Collections_Generic_Dictionary_object__object__o *__this_00;
		Wardraft_Combat_PlayerCombatState_o *p;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *extraout_x1_05;
		MethodInfo *pMVar9;
		System_Collections_Generic_List_FireSystem_Patch__o *pSVar10;
		Il2CppClass *pIVar11;
		float *pfVar12;
		UnityEngine_Vector3_StaticFields *pUVar13;
		Wardraft_Combat_FireSystem_StaticFields *pWVar14;
		Wardraft_Combat_CombatNetwork_o **ppWVar15;
		int iVar16;
		Wardraft_Combat_CombatNetwork_o *pWVar17;
		long lVar18;
		Wardraft_Combat_CombatNetwork_o *core;
		UnityEngine_Object_o *pUVar19;
		Wardraft_Effects_FirePatchFx_o *__this_01;
		UnityEngine_Vector3_array *pUVar20;
		ulong uVar21;
		float fVar22;
		float fVar23;
		float fVar24;
		float fVar25;
		float fVar26;
		UnityEngine_Vector3_o UVar27;
		System_Collections_Generic_Dictionary_Enumerator_TKey__TValue__o SStack_108;
		Wardraft_Combat_FireSystem_Patch_o *pWStack_e0;
		Wardraft_Combat_FireSystem_Patch_o *pWStack_d8;
		System_Collections_Generic_Dictionary_Enumerator_object__object__o SStack_d0;

		if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_00;
		}
		if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_02;
		}
		pWVar17 = Wardraft_Combat_CombatNetwork._Main_k__BackingField;
		ppWVar15 = &this.attached;
		core = *ppWVar15;
		if (pWVar17 != core) {
			if (core != null) {
				if ((Wardraft_Combat_ExplosionSystem_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					method = extraout_x1_03;
				}
				Wardraft_Combat_ExplosionSystem.Detach(core,method);
			}
			*ppWVar15 = pWVar17;
			func_0x026009b8(ppWVar15,pWVar17);
			pWVar17 = *ppWVar15;
			if (pWVar17 != null) {
				pMVar9 = extraout_x1_04;
				if ((Wardraft_Combat_ExplosionSystem_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar9 = extraout_x1_05;
				}
				Wardraft_Combat_ExplosionSystem.Attach(pWVar17,pMVar9);
			}
		}
		if ((Wardraft_Combat_FireSystem_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		SStack_d0._getEnumeratorRetType = 0;
		SStack_d0._36_4_ = 0;
		SStack_d0._version = 0;
		SStack_d0._index = 0;
		SStack_d0._dictionary = 0x0;
		SStack_d0._current.value = 0x0;
		SStack_d0._current.key = 0x0;
		pWStack_e0 = 0x0;
		pWStack_d8 = 0x0;
		if ((Wardraft_Combat_FireSystem_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar6 = Wardraft_Weapons_ExplosiveSettings.Get();
		fVar22 = UnityEngine_Time.get_time();
		pSVar10 = Wardraft_Combat_FireSystem.patches;
		if (pSVar10 != null) {
			iVar16 = *(int *)(pSVar10 + 0x18);
			while( true ) {
				iVar16 = iVar16 + -1;
				if ((Wardraft_Combat_FireSystem_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if (iVar16 < 0) break;
				pSVar7 =  Wardraft_Combat_FireSystem.patches;
				if ((pSVar7 == null) || (pIVar8 = System_Collections_Generic_List<object>.get_Item(pSVar7,iVar16,  Method_System_Collections_Generic_List<FireSystem_Patch>_get_Item__), pIVar8 == null)) goto LAB_02bf417c;
				fVar23 = UnityEngine_Time.get_time();
				fVar25 = *(float *)((long)&pIVar8[3].klass + 4);
				pUVar19 = pIVar8[3].monitor;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar23 = fVar23 - fVar25;
				bVar4 = UnityEngine_Object.op_Inequality(pUVar19,null);
				if (bVar4) {
					__this_01 = pIVar8[3].monitor;
					method_00 = Wardraft_Combat_FireSystem_TypeInfo;
					if ((Wardraft_Combat_FireSystem_TypeInfo._2).cctor_finished == 0) {
						method_00 = func_0x02600b6c();
					}
					fVar25 = Wardraft_Combat_FireSystem.Flame(fVar23,method_00);
					fVar24 = Wardraft_Combat_FireSystem.Smoke(fVar23,method_01);
					if (__this_01 == null) goto LAB_02bf417c;
					Wardraft_Effects_FirePatchFx.SetStrength(__this_01,fVar25,fVar24);
				}
				if (pWVar6 == null) goto LAB_02bf417c;
				if (pWVar6.fireBurnSeconds + pWVar6.fireDieDownSeconds + pWVar6.fireSmokeAfterSeconds + 3.0 < fVar23) {
					pUVar19 = pIVar8[3].monitor;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar4 = UnityEngine_Object.op_Inequality(pUVar19,null);
					if (bVar4) {
						if (pIVar8[3].monitor == null) goto LAB_02bf417c;
						Wardraft_Effects_FirePatchFx.End(pIVar8[3].monitor);
					}
					if ((Wardraft_Combat_FireSystem_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar7 =  Wardraft_Combat_FireSystem.patches;
					if (pSVar7 == null) goto LAB_02bf417c;
					System_Collections_Generic_List<object>.RemoveAt(pSVar7,iVar16,  Method_System_Collections_Generic_List<FireSystem_Patch>_RemoveAt__);
				}
			}
			__this_00 =  Wardraft_Combat_FireSystem.burners;
			if (__this_00 != null) {
				System_Collections_Generic_Dictionary<object,_object>.GetEnumerator(&SStack_108,__this_00,  Method_System_Collections_Generic_Dictionary<CombatNetwork,_FireSystem_Burner>_GetEnumerator__);
				SStack_d0._version = SStack_108._version;
				SStack_d0._index = SStack_108._index;
				SStack_d0._dictionary = SStack_108._dictionary;
				SStack_d0._current.value = SStack_108._current.value;
				SStack_d0._current.key = SStack_108._current.key;
				SStack_d0._getEnumeratorRetType = SStack_108._getEnumeratorRetType;
				SStack_d0._36_4_ = SStack_108._36_4_;
				goto LAB_02bf3cd4;
			}
		}
		LAB_02bf417c:
		ThrowNullReferenceException();
		LAB_02bf3cd4:
		bVar4 = System_Collections_Generic_Dictionary_Enumerator<object,_object>.MoveNext(&SStack_d0,  Method_System_Collections_Generic_Dictionary_Enumerator<CombatNetwork,_FireSystem_Burner>_MoveNext__);
		pIVar3 = SStack_d0._current.value;
		pIVar8 = SStack_d0._current.key;
		if (!bVar4) {
			System_Collections_Generic_Dictionary_Enumerator<object,_object>.Dispose(&SStack_d0,  Method_System_Collections_Generic_Dictionary_Enumerator<CombatNetwork,_FireSystem_Burner>_Dispose__);
			return;
		}
		iVar16 = Wardraft_Combat_CombatNetwork.get_LocalActor(SStack_d0._current.key);
		p = Wardraft_Combat_CombatNetwork.FindPlayer(pIVar8,iVar16);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pMVar9 = 0x0;
		bVar4 = UnityEngine_Object.op_Equality(p,null);
		if (bVar4) {
		LAB_02bf3d48:
			pIVar3[1].klass = 0xbf800000;
			*(undefined1 *)((long)&pIVar3[2].monitor + 4) = 0;
			goto LAB_02bf3cd4;
		}
		if ((p._IsLocal_k__BackingField == false) || (*(bool *)((long)pIVar8 + 0x94) != false)) goto LAB_02bf3d48;
		*(undefined1 *)((long)&pIVar3[2].monitor + 4) = 0;
		if ((Wardraft_Combat_FireSystem_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_FireSystem_TypeInfo);
		}
		pWVar14 = Wardraft_Combat_FireSystem_TypeInfo.static_fields;
		if (*(int *)(pWVar14.patches + 0x18) < 1) {
		LAB_02bf3f54:
			if (*(char *)((long)&pIVar3[2].monitor + 4) != '\0') goto LAB_02bf3f5c;
			if (fVar22 < *(float *)&pIVar3[1].klass) {
				pfVar12 = &pWVar6.afterburnDamagePerSecond;
				goto LAB_02bf3f78;
			}
		LAB_02bf4130:
			*(undefined4 *)((long)&pIVar3[1].klass + 4) = 0;
		}
		else {
			if ((Wardraft_Combat_FireSystem_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Combat_FireSystem_TypeInfo);
				pWVar14 = Wardraft_Combat_FireSystem_TypeInfo.static_fields;
			}
			pUVar20 = pWVar14.samples;
			if ((Wardraft_Combat_ExplosionSystem_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar4 = Wardraft_Combat_ExplosionSystem.BodySamples(p,pUVar20,pMVar9);
			if (!bVar4) goto LAB_02bf3f54;
			lVar18 = 0;
			uVar21 = 0;
			while( true ) {
				if ((Wardraft_Combat_FireSystem_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Combat_FireSystem_TypeInfo);
				}
				pWVar14 = Wardraft_Combat_FireSystem_TypeInfo.static_fields;
				pUVar20 = pWVar14.samples;
				cVar2 = *(char *)((long)&pIVar3[2].monitor + 4);
				if ((long)(int)pUVar20.Length <= (long)uVar21) break;
				if (cVar2 != '\0') goto LAB_02bf3f5c;
				if ((Wardraft_Combat_FireSystem_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Combat_FireSystem_TypeInfo);
					pUVar20 = Wardraft_Combat_FireSystem.samples;
				}
				bVar4 = Wardraft_Combat_FireSystem.InFire(pIVar8, *((long)&pUVar20[0].x + lVar18), &pWStack_e0,pMVar9);
				if (bVar4) {
					*(undefined1 *)((long)&pIVar3[2].monitor + 4) = 1;
					*(int *)((long)&pIVar3[1].monitor + 4) = pWStack_e0.thrower;
					pIVar11 = *(Il2CppClass **)&pWStack_e0.center;
					*(float *)&pIVar3[2].monitor = (pWStack_e0.center).z;
					pIVar3[2].klass = pIVar11;
				}
				uVar21 = uVar21 + 1;
				lVar18 = lVar18 + 0xc;
			}
			if (cVar2 == '\0') {
				if ((Wardraft_Combat_FireSystem_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Combat_FireSystem_TypeInfo);
					pWVar14 = Wardraft_Combat_FireSystem_TypeInfo.static_fields;
					pUVar20 = pWVar14.samples;
				}
				fVar23 = pUVar20[2].x;
				fVar25 = pUVar20[2].y;
				fVar24 = pUVar20[2].z;
				if (cRam0000000005e09137 == '\0') {
					func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
					cRam0000000005e09137 = '\x01';
					pWVar14 = Wardraft_Combat_FireSystem_TypeInfo.static_fields;
				}
				fVar26 = pWVar14.LegLength;
				pUVar13 = UnityEngine_Vector3_TypeInfo.static_fields;
				UVar27.x = fVar23 - (pUVar13.upVector).x * fVar26;
				UVar27.y = fVar25 - (pUVar13.upVector).y * fVar26;
				UVar27.z = fVar24 - (pUVar13.upVector).z * fVar26;
				bVar4 = Wardraft_Combat_FireSystem.InFire(pIVar8,UVar27,&pWStack_d8,pMVar9);
				if (bVar4) {
					*(undefined1 *)((long)&pIVar3[2].monitor + 4) = 1;
					*(int *)((long)&pIVar3[1].monitor + 4) = pWStack_d8.thrower;
					pIVar11 = *(Il2CppClass **)&pWStack_d8.center;
					*(float *)&pIVar3[2].monitor = (pWStack_d8.center).z;
					pIVar3[2].klass = pIVar11;
				}
				goto LAB_02bf3f54;
			}
		LAB_02bf3f5c:
			*(float *)&pIVar3[1].klass = fVar22 + pWVar6.afterburnSeconds;
			pfVar12 = &pWVar6.fireDamagePerSecond;
		LAB_02bf3f78:
			fVar23 = *pfVar12;
			if (fVar23 <= 0.0) goto LAB_02bf4130;
			fVar25 = p._BurningUntil_k__BackingField;
			if (p._BurningUntil_k__BackingField <= fVar22 + 0.2) {
				fVar25 = fVar22 + 0.2;
			}
			p._BurningUntil_k__BackingField = fVar25;
			fVar26 = *(float *)((long)&pIVar3[1].klass + 4);
			fVar25 = UnityEngine_Time.get_deltaTime();
			fVar24 = *(float *)&pIVar3[1].monitor;
			fVar26 = fVar26 + fVar23 * fVar25;
			*(float *)((long)&pIVar3[1].klass + 4) = fVar26;
			if (fVar24 <= fVar22) {
				*(float *)&pIVar3[1].monitor = fVar22 + pWVar6.burnTick;
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				iVar16 = -0x80000000;
				if ((float)(int)fVar26 != INFINITY) {
					iVar16 = (int)fVar26;
				}
				if (0 < iVar16) {
					fVar23 = *(float *)&pIVar3[3].klass;
					*(float *)((long)&pIVar3[1].klass + 4) = *(float *)((long)&pIVar3[1].klass + 4) - (float)iVar16;
					*(float *)&pIVar3[3].klass = fVar23 + (float)iVar16;
					attacker = *(int *)((long)&pIVar3[1].monitor + 4);
					pUVar13 = UnityEngine_Vector3_TypeInfo.static_fields;
					UVar27 = pUVar13.zeroVector;
					if (cRam0000000005e09137 == '\0') {
						func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
						cRam0000000005e09137 = '\x01';
						pUVar13 = UnityEngine_Vector3_TypeInfo.static_fields;
					}
					localNormal = pUVar13.upVector;
					origin = *(pIVar3 + 2);
					iVar1 = *(int *)((long)&pIVar3[1].monitor + 4);
					iVar5 = Wardraft_Combat_CombatNetwork.get_LocalActor(pIVar8);
					Wardraft_Combat_CombatNetwork.ApplyLocalDamage(pIVar8,iVar16,attacker,0,1,UVar27,localNormal, origin,3,iVar1 == iVar5,0x0,false,0, (Wardraft_Combat_Gore_GoreHit_o)0x0);
				}
			}
		}
		goto LAB_02bf3cd4;
	}

	public void .ctor()
	{
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}
}

