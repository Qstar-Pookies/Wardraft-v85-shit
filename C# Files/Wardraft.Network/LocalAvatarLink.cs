// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Network
public sealed class LocalAvatarLink : MonoBehaviour, ILocalAvatarLink // TypeDefIndex: 441
{
	// Fields
	private static LocalAvatarLink instance; // 0x0
	private NetworkedPlayer cachedPlayer; // 0x20
	private GameObject cachedModel; // 0x28
	private int version; // 0x30
	private int lastHash; // 0x34
	private float nextCheck; // 0x38
	private int previewVersion; // 0x3C
	private int storeVersion; // 0x40

	// Properties
	public Transform Head { get; }
	public Transform LeftHand { get; }
	public Transform RightHand { get; }
	public GameObject OwnNetworkedModel { get; }
	public int CosmeticsVersion { get; }

	// Methods

	[RuntimeInitializeOnLoadMethod(0)]
	private static void Install()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		UnityEngine_Object_o *target;
		Wardraft_Network_LocalAvatarLink_StaticFields *pWVar4;
		Wardraft_Network_LocalAvatarLink_o *pWVar5;

		pWVar5 = Wardraft_Network_LocalAvatarLink.instance;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Inequality(pWVar5,null);
		if (bVar3) {
			return;
		}
		target = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
		UnityEngine_GameObject.ctor(target,"[LocalAvatarLink]");
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		UnityEngine_Object.DontDestroyOnLoad(target);
		if (target != null) {
			pWVar5 =  UnityEngine_GameObject.AddComponent<object>(target,  Method_UnityEngine_GameObject_AddComponent<LocalAvatarLink>__);
			Wardraft_Network_LocalAvatarLink.instance = pWVar5;
			pWVar4 = Wardraft_Network_LocalAvatarLink_TypeInfo.static_fields;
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

	private void OnDestroy()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Player_ILocalAvatarLink_o **ppWVar4;
		MethodInfo *extraout_x1;
		Wardraft_Network_LocalAvatarLink_o *x;

		ppWVar4 = &Wardraft_Player_LocalAvatar.Link;
		if (*ppWVar4 == this) {
			*ppWVar4 = 0x0;
		}
		else {
			x = Wardraft_Network_LocalAvatarLink.instance;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
			}
			bVar3 = UnityEngine_Object.op_Equality(x,this);
			if (!bVar3) {
				return;
			}
			Wardraft_Network_LocalAvatarLink.instance = 0x0;
			ppWVar4 = (Wardraft_Player_ILocalAvatarLink_o **) Wardraft_Network_LocalAvatarLink_TypeInfo.static_fields;
		}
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

	public Transform get_Head()
	{
		bool bVar1;
		UnityEngine_Transform_o *pUVar2;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		Wardraft_Network_FusionSession_o *pWVar3;

		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Network_FusionSession_TypeInfo,method);
			method = extraout_x1_00;
		}
		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Network_FusionSession_TypeInfo,method);
			method = extraout_x1_02;
		}
		pWVar3 = Wardraft_Network_FusionSession._Main_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar3,null);
		pUVar2 = 0x0;
		if (bVar1) {
			if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar3 = Wardraft_Network_FusionSession._Main_k__BackingField;
			pUVar2 = pWVar3.Head;
		}
		return pUVar2;
	}

	public Transform get_LeftHand()
	{
		bool bVar1;
		UnityEngine_Transform_o *pUVar2;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		Wardraft_Network_FusionSession_o *pWVar3;

		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Network_FusionSession_TypeInfo,method);
			method = extraout_x1_00;
		}
		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Network_FusionSession_TypeInfo,method);
			method = extraout_x1_02;
		}
		pWVar3 = Wardraft_Network_FusionSession._Main_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar3,null);
		pUVar2 = 0x0;
		if (bVar1) {
			if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar3 = Wardraft_Network_FusionSession._Main_k__BackingField;
			pUVar2 = pWVar3.LeftHand;
		}
		return pUVar2;
	}

	public Transform get_RightHand()
	{
		bool bVar1;
		UnityEngine_Transform_o *pUVar2;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		Wardraft_Network_FusionSession_o *pWVar3;

		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Network_FusionSession_TypeInfo,method);
			method = extraout_x1_00;
		}
		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Network_FusionSession_TypeInfo,method);
			method = extraout_x1_02;
		}
		pWVar3 = Wardraft_Network_FusionSession._Main_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar3,null);
		pUVar2 = 0x0;
		if (bVar1) {
			if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar3 = Wardraft_Network_FusionSession._Main_k__BackingField;
			pUVar2 = pWVar3.RightHand;
		}
		return pUVar2;
	}

	public GameObject get_OwnNetworkedModel()
	{
		bool bVar1;
		ulong uVar2;
		UnityEngine_Transform_o *pUVar3;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		UnityEngine_GameObject_o *pUVar4;
		Wardraft_Network_NetworkedPlayer_o *x;
		Wardraft_Network_FusionSession_o *x_00;
		Fusion_NetworkObject_o *pFVar5;
		Wardraft_Network_NetworkedPlayer_o **ppWVar6;
		Fusion_NetworkRunner_o *exists;
		Wardraft_Network_NetworkedPlayer_o *y;

		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Network_FusionSession_TypeInfo,method);
			method = extraout_x1_00;
		}
		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Network_FusionSession_TypeInfo,method);
			method = extraout_x1_02;
		}
		x_00 = Wardraft_Network_FusionSession._Main_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(x_00,null);
		x = 0x0;
		if (bVar1) {
			if (x_00 == null) goto LAB_0277af74;
			x = x_00.LocalPlayer;
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(x,null);
		if (!bVar1) {
			if (x == null) {
		LAB_0277af74:
				ThrowNullReferenceException();
			}
			pFVar5 = x._object;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Equality(pFVar5,null);
			if (!bVar1) {
				pFVar5 = x._object;
				if (pFVar5 == null) goto LAB_0277af74;
				exists = pFVar5._runner;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Implicit(exists);
				if (bVar1) {
					if (pFVar5._runner == null) goto LAB_0277af74;
					uVar2 = func_0x026bdfb8(pFVar5._runner,pFVar5,0);
					if ((uVar2 & 1) != 0) {
						ppWVar6 = &this.cachedPlayer;
						y = *ppWVar6;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar1 = UnityEngine_Object.op_Inequality(x,y);
						if (bVar1) {
							*ppWVar6 = x;
							func_0x026009b8(ppWVar6,x);
							pUVar3 = UnityEngine_Component.get_transform(x);
							if (pUVar3 == null) goto LAB_0277af74;
							pUVar3 = UnityEngine_Transform.Find(pUVar3,"PlayerModel");
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(UnityEngine_Object_TypeInfo);
							}
							bVar1 = UnityEngine_Object.op_Inequality(pUVar3,null);
							pUVar4 = 0x0;
							if (bVar1) {
								if (pUVar3 == null) goto LAB_0277af74;
								pUVar4 = UnityEngine_Component.get_gameObject(pUVar3);
							}
							this.cachedModel = pUVar4;
							func_0x026009b8();
						}
						return this.cachedModel;
					}
				}
			}
		}
		this.cachedPlayer = 0x0;
		func_0x026009b8(&this.cachedPlayer,0);
		this.cachedModel = 0x0;
		func_0x026009b8(&this.cachedModel,0);
		return 0x0;
	}

	public int get_CosmeticsVersion()
	{
		Il2CppObject *pIVar1;
		bool bVar2;
		int iVar3;
		int iVar4;
		int iVar5;
		System_String_o *pSVar6;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		Wardraft_Network_FusionSession_o *x;
		float fVar7;
		System_Collections_Generic_Dictionary_Enumerator_TKey__TValue__o SStack_70;

		SStack_70._getEnumeratorRetType = 0;
		SStack_70._36_4_ = 0;
		SStack_70._version = 0;
		SStack_70._index = 0;
		SStack_70._dictionary = 0x0;
		SStack_70._current.value = 0x0;
		SStack_70._current.key = 0x0;
		iVar3 = this.previewVersion;
		if ((Wardraft_Cosmetics_CosmeticPreview_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Cosmetics_CosmeticPreview_TypeInfo,method);
			method = extraout_x1_00;
		}
		if ((Wardraft_Cosmetics_CosmeticPreview_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Cosmetics_CosmeticPreview_TypeInfo,method);
			method = extraout_x1_02;
		}
		if (iVar3 == Wardraft_Cosmetics_CosmeticPreview._Version_k__BackingField)
		{
			iVar3 = this.storeVersion;
			if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Arsenal_ArsenalStore_TypeInfo,method);
			}
			if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (iVar3 != Wardraft_Arsenal_ArsenalStore._Version_k__BackingField) goto LAB_0277b0e8;
		}
		else {
		LAB_0277b0e8:
			this.nextCheck = 0.0;
		}
		fVar7 = UnityEngine_Time.get_unscaledTime();
		if (this.nextCheck <= fVar7) {
			fVar7 = UnityEngine_Time.get_unscaledTime();
			this.nextCheck = fVar7 + 1.0;
			if ((Wardraft_Cosmetics_CosmeticPreview_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Cosmetics_CosmeticPreview_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			this.previewVersion = Wardraft_Cosmetics_CosmeticPreview._Version_k__BackingField;
			if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			this.storeVersion = Wardraft_Arsenal_ArsenalStore._Version_k__BackingField;
			pSVar6 = Wardraft_Cosmetics_CosmeticPreview.ShownCode();
			if (pSVar6 == null) {
		LAB_0277b32c:
				ThrowNullReferenceException();
			}
			iVar3 = (*(pSVar6.klass.vtable)._2_GetHashCode.methodPtr) (pSVar6,(pSVar6.klass.vtable)._2_GetHashCode.method);
			if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Network_FusionSession_TypeInfo);
			}
			if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iVar3 = iVar3 + 0x11;
			x = Wardraft_Network_FusionSession._Main_k__BackingField;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar2 = UnityEngine_Object.op_Inequality(x,null);
			if (bVar2) {
				if (x == null) goto LAB_0277b32c;
				if (x._Cosmetics_k__BackingField != null) {
					System_Collections_Generic_Dictionary<object,_object>.GetEnumerator(&SStack_70,  x._Cosmetics_k__BackingField,  Method_System_Collections_Generic_Dictionary<string,_string>_GetEnumerator__);
					while (bVar2 = System_Collections_Generic_Dictionary_Enumerator<object,_object>.MoveNext(&SStack_70,  Method_System_Collections_Generic_Dictionary_Enumerator<string,_string>_MoveNext__), pIVar1 = SStack_70._current.value, bVar2) {
						if (SStack_70._current.key == null) {
							iVar4 = 0;
							iVar5 = 0;
							if (SStack_70._current.value == null) goto LAB_0277b2c4;
		LAB_0277b2a8:
							iVar5 = (*pIVar1.klass.vtable[2].methodPtr)(pIVar1,pIVar1.klass.vtable[2].method);
						}
						else {
							iVar4 = (*(SStack_70._current.key).klass.vtable[2].methodPtr) (SStack_70._current.key, (SStack_70._current.key).klass.vtable[2].method);
							iVar5 = iVar4;
							if (pIVar1 != null) goto LAB_0277b2a8;
		LAB_0277b2c4:
							iVar4 = iVar5;
							iVar5 = 0;
						}
						iVar3 = iVar5 + iVar4 * 7 + iVar3 * 0x1f;
					}
					System_Collections_Generic_Dictionary_Enumerator<object,_object>.Dispose(&SStack_70,  Method_System_Collections_Generic_Dictionary_Enumerator<string,_string>_Dispose__);
				}
			}
			if (iVar3 != this.lastHash) {
				this.version = this.version + 1;
				this.lastHash = iVar3;
			}
		}
		return this.version;
	}

	public void ApplyCosmetics(GameObject avatarModel)
	{
		byte bVar1;
		ushort uVar2;
		ushort uVar3;
		Il2CppObject *pIVar4;
		bool bVar5;
		Wardraft_Cosmetics_CosmeticWearer_o *__this_00;
		System_String_o *pSVar6;
		UnityEngine_Object_o *pUVar7;
		UnityEngine_Transform_o *pUVar8;
		UnityEngine_Transform_o *pUVar9;
		System_Collections_IEnumerator_o *pSVar10;
		VirtualInvokeData *pVVar11;
		UnityEngine_GameObject_o *__this_01;
		long *plVar12;
		undefined8 *puVar13;
		MethodInfo *method_00;
		System_Collections_IEnumerator_c *pSVar14;
		long lVar15;
		ulong uVar16;
		int *piVar17;
		Wardraft_Network_FusionSession_o *x;
		System_Collections_Generic_List_Enumerator_T__o SStack_a0;
		System_String_o *pSStack_88;
		System_Collections_Generic_List_Enumerator_T__o SStack_80;

		SStack_80._list = 0x0;
		SStack_80._index = 0;
		SStack_80._version = 0;
		SStack_80._current = 0x0;
		pSStack_88 = 0x0;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar5 = UnityEngine_Object.op_Equality(avatarModel,null);
		if (!bVar5) {
			__this_00 = Wardraft_Cosmetics_CosmeticWearer.On(avatarModel,true,false);
			if ((Wardraft_Cosmetics_CosmeticPreview_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Cosmetics_CosmeticPreview_TypeInfo);
			}
			pSVar6 = Wardraft_Cosmetics_CosmeticPreview.ShownCode();
			if (__this_00 == null) {
		LAB_0277b9d0:
				ThrowNullReferenceException();
			}
			Wardraft_Cosmetics_CosmeticWearer.Apply(__this_00,pSVar6);
			if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			x = Wardraft_Network_FusionSession._Main_k__BackingField;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar5 = UnityEngine_Object.op_Equality(x,null);
			if (!bVar5) {
				if (x == null) goto LAB_0277b9d0;
				if (x._Cosmetics_k__BackingField != null) {
					pUVar7 =  UnityEngine_Resources.Load<object>("PhotonVR/Player",  Method_UnityEngine_Resources_Load<NetworkedPlayer>__);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					bVar5 = UnityEngine_Object.op_Equality(pUVar7,null);
					if (!bVar5) {
						if ((pUVar7 != null) && (pUVar8 = UnityEngine_Component.get_transform(pUVar7), pUVar8 != null)) {
							pUVar8 = UnityEngine_Transform.Find(pUVar8,"PlayerModel");
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(UnityEngine_Object_TypeInfo);
							}
							bVar5 = UnityEngine_Object.op_Equality(pUVar8,null);
							if (bVar5) {
								return;
							}
							if (pUVar7[6].klass != null) {
								System_Collections_Generic_List<object>.GetEnumerator(&SStack_a0,pUVar7[6].klass,  Method_System_Collections_Generic_List<NetworkedPlayer_CosmeticSlot>_GetEnumerator__);
								SStack_80._index = SStack_a0._index;
								SStack_80._version = SStack_a0._version;
								SStack_80._list = SStack_a0._list;
								SStack_80._current = SStack_a0._current;
		LAB_0277b680:
								do {
									do {
										do {
											do {
												bVar5 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_80,  Method_System_Collections_Generic_List_Enumerator<NetworkedPlayer_CosmeticSlot>_MoveNext__);
												pIVar4 = SStack_80._current;
												if (!bVar5) {
													System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_80,  Method_System_Collections_Generic_List_Enumerator<NetworkedPlayer_CosmeticSlot>_Dispose__);
													return;
												}
											} while (SStack_80._current == null);
											pUVar7 = SStack_80._current[1].monitor;
											if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											bVar5 = UnityEngine_Object.op_Equality(pUVar7,null);
										} while (bVar5);
										method_00 = &pSStack_88;
										bVar5 = System_Collections_Generic_Dictionary<object,_object>.TryGetValue( x._Cosmetics_k__BackingField,pIVar4[1].klass, (Il2CppObject **)method_00,  Method_System_Collections_Generic_Dictionary<string,_string>_TryGetValue__);
									} while ((!bVar5) || (pSVar6 = Wardraft_Network_LocalAvatarLink.PathUnder(pIVar4[1].monitor,pUVar8,method_00), pSVar6 == null));
									if (pSVar6._stringLength == 0) {
										pUVar9 = UnityEngine_GameObject.get_transform(avatarModel);
									}
									else {
										pUVar9 = UnityEngine_GameObject.get_transform(avatarModel);
										pUVar9 = UnityEngine_Transform.Find(pUVar9,pSVar6);
									}
									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									bVar5 = UnityEngine_Object.op_Equality(pUVar9,null);
								} while (bVar5);
								pSVar10 = UnityEngine_Transform.GetEnumerator(pUVar9);
								do {
									pSVar14 = pSVar10.klass;
									uVar2._0_1_ = (pSVar14._2).rank;
									uVar2._1_1_ = (pSVar14._2).minimumAlignment;
									uVar16 = (ulong)uVar2;
									if (uVar16 != 0) {
										piVar17 = &((pSVar14._1).interfaceOffsets).offset;
										do {
											if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar17 + -2)).interfaceType == System_Collections_IEnumerator_TypeInfo) {
												pVVar11 = pSVar14.vtable + *piVar17;
												goto LAB_0277b7b8;
											}
											uVar16 = uVar16 - 1;
											piVar17 = piVar17 + 4;
										} while (uVar16 != 0);
									}
									pVVar11 = (VirtualInvokeData *) func_0x025e35b8(pSVar10,System_Collections_IEnumerator_TypeInfo,0);
		LAB_0277b7b8:
									uVar16 = (*pVVar11.methodPtr)(pSVar10,pVVar11.method);
									if ((uVar16 & 1) == 0) goto LAB_0277b898;
									pSVar14 = pSVar10.klass;
									uVar3._0_1_ = (pSVar14._2).rank;
									uVar3._1_1_ = (pSVar14._2).minimumAlignment;
									uVar16 = (ulong)uVar3;
									if (uVar16 != 0) {
										piVar17 = &((pSVar14._1).interfaceOffsets).offset;
										do {
											if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar17 + -2)).interfaceType == System_Collections_IEnumerator_TypeInfo) {
												pVVar11 = pSVar14.vtable + (*piVar17 + 1);
												goto LAB_0277b818;
											}
											uVar16 = uVar16 - 1;
											piVar17 = piVar17 + 4;
										} while (uVar16 != 0);
									}
									pVVar11 = (VirtualInvokeData *) func_0x025e35b8(pSVar10,System_Collections_IEnumerator_TypeInfo,1);
		LAB_0277b818:
									pUVar7 = (*pVVar11.methodPtr)(pSVar10,pVVar11.method);
									bVar1 = (UnityEngine_Transform_TypeInfo._2).naturalAligment;
									if (((pUVar7.klass._2).naturalAligment < bVar1) || ((pUVar7.klass._2).typeHierarchy[(ulong)bVar1 - 1] != UnityEngine_Transform_TypeInfo)) {
										ThrowInvalidCastException(pUVar7);
									}
									__this_01 = UnityEngine_Component.get_gameObject(pUVar7);
									pSVar6 = UnityEngine_Object.get_name(pUVar7);
									bVar5 = System_String.op_Equality(pSVar6,pSStack_88);
									UnityEngine_GameObject.SetActive(__this_01,bVar5);
								} while( true );
							}
						}
						goto LAB_0277b9d0;
					}
				}
			}
		}
		return;
		LAB_0277b898:
		plVar12 = (long *)func_0x02600b70(pSVar10,System_IDisposable_TypeInfo);
		if (plVar12 != (long *)0x0) {
			lVar15 = *plVar12;
			uVar16 = (ulong)*(ushort *)(lVar15 + 0x12e);
			if (uVar16 != 0) {
				piVar17 = (int *)(*(long *)(lVar15 + 0xb0) + 8);
				do {
					if (*(System_IDisposable_c **)(piVar17 + -2) == System_IDisposable_TypeInfo) {
						puVar13 = (undefined8 *)(lVar15 + (long)*piVar17 * 0x10 + 0x138);
						goto LAB_0277b910;
					}
					uVar16 = uVar16 - 1;
					piVar17 = piVar17 + 4;
				} while (uVar16 != 0);
			}
			puVar13 = (undefined8 *)func_0x025e35b8(plVar12,System_IDisposable_TypeInfo,0);
		LAB_0277b910:
			(*(code *)*puVar13)(plVar12,puVar13[1]);
		}
		goto LAB_0277b680;
	}

	private static string PathUnder(Transform t, Transform root)
	{
		ushort uVar1;
		bool bVar2;
		System_Collections_Generic_List_object__o *this;
		System_String_o *pSVar3;
		VirtualInvokeData *pVVar4;
		long *plVar5;
		undefined8 *puVar6;
		System_String_o *pSVar7;
		System_Text_StringBuilder_o *__this_00;
		undefined8 uVar8;
		undefined8 uVar9;
		System_Collections_Generic_List_object__c *pSVar10;
		long lVar11;
		ulong uVar12;
		int *piVar13;

		this =  func_0x02600c80(System_Collections_Generic_List<string>_TypeInfo);
		System_Collections_Generic_List<object>.ctor(this,Method_System_Collections_Generic_List<string>__ctor__);
		while( true ) {
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(t,null);
			if (!bVar2) break;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(t,root);
			if (!bVar2) break;
			System_Collections_Generic_List<object>.Insert(this,0,pSVar3, Method_System_Collections_Generic_List<string>_Insert__);
			t = UnityEngine_Transform.get_parent(t);
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Equality(t,root);
		pSVar3 = "/";
		if (!bVar2) {
			return 0x0;
		}
		if (this == null) {
			func_0x02600a20(&System_ArgumentNullException_TypeInfo);
			uVar8 = func_0x02600c80();
			uVar9 = func_0x02600a20(&"values");
			FUN_04a9ebd0(uVar8,uVar9,0);
			uVar9 = func_0x02600a20(&Method_System_String_Join__);
			FUN_02600b5c(uVar8,uVar9);
		}
		pSVar10 = this.klass;
		uVar1._0_1_ = (pSVar10._2).rank;
		uVar1._1_1_ = (pSVar10._2).minimumAlignment;
		uVar12 = (ulong)uVar1;
		if (uVar12 != 0) {
			piVar13 = &((pSVar10._1).interfaceOffsets).offset;
			do {
				if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar13 + -2)).interfaceType == System_Collections_Generic_IEnumerable<string>_TypeInfo) {
					pVVar4 = &(pSVar10.vtable)._0_Equals + *piVar13;
					goto LAB_049b1a34;
				}
				uVar12 = uVar12 - 1;
				piVar13 = piVar13 + 4;
			} while (uVar12 != 0);
		}
		pVVar4 = (VirtualInvokeData *) func_0x025e35b8(this,System_Collections_Generic_IEnumerable<string>_TypeInfo,0);
		LAB_049b1a34:
		plVar5 = (long *)(*pVVar4.methodPtr)(this,pVVar4.method);
		lVar11 = *plVar5;
		uVar12 = (ulong)*(ushort *)(lVar11 + 0x12e);
		if (uVar12 != 0) {
			piVar13 = (int *)(*(long *)(lVar11 + 0xb0) + 8);
			do {
				if (*(System_Collections_IEnumerator_c **)(piVar13 + -2) == System_Collections_IEnumerator_TypeInfo) {
					puVar6 = (undefined8 *)(lVar11 + (long)*piVar13 * 0x10 + 0x138);
					goto LAB_049b1aa4;
				}
				uVar12 = uVar12 - 1;
				piVar13 = piVar13 + 4;
			} while (uVar12 != 0);
		}
		puVar6 = (undefined8 *)func_0x025e35b8(plVar5,System_Collections_IEnumerator_TypeInfo,0);
		LAB_049b1aa4:
		uVar12 = (*(code *)*puVar6)(plVar5,puVar6[1]);
		if ((uVar12 & 1) != 0) {
			lVar11 = *plVar5;
			uVar12 = (ulong)*(ushort *)(lVar11 + 0x12e);
			if (uVar12 != 0) {
				piVar13 = (int *)(*(long *)(lVar11 + 0xb0) + 8);
				do {
					if (*(System_Collections_Generic_IEnumerator_string__c **)(piVar13 + -2) == System_Collections_Generic_IEnumerator<string>_TypeInfo) {
						puVar6 = (undefined8 *)(lVar11 + (long)*piVar13 * 0x10 + 0x138);
						goto LAB_049b1b08;
					}
					uVar12 = uVar12 - 1;
					piVar13 = piVar13 + 4;
				} while (uVar12 != 0);
			}
			puVar6 = (undefined8 *) func_0x025e35b8(plVar5,System_Collections_Generic_IEnumerator<string>_TypeInfo,0);
		LAB_049b1b08:
			pSVar7 = (*(code *)*puVar6)(plVar5,puVar6[1]);
			lVar11 = *plVar5;
			uVar12 = (ulong)*(ushort *)(lVar11 + 0x12e);
			if (uVar12 != 0) {
				piVar13 = (int *)(*(long *)(lVar11 + 0xb0) + 8);
				do {
					if (*(System_Collections_IEnumerator_c **)(piVar13 + -2) == System_Collections_IEnumerator_TypeInfo) {
						puVar6 = (undefined8 *)(lVar11 + (long)*piVar13 * 0x10 + 0x138);
						goto LAB_049b1b64;
					}
					uVar12 = uVar12 - 1;
					piVar13 = piVar13 + 4;
				} while (uVar12 != 0);
			}
			puVar6 = (undefined8 *)func_0x025e35b8(plVar5,System_Collections_IEnumerator_TypeInfo,0);
		LAB_049b1b64:
			uVar12 = (*(code *)*puVar6)(plVar5,puVar6[1]);
			if ((uVar12 & 1) != 0) {
				__this_00 = FUN_049c1b84(0x10,0);
				System_Text_StringBuilder.Append(__this_00,pSVar7);
				do {
					System_Text_StringBuilder.Append(__this_00,pSVar3);
					lVar11 = *plVar5;
					uVar12 = (ulong)*(ushort *)(lVar11 + 0x12e);
					if (uVar12 != 0) {
						piVar13 = (int *)(*(long *)(lVar11 + 0xb0) + 8);
						do {
							if (*(System_Collections_Generic_IEnumerator_string__c **)(piVar13 + -2) == System_Collections_Generic_IEnumerator<string>_TypeInfo) {
								puVar6 = (undefined8 *)(lVar11 + (long)*piVar13 * 0x10 + 0x138);
								goto LAB_049b1bf4;
							}
							uVar12 = uVar12 - 1;
							piVar13 = piVar13 + 4;
						} while (uVar12 != 0);
					}
					puVar6 = (undefined8 *) func_0x025e35b8(plVar5,System_Collections_Generic_IEnumerator<string>_TypeInfo,0);
		LAB_049b1bf4:
					pSVar7 = (*(code *)*puVar6)(plVar5,puVar6[1]);
					System_Text_StringBuilder.Append(__this_00,pSVar7);
					lVar11 = *plVar5;
					uVar12 = (ulong)*(ushort *)(lVar11 + 0x12e);
					if (uVar12 != 0) {
						piVar13 = (int *)(*(long *)(lVar11 + 0xb0) + 8);
						do {
							if (*(System_Collections_IEnumerator_c **)(piVar13 + -2) == System_Collections_IEnumerator_TypeInfo) {
								puVar6 = (undefined8 *)(lVar11 + (long)*piVar13 * 0x10 + 0x138);
								goto LAB_049b1c5c;
							}
							uVar12 = uVar12 - 1;
							piVar13 = piVar13 + 4;
						} while (uVar12 != 0);
					}
					puVar6 = (undefined8 *)func_0x025e35b8(plVar5,System_Collections_IEnumerator_TypeInfo,0);
		LAB_049b1c5c:
					uVar12 = (*(code *)*puVar6)(plVar5,puVar6[1]);
				} while ((uVar12 & 1) != 0);
				pSVar7 = FUN_049c1ce0(__this_00,0);
				goto LAB_049b1c98;
			}
			if (pSVar7 != null) goto LAB_049b1c98;
		}
		pSVar7 = string.Empty;
		LAB_049b1c98:
		if (plVar5 != (long *)0x0) {
			lVar11 = *plVar5;
			uVar12 = (ulong)*(ushort *)(lVar11 + 0x12e);
			if (uVar12 != 0) {
				piVar13 = (int *)(*(long *)(lVar11 + 0xb0) + 8);
				do {
					if (*(System_IDisposable_c **)(piVar13 + -2) == System_IDisposable_TypeInfo) {
						puVar6 = (undefined8 *)(lVar11 + (long)*piVar13 * 0x10 + 0x138);
						goto LAB_049b1cec;
					}
					uVar12 = uVar12 - 1;
					piVar13 = piVar13 + 4;
				} while (uVar12 != 0);
			}
			puVar6 = (undefined8 *)func_0x025e35b8(plVar5,System_IDisposable_TypeInfo,0);
		LAB_049b1cec:
			(*(code *)*puVar6)(plVar5,puVar6[1]);
		}
		return pSVar7;
	}

	public void .ctor()
	{
		this.lastHash = -0x80000000;
		this.previewVersion = -0x80000000;
		this.storeVersion = -0x80000000;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}
}

