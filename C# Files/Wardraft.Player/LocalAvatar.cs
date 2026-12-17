// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Player
[DefaultExecutionOrder(1100)]
public sealed class LocalAvatar : MonoBehaviour // TypeDefIndex: 221
{
	// Fields
	[CompilerGenerated]
	private static LocalAvatar <Instance>k__BackingField; // 0x0
	public static ILocalAvatarLink Link; // 0x8
	[CompilerGenerated]
	private GameObject <Model>k__BackingField; // 0x20
	[CompilerGenerated]
	private PlayerModelRig <Rig>k__BackingField; // 0x28
	private SkinnedMeshRenderer[] mine; // 0x30
	private SkinnedMeshRenderer[] theirs; // 0x38
	private GameObject hookedNet; // 0x40
	private LocalHandInput input; // 0x48
	private FirstPersonVisibility visibility; // 0x50
	private MaterialPropertyBlock block; // 0x58
	private bool sourcesSet; // 0x60
	private int cosmeticsVersion; // 0x64
	private float nextTry; // 0x68
	private bool handsCollapsed; // 0x6C
	private Vector3 leftHandScale; // 0x70
	private Vector3 rightHandScale; // 0x7C
	private Vector3 leftHandPos; // 0x88
	private Vector3 rightHandPos; // 0x94
	private const float CollapsedHandPullBack = 0.6;
	private bool handsMaterialHidden; // 0xA0
	private Material[][] savedMaterials; // 0xA8
	private static Material handsHiddenMat; // 0x10
	public static bool ForceHidden; // 0x18

	// Properties
	public static LocalAvatar Instance { get; set; }
	public GameObject Model { get; set; }
	public PlayerModelRig Rig { get; set; }
	public IReadOnlyList<SkinnedMeshRenderer> Renderers { get; }

	// Methods

	[CompilerGenerated]
	public static LocalAvatar get_Instance()
	{
		return Wardraft_Player_LocalAvatar._Instance_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Instance(LocalAvatar value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Player_LocalAvatar_StaticFields *pWVar4;

		Wardraft_Player_LocalAvatar._Instance_k__BackingField = value;
		pWVar4 = Wardraft_Player_LocalAvatar_TypeInfo.static_fields;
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

	[CompilerGenerated]
	public GameObject get_Model()
	{
		return this._Model_k__BackingField;
	}

	[CompilerGenerated]
	private void set_Model(GameObject value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		UnityEngine_GameObject_o **ppUVar4;

		ppUVar4 = &this._Model_k__BackingField;
		*ppUVar4 = value;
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

	[CompilerGenerated]
	public PlayerModelRig get_Rig()
	{
		return this._Rig_k__BackingField;
	}

	[CompilerGenerated]
	private void set_Rig(PlayerModelRig value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Player_PlayerModelRig_o **ppWVar4;

		ppWVar4 = &this._Rig_k__BackingField;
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

	[RuntimeInitializeOnLoadMethod(0)]
	private static void Install()
	{
		MethodInfo *pMVar1;
		bool bVar2;
		UnityEngine_Object_o *target;
		System_Type_o *pSVar3;
		undefined8 uVar4;
		long lVar5;
		long lVar6;
		longlong *plVar7;
		Wardraft_Player_LocalAvatar_o *x;
		long lVar8;
		System_RuntimeTypeHandle_o handle;

		x = Wardraft_Player_LocalAvatar._Instance_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar2) {
			return;
		}
		target = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
		UnityEngine_GameObject.ctor(target,"[LocalAvatar]");
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		UnityEngine_Object.DontDestroyOnLoad(target);
		pMVar1 = Method_UnityEngine_GameObject_AddComponent<LocalAvatar>__;
		plVar7 = *(longlong **)(Method_UnityEngine_GameObject_AddComponent<LocalAvatar>__ + 0x38);
		if (plVar7 == (longlong *)0x0) {
			func_0x02600a0c(&System_Type_TypeInfo);
			plVar7 = *(longlong **)(pMVar1 + 0x38);
			if (plVar7 == (longlong *)0x0) {
				func_0x025e3510(pMVar1);
				plVar7 = *(longlong **)(pMVar1 + 0x38);
			}
		}
		handle.value = *plVar7;
		if ((System_Type_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar3 = System_Type.GetTypeFromHandle(handle);
		uVar4 = FUN_054637c4(target,pSVar3,0);
		lVar6 = *(long *)(*(long *)(pMVar1 + 0x38) + 8);
		if ((*(byte *)(lVar6 + 0x135) & 1) == 0) {
			lVar6 = func_0x025e34b4(lVar6);
		}
		lVar6 = func_0x02600b70(uVar4,lVar6);
		lVar8 = *(long *)(*(long *)(pMVar1 + 0x38) + 8);
		if ((*(byte *)(lVar8 + 0x135) & 1) == 0) {
			lVar8 = func_0x025e34b4(lVar8);
		}
		if ((lVar6 != 0) && (lVar5 = func_0x02600b70(lVar6,lVar8), lVar5 == 0)) {
			ThrowInvalidCastException(lVar6,lVar8);
		}
		return;
	}

	private void Awake()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Player_LocalAvatar_StaticFields *pWVar4;
		MethodInfo *extraout_x1;

		Wardraft_Player_LocalAvatar._Instance_k__BackingField = this;
		pWVar4 = Wardraft_Player_LocalAvatar_TypeInfo.static_fields;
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

	private void OnDestroy()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Player_LocalAvatar_StaticFields *pWVar4;
		MethodInfo *extraout_x1;
		Wardraft_Player_LocalAvatar_o *x;

		x = Wardraft_Player_LocalAvatar._Instance_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Equality(x,this);
		if (bVar3) {
			Wardraft_Player_LocalAvatar._Instance_k__BackingField = 0x0;
			pWVar4 = Wardraft_Player_LocalAvatar_TypeInfo.static_fields;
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
		return;
	}

	private bool Build()
	{
		uint uVar1;
		byte bVar2;
		byte bVar3;
		bool bVar4;
		bool bVar5;
		bool bVar6;
		UnityEngine_Object_o *pUVar7;
		UnityEngine_Transform_o *pUVar8;
		UnityEngine_Transform_o *parent;
		UnityEngine_GameObject_o *original;
		UnityEngine_Object_o *__this_00;
		System_Object_array *pSVar9;
		Wardraft_Player_PlayerModelRig_o *pWVar10;
		Wardraft_Player_LocalHandInput_o *pWVar11;
		Wardraft_Player_FirstPersonVisibility_o *pWVar12;
		UnityEngine_SkinnedMeshRenderer_array *pUVar13;
		ulong uVar14;
		UnityEngine_Object_c *pUVar15;
		UnityEngine_SkinnedMeshRenderer_array **ppUVar16;
		UnityEngine_SkinnedMeshRenderer_o *__this_01;
		uint uVar17;
		UnityEngine_Transform_o *pUVar18;
		Wardraft_Player_LocalHandInput_o **ppWVar19;
		UnityEngine_Object_o *x;
		int iVar20;
		ulong uVar21;

		pUVar7 =  UnityEngine_Resources.Load<object>("PhotonVR/Player", Method_UnityEngine_Resources_Load<GameObject>__);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar4 = UnityEngine_Object.op_Inequality(pUVar7,null);
		pUVar18 = 0x0;
		if (bVar4) {
			if ((pUVar7 == null) || (pUVar18 = UnityEngine_GameObject.get_transform(pUVar7), pUVar18 == null)) goto LAB_02ab40e8;
			pUVar18 = UnityEngine_Transform.Find(pUVar18,"PlayerModel");
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar4 = UnityEngine_Object.op_Equality(pUVar18,null);
		if (!bVar4) {
			pUVar7 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
			UnityEngine_GameObject.ctor(pUVar7,"AvatarHolder");
			if (pUVar7 != null) {
				UnityEngine_GameObject.SetActive(pUVar7,false);
				pUVar8 = UnityEngine_GameObject.get_transform(pUVar7);
				parent = UnityEngine_Component.get_transform(this);
				if ((pUVar8 != null) && (UnityEngine_Transform.SetParent(pUVar8,parent,false), pUVar18 != null)) {
					original = UnityEngine_Component.get_gameObject(pUVar18);
					pUVar18 = UnityEngine_GameObject.get_transform(pUVar7);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					__this_00 =  UnityEngine_Object.Instantiate<object>(original,pUVar18,  Method_UnityEngine_Object_Instantiate<GameObject>__);
					if (__this_00 != null) {
						UnityEngine_Object.set_name(__this_00,"LocalAvatarModel");
						iVar20 = 0;
						do {
							pSVar9 = UnityEngine_GameObject.GetComponentsInChildren<object>(__this_00,true,  Method_UnityEngine_GameObject_GetComponentsInChildren<Component>__);
							if (pSVar9 == null) goto LAB_02ab40e8;
							if ((int)pSVar9.Length < 1) {
								bVar6 = false;
							}
							else {
								bVar6 = false;
								uVar21 = 0;
								uVar14 = pSVar9.Length & 0xffffffff;
								do {
									if (uVar14 <= uVar21) goto LAB_02ab40e4;
									x = pSVar9[uVar21];
									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									bVar5 = UnityEngine_Object.op_Equality(x,null);
									if (!bVar5) {
										if (x != null) {
											pUVar15 = x.klass;
											bVar2 = (pUVar15._2).naturalAligment;
											bVar3 = (UnityEngine_Transform_TypeInfo._2).naturalAligment;
											if ((((((bVar3 <= bVar2) && ((pUVar15._2).typeHierarchy[(ulong)bVar3 - 1] == UnityEngine_Transform_TypeInfo)) || ((bVar3 = (Wardraft_Player_PlayerModelRig_TypeInfo._2).naturalAligment, bVar3 <= bVar2 && ((pUVar15._2).typeHierarchy[(ulong)bVar3 - 1] == Wardraft_Player_PlayerModelRig_TypeInfo)))) || ((bVar3 = (Wardraft_Player_LocalHandInput_TypeInfo._2).naturalAligment, bVar3 <= bVar2 && ((pUVar15._2).typeHierarchy[(ulong)bVar3 - 1] == Wardraft_Player_LocalHandInput_TypeInfo)))) || ((bVar3 = (Wardraft_Player_FirstPersonVisibility_TypeInfo._2). naturalAligment, bVar3 <= bVar2 && ((pUVar15._2).typeHierarchy[(ulong)bVar3 - 1] == Wardraft_Player_FirstPersonVisibility_TypeInfo)))) || (((bVar3 = (UnityEngine_Renderer_TypeInfo._2).naturalAligment, bVar3 <= bVar2 && ((pUVar15._2).typeHierarchy[(ulong)bVar3 - 1] == UnityEngine_Renderer_TypeInfo)) || (pUVar15 == UnityEngine_MeshFilter_TypeInfo)))) goto LAB_02ab3ea8;
										}
										if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										UnityEngine_Object.DestroyImmediate(x);
										bVar6 = true;
									}
		LAB_02ab3ea8:
									uVar1 = (uint)pSVar9.Length;
									uVar14 = (ulong)uVar1;
									uVar21 = uVar21 + 1;
								} while ((long)uVar21 < (long)(int)uVar1);
							}
							iVar20 = iVar20 + 1;
						} while ((iVar20 != 8) && (bVar6));
						pUVar18 = UnityEngine_GameObject.get_transform(__this_00);
						pUVar8 = UnityEngine_Component.get_transform(this);
						if (pUVar18 != null) {
							UnityEngine_Transform.SetParent(pUVar18,pUVar8,false);
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							UnityEngine_Object.Destroy(pUVar7);
							this._Model_k__BackingField = __this_00;
							func_0x026009b8(&this._Model_k__BackingField,__this_00);
							pWVar10 =  UnityEngine_GameObject.GetComponent<object>(__this_00,  Method_UnityEngine_GameObject_GetComponent<PlayerModelRig>__);
							this._Rig_k__BackingField = pWVar10;
							func_0x026009b8();
							pWVar11 =  UnityEngine_GameObject.GetComponent<object>(__this_00,  Method_UnityEngine_GameObject_GetComponent<LocalHandInput>__);
							ppWVar19 = &this.input;
							*ppWVar19 = pWVar11;
							func_0x026009b8(ppWVar19,pWVar11);
							pWVar12 =  UnityEngine_GameObject.GetComponent<object>(__this_00,  Method_UnityEngine_GameObject_GetComponent<FirstPersonVisibility>__);
							this.visibility = pWVar12;
							func_0x026009b8();
							pUVar13 =  UnityEngine_GameObject.GetComponentsInChildren<object>(__this_00,true,  Method_UnityEngine_GameObject_GetComponentsInChildren<SkinnedMeshRenderer>__);
							ppUVar16 = &this.mine;
							*ppUVar16 = pUVar13;
							func_0x026009b8(ppUVar16,pUVar13);
							pUVar13 = *ppUVar16;
							if (pUVar13 != null) {
								uVar1 = (uint)pUVar13.Length;
								if (0 < (int)uVar1) {
									uVar17 = 0;
									do {
										if (uVar1 <= uVar17) {
		LAB_02ab40e4:
											ThrowIndexOutOfRangeException();
										}
										__this_01 = pUVar13[(int)uVar17];
										if (__this_01 == null) goto LAB_02ab40e8;
										UnityEngine_SkinnedMeshRenderer.set_updateWhenOffscreen(__this_01,false);
										UnityEngine_SkinnedMeshRenderer.set_skinnedMotionVectors(__this_01,false);
										uVar1 = (uint)pUVar13.Length;
										uVar17 = uVar17 + 1;
									} while ((int)uVar17 < (int)uVar1);
								}
								pWVar11 = *ppWVar19;
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar6 = UnityEngine_Object.op_Inequality(pWVar11,null);
								if (bVar6) {
									if (*ppWVar19 == null) goto LAB_02ab40e8;
									UnityEngine_Behaviour.set_enabled(*ppWVar19,false);
								}
								UnityEngine_GameObject.SetActive(__this_00,true);
								goto LAB_02ab40bc;
							}
						}
					}
				}
			}
		LAB_02ab40e8:
			ThrowNullReferenceException();
		}
		if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		UnityEngine_Debug.LogError("[LocalAvatar] PhotonVR/Player prefab / PlayerModel not found.");
		UnityEngine_Behaviour.set_enabled(this,false);
		LAB_02ab40bc:
		return (bool)(~bVar4 & 1);
	}

	private bool TrySources()
	{
		bool bVar1;
		UnityEngine_Object_o *pUVar2;
		UnityEngine_Transform_o *head;
		UnityEngine_Transform_o *left;
		UnityEngine_Component_o *pUVar3;
		Wardraft_Interaction_HandGrabber_o *leftHand;
		Wardraft_Interaction_HandGrabber_o *rightHand;
		UnityEngine_Camera_o *playerCamera;
		UnityEngine_Transform_o *in_x3;
		Wardraft_Player_ILocalAvatarLink_c *pWVar4;
		ulong uVar5;
		int *piVar6;
		Wardraft_Player_ILocalAvatarLink_o *pWVar7;
		Wardraft_Player_PlayerModelRig_o *pWVar8;
		Wardraft_Player_LocalHandInput_o *pWVar9;
		Wardraft_Player_FirstPersonVisibility_o *pWVar10;

		pWVar7 = Wardraft_Player_LocalAvatar.Link;
		if (pWVar7 == null) {
			return false;
		}
		pWVar4 = pWVar7.klass;
		uVar5 = (ulong)*(ushort *)(pWVar4 + 0x12e);
		if (uVar5 != 0) {
			piVar6 = (int *)(*(long *)(pWVar4 + 0xb0) + 8);
			do {
				if (*(Wardraft_Player_ILocalAvatarLink_c **)(piVar6 + -2) == Wardraft_Player_ILocalAvatarLink_TypeInfo) {
					pWVar4 = pWVar4 + (long)*piVar6 * 0x10 + 0x138;
					goto LAB_02ab41fc;
				}
				uVar5 = uVar5 - 1;
				piVar6 = piVar6 + 4;
			} while (uVar5 != 0);
		}
		pWVar4 =  func_0x025e35b8(pWVar7,Wardraft_Player_ILocalAvatarLink_TypeInfo,0);
		LAB_02ab41fc:
		pUVar2 = (**(code **)pWVar4)(pWVar7,*(undefined8 *)(pWVar4 + 8));
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Equality(pUVar2,null);
		if (bVar1) {
			return false;
		}
		pWVar4 = pWVar7.klass;
		uVar5 = (ulong)*(ushort *)(pWVar4 + 0x12e);
		if (uVar5 != 0) {
			piVar6 = (int *)(*(long *)(pWVar4 + 0xb0) + 8);
			do {
				if (*(Wardraft_Player_ILocalAvatarLink_c **)(piVar6 + -2) == Wardraft_Player_ILocalAvatarLink_TypeInfo) {
					pWVar4 = pWVar4 + (long)(*piVar6 + 1) * 0x10 + 0x138;
					goto LAB_02ab4284;
				}
				uVar5 = uVar5 - 1;
				piVar6 = piVar6 + 4;
			} while (uVar5 != 0);
		}
		pWVar4 =  func_0x025e35b8(pWVar7,Wardraft_Player_ILocalAvatarLink_TypeInfo,1);
		LAB_02ab4284:
		pUVar2 = (**(code **)pWVar4)(pWVar7,*(undefined8 *)(pWVar4 + 8));
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Equality(pUVar2,null);
		if (bVar1) {
			return false;
		}
		pWVar4 = pWVar7.klass;
		uVar5 = (ulong)*(ushort *)(pWVar4 + 0x12e);
		if (uVar5 != 0) {
			piVar6 = (int *)(*(long *)(pWVar4 + 0xb0) + 8);
			do {
				if (*(Wardraft_Player_ILocalAvatarLink_c **)(piVar6 + -2) == Wardraft_Player_ILocalAvatarLink_TypeInfo) {
					pWVar4 = pWVar4 + (long)(*piVar6 + 2) * 0x10 + 0x138;
					goto LAB_02ab430c;
				}
				uVar5 = uVar5 - 1;
				piVar6 = piVar6 + 4;
			} while (uVar5 != 0);
		}
		pWVar4 =  func_0x025e35b8(pWVar7,Wardraft_Player_ILocalAvatarLink_TypeInfo,2);
		LAB_02ab430c:
		pUVar2 = (**(code **)pWVar4)(pWVar7,*(undefined8 *)(pWVar4 + 8));
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Equality(pUVar2,null);
		if (bVar1) {
			return false;
		}
		pWVar8 = this._Rig_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar8,null);
		if (bVar1) {
			pWVar4 = pWVar7.klass;
			pWVar8 = this._Rig_k__BackingField;
			uVar5 = (ulong)*(ushort *)(pWVar4 + 0x12e);
			if (uVar5 != 0) {
				piVar6 = (int *)(*(long *)(pWVar4 + 0xb0) + 8);
				do {
					if (*(Wardraft_Player_ILocalAvatarLink_c **)(piVar6 + -2) == Wardraft_Player_ILocalAvatarLink_TypeInfo) {
						pWVar4 = pWVar4 + (long)*piVar6 * 0x10 + 0x138;
						goto LAB_02ab43d8;
					}
					uVar5 = uVar5 - 1;
					piVar6 = piVar6 + 4;
				} while (uVar5 != 0);
			}
			pWVar4 =  func_0x025e35b8(pWVar7,Wardraft_Player_ILocalAvatarLink_TypeInfo,0);
		LAB_02ab43d8:
			head = (**(code **)pWVar4)(pWVar7,*(undefined8 *)(pWVar4 + 8));
			pWVar4 = pWVar7.klass;
			uVar5 = (ulong)*(ushort *)(pWVar4 + 0x12e);
			if (uVar5 != 0) {
				piVar6 = (int *)(*(long *)(pWVar4 + 0xb0) + 8);
				do {
					if (*(Wardraft_Player_ILocalAvatarLink_c **)(piVar6 + -2) == Wardraft_Player_ILocalAvatarLink_TypeInfo) {
						pWVar4 = pWVar4 + (long)(*piVar6 + 1) * 0x10 + 0x138;
						goto LAB_02ab4438;
					}
					uVar5 = uVar5 - 1;
					piVar6 = piVar6 + 4;
				} while (uVar5 != 0);
			}
			pWVar4 =  func_0x025e35b8(pWVar7,Wardraft_Player_ILocalAvatarLink_TypeInfo,1);
		LAB_02ab4438:
			left = (**(code **)pWVar4)(pWVar7,*(undefined8 *)(pWVar4 + 8));
			pWVar4 = pWVar7.klass;
			uVar5 = (ulong)*(ushort *)(pWVar4 + 0x12e);
			if (uVar5 != 0) {
				piVar6 = (int *)(*(long *)(pWVar4 + 0xb0) + 8);
				do {
					if (*(Wardraft_Player_ILocalAvatarLink_c **)(piVar6 + -2) == Wardraft_Player_ILocalAvatarLink_TypeInfo) {
						pWVar4 = pWVar4 + (long)(*piVar6 + 2) * 0x10 + 0x138;
						goto LAB_02ab4498;
					}
					uVar5 = uVar5 - 1;
					piVar6 = piVar6 + 4;
				} while (uVar5 != 0);
			}
			pWVar4 =  func_0x025e35b8(pWVar7,Wardraft_Player_ILocalAvatarLink_TypeInfo,2);
		LAB_02ab4498:
			in_x3 = (**(code **)pWVar4)(pWVar7,*(undefined8 *)(pWVar4 + 8));
			if (pWVar8 == null) goto LAB_02ab469c;
			Wardraft_Player_PlayerModelRig.SetLocalSources(pWVar8,head,left,in_x3);
		}
		pWVar9 = this.input;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar9,null);
		if (bVar1) {
			pWVar4 = pWVar7.klass;
			pWVar9 = this.input;
			uVar5 = (ulong)*(ushort *)(pWVar4 + 0x12e);
			if (uVar5 != 0) {
				piVar6 = (int *)(*(long *)(pWVar4 + 0xb0) + 8);
				do {
					if (*(Wardraft_Player_ILocalAvatarLink_c **)(piVar6 + -2) == Wardraft_Player_ILocalAvatarLink_TypeInfo) {
						pWVar4 = pWVar4 + (long)(*piVar6 + 1) * 0x10 + 0x138;
						goto LAB_02ab453c;
					}
					uVar5 = uVar5 - 1;
					piVar6 = piVar6 + 4;
				} while (uVar5 != 0);
			}
			pWVar4 =  func_0x025e35b8(pWVar7,Wardraft_Player_ILocalAvatarLink_TypeInfo,1);
		LAB_02ab453c:
			pUVar3 = (**(code **)pWVar4)(pWVar7,*(undefined8 *)(pWVar4 + 8));
			if (pUVar3 == null) goto LAB_02ab469c;
			leftHand =  UnityEngine_Component.GetComponent<object>(pUVar3, Method_UnityEngine_Component_GetComponent<HandGrabber>__);
			pWVar4 = pWVar7.klass;
			uVar5 = (ulong)*(ushort *)(pWVar4 + 0x12e);
			if (uVar5 != 0) {
				piVar6 = (int *)(*(long *)(pWVar4 + 0xb0) + 8);
				do {
					if (*(Wardraft_Player_ILocalAvatarLink_c **)(piVar6 + -2) == Wardraft_Player_ILocalAvatarLink_TypeInfo) {
						pWVar4 = pWVar4 + (long)(*piVar6 + 2) * 0x10 + 0x138;
						goto LAB_02ab45b0;
					}
					uVar5 = uVar5 - 1;
					piVar6 = piVar6 + 4;
				} while (uVar5 != 0);
			}
			pWVar4 =  func_0x025e35b8(pWVar7,Wardraft_Player_ILocalAvatarLink_TypeInfo,2);
		LAB_02ab45b0:
			pUVar3 = (**(code **)pWVar4)(pWVar7,*(undefined8 *)(pWVar4 + 8));
			if ((pUVar3 == null) || (rightHand =  UnityEngine_Component.GetComponent<object>(pUVar3, Method_UnityEngine_Component_GetComponent<HandGrabber>__), pWVar9 == null)) goto LAB_02ab469c;
			in_x3 = 0x0;
			Wardraft_Player_LocalHandInput.Init(pWVar9,leftHand,rightHand);
		}
		pWVar10 = this.visibility;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar10,null);
		if (!bVar1) {
			return true;
		}
		pWVar4 = pWVar7.klass;
		pWVar10 = this.visibility;
		uVar5 = (ulong)*(ushort *)(pWVar4 + 0x12e);
		if (uVar5 != 0) {
			piVar6 = (int *)(*(long *)(pWVar4 + 0xb0) + 8);
			do {
				if (*(Wardraft_Player_ILocalAvatarLink_c **)(piVar6 + -2) == Wardraft_Player_ILocalAvatarLink_TypeInfo) {
					pWVar4 = pWVar4 + (long)*piVar6 * 0x10 + 0x138;
					goto LAB_02ab4660;
				}
				uVar5 = uVar5 - 1;
				piVar6 = piVar6 + 4;
			} while (uVar5 != 0);
		}
		pWVar4 =  func_0x025e35b8(pWVar7,Wardraft_Player_ILocalAvatarLink_TypeInfo,0);
		LAB_02ab4660:
		pUVar3 = (**(code **)pWVar4)(pWVar7,*(undefined8 *)(pWVar4 + 8));
		if ((pUVar3 != null) && (playerCamera =  UnityEngine_Component.GetComponent<object>(pUVar3, Method_UnityEngine_Component_GetComponent<Camera>__), pWVar10 != null)) {
			Wardraft_Player_FirstPersonVisibility.SetFirstPerson(pWVar10,true,playerCamera,in_x3);
			return true;
		}
		LAB_02ab469c:
		ThrowNullReferenceException();
	}

	private void LateUpdate()
	{
		uint uVar1;
		bool bVar2;
		bool bVar3;
		int iVar4;
		UnityEngine_Material_o *pUVar5;
		UnityEngine_Material_o *pUVar6;
		UnityEngine_Material_array *value;
		Wardraft_Player_ArmIK_o *pWVar7;
		System_Action_o *pSVar8;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		Wardraft_Player_ILocalAvatarLink_c *pWVar9;
		UnityEngine_SkinnedMeshRenderer_array *pUVar10;
		UnityEngine_Vector3_StaticFields *pUVar11;
		ulong uVar12;
		int *piVar13;
		UnityEngine_SkinnedMeshRenderer_array *pUVar14;
		UnityEngine_Object_o *pUVar15;
		Wardraft_Player_ILocalAvatarLink_o *pWVar16;
		Wardraft_Player_PlayerModelRig_o *pWVar17;
		UnityEngine_Transform_o *__this_00;
		UnityEngine_GameObject_o *pUVar18;
		UnityEngine_Object_o *pUVar19;
		UnityEngine_Transform_o *__this_01;
		long lVar20;
		float fVar21;
		UnityEngine_Vector3_o UVar22;
		UnityEngine_Vector3_o value_00;
		UnityEngine_Vector3_o value_01;

		pUVar15 = this._Model_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar2 = UnityEngine_Object.op_Equality(pUVar15,null);
		if (bVar2) {
			fVar21 = UnityEngine_Time.get_unscaledTime();
			if (fVar21 < this.nextTry) {
				return;
			}
			fVar21 = UnityEngine_Time.get_unscaledTime();
			this.nextTry = fVar21 + 0.25;
			pWVar16 = Wardraft_Player_LocalAvatar.Link;
			if (pWVar16 == null) {
				return;
			}
			pWVar9 = pWVar16.klass;
			uVar12 = (ulong)*(ushort *)(pWVar9 + 0x12e);
			if (uVar12 != 0) {
				piVar13 = (int *)(*(long *)(pWVar9 + 0xb0) + 8);
				do {
					if (*(Wardraft_Player_ILocalAvatarLink_c **)(piVar13 + -2) == Wardraft_Player_ILocalAvatarLink_TypeInfo) {
						pWVar9 = pWVar9 + (long)*piVar13 * 0x10 + 0x138;
						goto LAB_02ab47b0;
					}
					uVar12 = uVar12 - 1;
					piVar13 = piVar13 + 4;
				} while (uVar12 != 0);
			}
			pWVar9 =  func_0x025e35b8(pWVar16,Wardraft_Player_ILocalAvatarLink_TypeInfo,0);
		LAB_02ab47b0:
			pUVar15 = (**(code **)pWVar9)(pWVar16,*(undefined8 *)(pWVar9 + 8));
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar2 = UnityEngine_Object.op_Equality(pUVar15,null);
			if (bVar2) {
				return;
			}
			bVar2 = Wardraft_Player_LocalAvatar.Build(this,method_00);
			if (!bVar2) {
				return;
			}
		}
		if (this.sourcesSet == false) {
			fVar21 = UnityEngine_Time.get_unscaledTime();
			if (fVar21 < this.nextTry) {
				return;
			}
			fVar21 = UnityEngine_Time.get_unscaledTime();
			this.nextTry = fVar21 + 0.25;
			bVar2 = Wardraft_Player_LocalAvatar.TrySources(this,method_01);
			this.sourcesSet = bVar2;
			if (!bVar2) {
				return;
			}
		}
		pWVar16 = Wardraft_Player_LocalAvatar.Link;
		if (pWVar16 == null) {
			return;
		}
		pWVar9 = pWVar16.klass;
		uVar12 = (ulong)*(ushort *)(pWVar9 + 0x12e);
		if (uVar12 != 0) {
			piVar13 = (int *)(*(long *)(pWVar9 + 0xb0) + 8);
			do {
				if (*(Wardraft_Player_ILocalAvatarLink_c **)(piVar13 + -2) == Wardraft_Player_ILocalAvatarLink_TypeInfo) {
					pWVar9 = pWVar9 + (long)(*piVar13 + 4) * 0x10 + 0x138;
					goto LAB_02ab48bc;
				}
				uVar12 = uVar12 - 1;
				piVar13 = piVar13 + 4;
			} while (uVar12 != 0);
		}
		pWVar9 =  func_0x025e35b8(pWVar16,Wardraft_Player_ILocalAvatarLink_TypeInfo,4);
		LAB_02ab48bc:
		iVar4 = (**(code **)pWVar9)(pWVar16,*(undefined8 *)(pWVar9 + 8));
		if (iVar4 != this.cosmeticsVersion) {
			pWVar9 = pWVar16.klass;
			uVar12 = (ulong)*(ushort *)(pWVar9 + 0x12e);
			if (uVar12 != 0) {
				piVar13 = (int *)(*(long *)(pWVar9 + 0xb0) + 8);
				do {
					if (*(Wardraft_Player_ILocalAvatarLink_c **)(piVar13 + -2) == Wardraft_Player_ILocalAvatarLink_TypeInfo) {
						pWVar9 = pWVar9 + (long)(*piVar13 + 4) * 0x10 + 0x138;
						goto LAB_02ab4924;
					}
					uVar12 = uVar12 - 1;
					piVar13 = piVar13 + 4;
				} while (uVar12 != 0);
			}
			pWVar9 =  func_0x025e35b8(pWVar16,Wardraft_Player_ILocalAvatarLink_TypeInfo,4);
		LAB_02ab4924:
			iVar4 = (**(code **)pWVar9)(pWVar16,*(undefined8 *)(pWVar9 + 8));
			this.cosmeticsVersion = iVar4;
			pWVar9 = pWVar16.klass;
			pUVar18 = this._Model_k__BackingField;
			uVar12 = (ulong)*(ushort *)(pWVar9 + 0x12e);
			if (uVar12 != 0) {
				piVar13 = (int *)(*(long *)(pWVar9 + 0xb0) + 8);
				do {
					if (*(Wardraft_Player_ILocalAvatarLink_c **)(piVar13 + -2) == Wardraft_Player_ILocalAvatarLink_TypeInfo) {
						pWVar9 = pWVar9 + (long)(*piVar13 + 5) * 0x10 + 0x138;
						goto LAB_02ab4988;
					}
					uVar12 = uVar12 - 1;
					piVar13 = piVar13 + 4;
				} while (uVar12 != 0);
			}
			pWVar9 =  func_0x025e35b8(pWVar16,Wardraft_Player_ILocalAvatarLink_TypeInfo,5);
		LAB_02ab4988:
			(**(code **)pWVar9)(pWVar16,pUVar18,*(undefined8 *)(pWVar9 + 8));
		}
		pWVar9 = pWVar16.klass;
		uVar12 = (ulong)*(ushort *)(pWVar9 + 0x12e);
		if (uVar12 != 0) {
			piVar13 = (int *)(*(long *)(pWVar9 + 0xb0) + 8);
			do {
				if (*(Wardraft_Player_ILocalAvatarLink_c **)(piVar13 + -2) == Wardraft_Player_ILocalAvatarLink_TypeInfo) {
					pWVar9 = pWVar9 + (long)(*piVar13 + 3) * 0x10 + 0x138;
					goto LAB_02ab49e8;
				}
				uVar12 = uVar12 - 1;
				piVar13 = piVar13 + 4;
			} while (uVar12 != 0);
		}
		pWVar9 =  func_0x025e35b8(pWVar16,Wardraft_Player_ILocalAvatarLink_TypeInfo,3);
		LAB_02ab49e8:
		pUVar15 = (**(code **)pWVar9)(pWVar16,*(undefined8 *)(pWVar9 + 8));
		pUVar19 = this.hookedNet;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		method_02 = 0x0;
		bVar2 = UnityEngine_Object.op_Inequality(pUVar15,pUVar19);
		if (bVar2) {
			Wardraft_Player_LocalAvatar.Hook(this,pUVar15,method_02);
		}
		if (this.theirs != null) {
			pUVar15 = this.hookedNet;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			method_02 = 0x0;
			bVar2 = UnityEngine_Object.op_Equality(pUVar15,null);
			if (!bVar2) {
				pUVar10 = this.mine;
				if (pUVar10 != null) {
					lVar20 = 4;
					do {
						uVar1 = (uint)pUVar10.Length;
						uVar12 = lVar20 - 4;
						if ((long)(int)uVar1 <= (long)uVar12) goto LAB_02ab4c68;
						if (uVar1 <= uVar12) goto LAB_02ab4c80;
						pUVar14 = this.theirs;
						if (pUVar14 == null) break;
						if ((uint)pUVar14.Length <= uVar12) goto LAB_02ab4c80;
						pUVar15 = pUVar10[lVar20 + -4];
						pUVar19 = pUVar14[lVar20 + -4];
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						method_02 = 0x0;
						bVar2 = UnityEngine_Object.op_Equality(pUVar15,null);
						if (!bVar2) {
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							method_02 = 0x0;
							bVar2 = UnityEngine_Object.op_Equality(pUVar19,null);
							if (bVar2) {
								if (pUVar15 == null) break;
								bVar2 = UnityEngine_Renderer.get_forceRenderingOff(pUVar15);
								if (bVar2) {
									method_02 = 0x0;
									UnityEngine_Renderer.set_forceRenderingOff(pUVar15,false);
								}
							}
							else {
								if (pUVar19 == null) break;
								bVar2 = UnityEngine_Renderer.get_enabled(pUVar19);
								if (bVar2) {
									UnityEngine_Renderer.set_enabled(pUVar19,false);
								}
								bVar2 = UnityEngine_Renderer.get_forceRenderingOff(pUVar19);
								if (pUVar15 == null) break;
								bVar3 = UnityEngine_Renderer.get_forceRenderingOff(pUVar15);
								if (bVar2 != bVar3) {
									UnityEngine_Renderer.set_forceRenderingOff(pUVar15,bVar2);
								}
								if (this.handsMaterialHidden == false) {
									pUVar5 = UnityEngine_Renderer.get_sharedMaterial(pUVar15);
									pUVar6 = UnityEngine_Renderer.get_sharedMaterial(pUVar19);
									if (pUVar5 != pUVar6) {
										value = UnityEngine_Renderer.get_sharedMaterials(pUVar19);
										UnityEngine_Renderer.set_sharedMaterials(pUVar15,value);
									}
								}
								UnityEngine_Renderer.GetPropertyBlock(pUVar19,this.block);
								method_02 = 0x0;
								UnityEngine_Renderer.SetPropertyBlock(pUVar15,this.block);
							}
						}
						pUVar10 = this.mine;
						lVar20 = lVar20 + 1;
					} while (pUVar10 != null);
				}
				goto LAB_02ab4c64;
			}
		}
		pUVar10 = this.mine;
		if (pUVar10 != null) {
			uVar12 = 0;
			do {
				uVar1 = (uint)pUVar10.Length;
				if ((long)(int)uVar1 <= (long)uVar12) goto LAB_02ab4c68;
				if (uVar1 <= uVar12) {
		LAB_02ab4c80:
					ThrowIndexOutOfRangeException();
				}
				pUVar15 = pUVar10[uVar12];
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				method_02 = 0x0;
				bVar2 = UnityEngine_Object.op_Equality(pUVar15,null);
				if (!bVar2) {
					if (pUVar15 == null) break;
					bVar2 = UnityEngine_Renderer.get_forceRenderingOff(pUVar15);
					if (bVar2) {
						method_02 = 0x0;
						UnityEngine_Renderer.set_forceRenderingOff(pUVar15,false);
					}
				}
				pUVar10 = this.mine;
				uVar12 = uVar12 + 1;
			} while (pUVar10 != null);
		}
		LAB_02ab4c64:
		ThrowNullReferenceException();
		LAB_02ab4c68:
		Wardraft_Player_LocalAvatar.ApplyHandsMaterial(this,Wardraft_Player_LocalAvatar.ForceHidden,method_02);
		pWVar17 = this._Rig_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Equality(pWVar17,null);
		if (bVar2) {
			return;
		}
		if (this._Rig_k__BackingField != null) {
			pWVar7 = Wardraft_Player_PlayerModelRig.Arm(this._Rig_k__BackingField,true);
			if (pWVar7 == null) {
				__this_00 = 0x0;
			}
			else {
				if ((this._Rig_k__BackingField == null) || (pWVar7 = Wardraft_Player_PlayerModelRig.Arm(this._Rig_k__BackingField,true), pWVar7 == null)) goto LAB_02ab5550;
				__this_00 = pWVar7.hand;
			}
			if (this._Rig_k__BackingField != null) {
				pWVar7 = Wardraft_Player_PlayerModelRig.Arm(this._Rig_k__BackingField,false);
				if (pWVar7 == null) {
					__this_01 = 0x0;
				}
				else {
					if ((this._Rig_k__BackingField == null) || (pWVar7 = Wardraft_Player_PlayerModelRig.Arm(this._Rig_k__BackingField,false), pWVar7 == null)) goto LAB_02ab5550;
					__this_01 = pWVar7.hand;
				}
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Object.op_Equality(__this_00,null);
				if (!bVar2) {
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar2 = UnityEngine_Object.op_Equality(__this_01,null);
					if (!bVar2) {
						if (Wardraft_Player_LocalAvatar.ForceHidden != false) {
							if (this.handsCollapsed == false) {
								if (__this_00 == null) goto LAB_02ab5550;
								UVar22 = UnityEngine_Transform.get_localScale(__this_00);
								(this.leftHandScale).x = UVar22.x;
								(this.leftHandScale).y = UVar22.y;
								(this.leftHandScale).z = UVar22.z;
								if (__this_01 == null) goto LAB_02ab5550;
								UVar22 = UnityEngine_Transform.get_localScale(__this_01);
								(this.rightHandScale).x = UVar22.x;
								(this.rightHandScale).y = UVar22.y;
								(this.rightHandScale).z = UVar22.z;
								UVar22 = UnityEngine_Transform.get_localPosition(__this_00);
								(this.leftHandPos).x = UVar22.x;
								(this.leftHandPos).y = UVar22.y;
								(this.leftHandPos).z = UVar22.z;
								UVar22 = UnityEngine_Transform.get_localPosition(__this_01);
								(this.rightHandPos).x = UVar22.x;
								(this.rightHandPos).y = UVar22.y;
								(this.rightHandPos).z = UVar22.z;
								this.handsCollapsed = true;
								pWVar17 = this._Rig_k__BackingField;
								pSVar8 = func_0x02600c80(System_Action_TypeInfo);
								System_Action.ctor(pSVar8,this, (longlong)Method_Wardraft_Player_LocalAvatar_ApplyHandsHidden__);
								if (pWVar17 == null) goto LAB_02ab5550;
								Wardraft_Player_PlayerModelRig.add_Solved(pWVar17,pSVar8);
							}
							else if (__this_00 == null) goto LAB_02ab5550;
							UVar22.z = (this.leftHandPos).z * 0.39999998;
							UVar22.y = (this.leftHandPos).y * 0.39999998;
							UVar22.x = (this.leftHandPos).x * 0.39999998;
							UnityEngine_Transform.set_localPosition(__this_00,UVar22);
							if (__this_01 != null) {
								value_00.z = (this.rightHandPos).z * 0.39999998;
								value_00.y = (this.rightHandPos).y * 0.39999998;
								value_00.x = (this.rightHandPos).x * 0.39999998;
								UnityEngine_Transform.set_localPosition(__this_01,value_00);
								pUVar11 = UnityEngine_Vector3_TypeInfo.static_fields;
								value_01.x = (pUVar11.oneVector).x * 0.0001;
								value_01.y = (pUVar11.oneVector).y * 0.0001;
								value_01.z = (pUVar11.oneVector).z * 0.0001;
								UnityEngine_Transform.set_localScale(__this_00,value_01);
								if (pcRam0000000005e1b368 == (code *)0x0) {
									pcRam0000000005e1b368 = (code *)func_0x026009d0(&UNK_0118733e /* constant table: int[] {1953066581, 1735279993, 778399337, 1851880020} */,0);
								}
								(*pcRam0000000005e1b368)(__this_01,&stack0xffffffffffffffd0);
								return;
							}
							goto LAB_02ab5550;
						}
						if (this.handsCollapsed != false) {
							this.handsCollapsed = false;
							pWVar17 = this._Rig_k__BackingField;
							pSVar8 = func_0x02600c80(System_Action_TypeInfo);
							System_Action.ctor(pSVar8,this, (longlong)Method_Wardraft_Player_LocalAvatar_ApplyHandsHidden__);
							if (((pWVar17 != null) && (Wardraft_Player_PlayerModelRig.remove_Solved(pWVar17,pSVar8), __this_00 != null)) && (UnityEngine_Transform.set_localScale(__this_00,this.leftHandScale), __this_01 != null)) {
								UnityEngine_Transform.set_localScale(__this_01,this.rightHandScale);
								UnityEngine_Transform.set_localPosition(__this_00,this.leftHandPos);
								if (pcRam0000000005e1b338 == (code *)0x0) {
									pcRam0000000005e1b338 = (code *)func_0x026009d0(&UNK_011700f0 /* constant table: int[] {1953066581, 1735279993, 778399337, 1851880020} */,0);
								}
								(*pcRam0000000005e1b338)(__this_01,&stack0xffffffffffffffd0);
								return;
							}
							goto LAB_02ab5550;
						}
					}
				}
				return;
			}
		}
		LAB_02ab5550:
		ThrowNullReferenceException();
	}

	private void ApplyHandsMaterial(bool hide)
	{
		uint uVar1;
		bool bVar2;
		int iVar3;
		UnityEngine_Material_o *pUVar4;
		UnityEngine_Material_array_array *pUVar5;
		UnityEngine_Object_o *x;
		UnityEngine_Mesh_o *__this_00;
		UnityEngine_Material_array *value;
		Il2CppObject *pIVar6;
		long lVar7;
		UnityEngine_Material_array *pUVar8;
		undefined8 uVar9;
		UnityEngine_SkinnedMeshRenderer_array *pUVar10;
		UnityEngine_Material_o **ppUVar11;
		UnityEngine_Object_o *pUVar12;
		UnityEngine_Material_array_array **ppUVar13;
		Il2CppClass *pIVar14;
		ulong uVar15;
		long lVar16;
		long lVar17;

		if ((this.handsMaterialHidden != hide) && (pUVar10 = this.mine, pUVar10 != null)) {
			if (hide) {
				pUVar12 =  Wardraft_Player_LocalAvatar.handsHiddenMat;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Object.op_Equality(pUVar12,null);
				if (bVar2) {
					pUVar4 =  UnityEngine_Resources.Load<object>("Player/M_HandsHidden", Method_UnityEngine_Resources_Load<Material>__);
					ppUVar11 = &Wardraft_Player_LocalAvatar.handsHiddenMat;
					*ppUVar11 = pUVar4;
					func_0x026009b8(ppUVar11,pUVar4);
				}
				pUVar12 =  Wardraft_Player_LocalAvatar.handsHiddenMat;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Object.op_Equality(pUVar12,null);
				if (!bVar2) {
					if (this.mine != null) {
						pUVar5 =  func_0x02600adc(UnityEngine_Material___.TypeInfo,(int)this.mine.Length);
						ppUVar13 = &this.savedMaterials;
						*ppUVar13 = pUVar5;
						func_0x026009b8(ppUVar13,pUVar5);
						pUVar10 = this.mine;
						if (pUVar10 != null) {
							lVar16 = 4;
							lVar17 = 0x20;
							do {
								uVar1 = (uint)pUVar10.Length;
								uVar15 = lVar16 - 4;
								if ((long)(int)uVar1 <= (long)uVar15) goto LAB_02ab5944;
								if (uVar1 <= uVar15) goto LAB_02ab596c;
								pUVar12 = pUVar10[lVar16 + -4];
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar2 = UnityEngine_Object.op_Equality(pUVar12,null);
								if (!bVar2) {
									if (pUVar12 == null) break;
									x =  UnityEngine_SkinnedMeshRenderer.get_sharedMesh(pUVar12);
									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c(UnityEngine_Object_TypeInfo);
									}
									bVar2 = UnityEngine_Object.op_Equality(x,null);
									if (!bVar2) {
										__this_00 = UnityEngine_SkinnedMeshRenderer.get_sharedMesh(pUVar12);
										if (__this_00 == null) break;
										iVar3 = UnityEngine_Mesh.get_subMeshCount(__this_00);
										if (2 < iVar3) {
											value = UnityEngine_Renderer.get_sharedMaterials(pUVar12);
											if (value == null) break;
											pUVar5 = *ppUVar13;
											pIVar6 = System_Array.Clone(value);
											pIVar14 = UnityEngine_Material___TypeInfo;
											if (pUVar5 == null) break;
											if (pIVar6 == null) {
												pUVar8 = 0x0;
											}
											else {
												lVar7 = func_0x02600b70(pIVar6,UnityEngine_Material___TypeInfo);
												if (lVar7 == 0) {
		LAB_02ab597c:
													ThrowInvalidCastException(pIVar6,pIVar14);
												}
												lVar7 = func_0x02600b70(lVar7,(((pUVar5.obj).klass)._1).element_class);
												pIVar14 = UnityEngine_Material___TypeInfo;
												if (lVar7 == 0) goto LAB_02ab5970;
												pUVar8 =  func_0x02600b70(pIVar6,UnityEngine_Material___TypeInfo);
												if (pUVar8 == null) goto LAB_02ab597c;
											}
											if ((uint)pUVar5.Length <= uVar15) {
		LAB_02ab596c:
												ThrowIndexOutOfRangeException();
											}
											pUVar5[lVar16 + -4] = pUVar8;
											func_0x026009b8((long)pUVar5.m_Items + lVar17 + -0x20);
											pUVar4 = Wardraft_Player_LocalAvatar.handsHiddenMat;
											if ((pUVar4 != null) && (lVar7 = func_0x02600b70(pUVar4,(((value.obj).klass)._1).element_class), lVar7 == 0)) {
		LAB_02ab5970:
												uVar9 = func_0x02600cac();
												FUN_02600b5c(uVar9,0);
											}
											if ((int)value.Length == 0) goto LAB_02ab596c;
											value[0] = pUVar4;
											func_0x026009b8(value.m_Items,pUVar4);
											UnityEngine_Renderer.set_sharedMaterials(pUVar12,value);
										}
									}
								}
								pUVar10 = this.mine;
								lVar16 = lVar16 + 1;
								lVar17 = lVar17 + 8;
							} while (pUVar10 != null);
						}
					}
		LAB_02ab5930:
					ThrowNullReferenceException();
				}
			}
			else {
				ppUVar13 = &this.savedMaterials;
				if (*ppUVar13 != null) {
					lVar16 = 4;
					do {
						uVar1 = (uint)pUVar10.Length;
						uVar15 = lVar16 - 4;
						if ((long)(int)uVar1 <= (long)uVar15) {
		LAB_02ab5934:
							*ppUVar13 = 0x0;
							func_0x026009b8(ppUVar13,0);
							goto LAB_02ab5944;
						}
						if (*ppUVar13 == null) break;
						if ((long)(int)(*ppUVar13).Length <= (long)uVar15) goto LAB_02ab5934;
						if (uVar1 <= uVar15) goto LAB_02ab596c;
						pUVar12 = pUVar10[lVar16 + -4];
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar2 = UnityEngine_Object.op_Inequality(pUVar12,null);
						if (bVar2) {
							pUVar5 = *ppUVar13;
							if (pUVar5 == null) break;
							if ((uint)pUVar5.Length <= uVar15) goto LAB_02ab596c;
							if (pUVar5[lVar16 + -4] != null) {
								pUVar10 = this.mine;
								if (pUVar10 == null) break;
								if ((uint)pUVar10.Length <= uVar15) goto LAB_02ab596c;
								if (pUVar10[lVar16 + -4] == null) break;
								UnityEngine_Renderer.set_sharedMaterials(pUVar10[lVar16 + -4], pUVar5[lVar16 + -4]);
							}
						}
						pUVar10 = this.mine;
						lVar16 = lVar16 + 1;
					} while (pUVar10 != null);
					goto LAB_02ab5930;
				}
		LAB_02ab5944:
				this.handsMaterialHidden = hide;
			}
		}
		return;
	}

	private void ApplyHandsHidden()
	{
		bool bVar1;
		Wardraft_Player_ArmIK_o *pWVar2;
		System_Action_o *pSVar3;
		MethodInfo *in_x2;
		UnityEngine_Vector3_StaticFields *pUVar4;
		Wardraft_Player_PlayerModelRig_o *pWVar5;
		UnityEngine_Transform_o *__this_00;
		UnityEngine_Transform_o *__this_01;
		UnityEngine_Vector3_o UVar6;
		UnityEngine_Vector3_o value;
		UnityEngine_Vector3_o value_00;

		Wardraft_Player_LocalAvatar.ApplyHandsMaterial(this,Wardraft_Player_LocalAvatar.ForceHidden,in_x2);
		pWVar5 = this._Rig_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(pWVar5,null);
		if (bVar1) {
			return;
		}
		if (this._Rig_k__BackingField != null) {
			pWVar2 = Wardraft_Player_PlayerModelRig.Arm(this._Rig_k__BackingField,true);
			if (pWVar2 == null) {
				__this_00 = 0x0;
			}
			else {
				if ((this._Rig_k__BackingField == null) || (pWVar2 = Wardraft_Player_PlayerModelRig.Arm(this._Rig_k__BackingField,true), pWVar2 == null)) goto LAB_02ab5550;
				__this_00 = pWVar2.hand;
			}
			if (this._Rig_k__BackingField != null) {
				pWVar2 = Wardraft_Player_PlayerModelRig.Arm(this._Rig_k__BackingField,false);
				if (pWVar2 == null) {
					__this_01 = 0x0;
				}
				else {
					if ((this._Rig_k__BackingField == null) || (pWVar2 = Wardraft_Player_PlayerModelRig.Arm(this._Rig_k__BackingField,false), pWVar2 == null)) goto LAB_02ab5550;
					__this_01 = pWVar2.hand;
				}
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Equality(__this_00,null);
				if (!bVar1) {
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar1 = UnityEngine_Object.op_Equality(__this_01,null);
					if (!bVar1) {
						if (Wardraft_Player_LocalAvatar.ForceHidden != false) {
							if (this.handsCollapsed == false) {
								if (__this_00 == null) goto LAB_02ab5550;
								UVar6 = UnityEngine_Transform.get_localScale(__this_00);
								(this.leftHandScale).x = UVar6.x;
								(this.leftHandScale).y = UVar6.y;
								(this.leftHandScale).z = UVar6.z;
								if (__this_01 == null) goto LAB_02ab5550;
								UVar6 = UnityEngine_Transform.get_localScale(__this_01);
								(this.rightHandScale).x = UVar6.x;
								(this.rightHandScale).y = UVar6.y;
								(this.rightHandScale).z = UVar6.z;
								UVar6 = UnityEngine_Transform.get_localPosition(__this_00);
								(this.leftHandPos).x = UVar6.x;
								(this.leftHandPos).y = UVar6.y;
								(this.leftHandPos).z = UVar6.z;
								UVar6 = UnityEngine_Transform.get_localPosition(__this_01);
								(this.rightHandPos).x = UVar6.x;
								(this.rightHandPos).y = UVar6.y;
								(this.rightHandPos).z = UVar6.z;
								this.handsCollapsed = true;
								pWVar5 = this._Rig_k__BackingField;
								pSVar3 = func_0x02600c80(System_Action_TypeInfo);
								System_Action.ctor(pSVar3,this, (longlong)Method_Wardraft_Player_LocalAvatar_ApplyHandsHidden__);
								if (pWVar5 == null) goto LAB_02ab5550;
								Wardraft_Player_PlayerModelRig.add_Solved(pWVar5,pSVar3);
							}
							else if (__this_00 == null) goto LAB_02ab5550;
							UVar6.z = (this.leftHandPos).z * 0.39999998;
							UVar6.y = (this.leftHandPos).y * 0.39999998;
							UVar6.x = (this.leftHandPos).x * 0.39999998;
							UnityEngine_Transform.set_localPosition(__this_00,UVar6);
							if (__this_01 != null) {
								value.z = (this.rightHandPos).z * 0.39999998;
								value.y = (this.rightHandPos).y * 0.39999998;
								value.x = (this.rightHandPos).x * 0.39999998;
								UnityEngine_Transform.set_localPosition(__this_01,value);
								pUVar4 = UnityEngine_Vector3_TypeInfo.static_fields;
								value_00.x = (pUVar4.oneVector).x * 0.0001;
								value_00.y = (pUVar4.oneVector).y * 0.0001;
								value_00.z = (pUVar4.oneVector).z * 0.0001;
								UnityEngine_Transform.set_localScale(__this_00,value_00);
								if (pcRam0000000005e1b368 == (code *)0x0) {
									pcRam0000000005e1b368 = (code *)func_0x026009d0(&UNK_0118733e /* constant table: int[] {1953066581, 1735279993, 778399337, 1851880020} */,0);
								}
								(*pcRam0000000005e1b368)(__this_01,&stack0xffffffffffffffd0);
								return;
							}
							goto LAB_02ab5550;
						}
						if (this.handsCollapsed != false) {
							this.handsCollapsed = false;
							pWVar5 = this._Rig_k__BackingField;
							pSVar3 = func_0x02600c80(System_Action_TypeInfo);
							System_Action.ctor(pSVar3,this, (longlong)Method_Wardraft_Player_LocalAvatar_ApplyHandsHidden__);
							if (((pWVar5 != null) && (Wardraft_Player_PlayerModelRig.remove_Solved(pWVar5,pSVar3), __this_00 != null)) && (UnityEngine_Transform.set_localScale(__this_00,this.leftHandScale), __this_01 != null)) {
								UnityEngine_Transform.set_localScale(__this_01,this.rightHandScale);
								UnityEngine_Transform.set_localPosition(__this_00,this.leftHandPos);
								if (pcRam0000000005e1b338 == (code *)0x0) {
									pcRam0000000005e1b338 = (code *)func_0x026009d0(&UNK_011700f0 /* constant table: int[] {1953066581, 1735279993, 778399337, 1851880020} */,0);
								}
								(*pcRam0000000005e1b338)(__this_01,&stack0xffffffffffffffd0);
								return;
							}
							goto LAB_02ab5550;
						}
					}
				}
				return;
			}
		}
		LAB_02ab5550:
		ThrowNullReferenceException();
	}

	private void Hook(GameObject net)
	{
		uint uVar1;
		bool bVar2;
		System_Object_array *pSVar3;
		System_String_o *b;
		System_String_o *a;
		undefined8 uVar4;
		UnityEngine_SkinnedMeshRenderer_array *pUVar5;
		ulong uVar6;
		ulong uVar7;
		long lVar8;
		UnityEngine_SkinnedMeshRenderer_array **ppUVar9;
		UnityEngine_Object_o *pUVar10;
		UnityEngine_SkinnedMeshRenderer_o *pUVar11;
		long lVar12;
		ulong uVar13;

		ppUVar9 = &this.theirs;
		pUVar5 = *ppUVar9;
		if (pUVar5 == null) {
		LAB_02ab4e00:
			this.hookedNet = net;
			func_0x026009b8(&this.hookedNet,net);
			this.theirs = 0x0;
			func_0x026009b8(ppUVar9,0);
			if (this.mine == null) {
				return;
			}
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Equality(net,null);
			if (bVar2) {
				pUVar5 = this.mine;
				if (pUVar5 != null) {
					lVar12 = 4;
					do {
						uVar1 = (uint)pUVar5.Length;
						uVar13 = lVar12 - 4;
						if ((long)(int)uVar1 <= (long)uVar13) {
							return;
						}
						if (uVar1 <= uVar13) goto LAB_02ab5158;
						pUVar10 = pUVar5[lVar12 + -4];
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar2 = UnityEngine_Object.op_Inequality(pUVar10,null);
						if (bVar2) {
							pUVar5 = this.mine;
							if (pUVar5 == null) break;
							if ((uint)pUVar5.Length <= uVar13) {
		LAB_02ab5158:
								ThrowIndexOutOfRangeException();
							}
							if (pUVar5[lVar12 + -4] == null) break;
							UnityEngine_Renderer.SetPropertyBlock(pUVar5[lVar12 + -4], 0x0);
						}
						pUVar5 = this.mine;
						lVar12 = lVar12 + 1;
					} while (pUVar5 != null);
				}
			}
			else if (net != null) {
				pSVar3 = UnityEngine_GameObject.GetComponentsInChildren<object>(net,true, Method_UnityEngine_GameObject_GetComponentsInChildren<SkinnedMeshRenderer>__);
				if (this.mine != null) {
					pUVar5 =  func_0x02600adc(UnityEngine_SkinnedMeshRenderer___TypeInfo, (int)this.mine.Length);
					this.theirs = pUVar5;
					func_0x026009b8(ppUVar9,pUVar5);
					pUVar5 = this.mine;
					if (pUVar5 != null) {
						uVar13 = 0;
						do {
							uVar1 = (uint)pUVar5.Length;
							uVar7 = (ulong)uVar1;
							if ((long)(int)uVar1 <= (long)uVar13) {
								if ((int)uVar1 < 1) {
									return;
								}
								lVar12 = 4;
								goto LAB_02ab508c;
							}
							if (uVar7 <= uVar13) goto LAB_02ab5158;
							pUVar10 = pUVar5[uVar13];
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar2 = UnityEngine_Object.op_Equality(pUVar10,null);
							if (!bVar2) {
								pUVar5 = this.mine;
								if (pUVar5 == null) break;
								if ((uint)pUVar5.Length <= uVar13) goto LAB_02ab5158;
								if ((pUVar5[uVar13] == null) || (b = UnityEngine_Object.get_name(pUVar5[uVar13]), pSVar3 == null)) break;
								if (0 < (int)pSVar3.Length) {
									uVar7 = 0;
									uVar6 = pSVar3.Length & 0xffffffff;
									do {
										if (uVar6 <= uVar7) goto LAB_02ab5158;
										pUVar10 = pSVar3[uVar7];
										if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										bVar2 = UnityEngine_Object.op_Inequality(pUVar10,null);
										if (bVar2) {
											if ((uint)pSVar3.Length <= uVar7) goto LAB_02ab5158;
											if (pSVar3[uVar7] == null) goto LAB_02ab507c;
											a = UnityEngine_Object.get_name(pSVar3[uVar7]);
											bVar2 = System_String.op_Equality(a,b);
											if (bVar2) {
												if ((uint)pSVar3.Length <= (uint)uVar7) goto LAB_02ab5158;
												pUVar5 = *ppUVar9;
												if (pUVar5 == null) goto LAB_02ab507c;
												pUVar11 = pSVar3[uVar7];
												if ((uint)pUVar5.Length <= uVar13) goto LAB_02ab5158;
												pUVar5[uVar13] = pUVar11;
												func_0x026009b8(pUVar5.m_Items + uVar13,pUVar11);
												break;
											}
										}
										uVar1 = (uint)pSVar3.Length;
										uVar6 = (ulong)uVar1;
										uVar7 = uVar7 + 1;
									} while ((long)uVar7 < (long)(int)uVar1);
								}
							}
							pUVar5 = this.mine;
							uVar13 = uVar13 + 1;
						} while (pUVar5 != null);
					}
				}
			}
		}
		else {
			lVar12 = 4;
			do {
				uVar1 = (uint)pUVar5.Length;
				uVar13 = lVar12 - 4;
				if ((long)(int)uVar1 <= (long)uVar13) goto LAB_02ab4e00;
				if (uVar1 <= uVar13) goto LAB_02ab5158;
				pUVar10 = pUVar5[lVar12 + -4];
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Object.op_Inequality(pUVar10,null);
				if (bVar2) {
					pUVar5 = *ppUVar9;
					if (pUVar5 == null) break;
					if ((uint)pUVar5.Length <= uVar13) goto LAB_02ab5158;
					if (pUVar5[lVar12 + -4] == null) break;
					UnityEngine_Renderer.set_enabled(pUVar5[lVar12 + -4],true);
				}
				pUVar5 = *ppUVar9;
				lVar12 = lVar12 + 1;
			} while (pUVar5 != null);
		}
		LAB_02ab507c:
		ThrowNullReferenceException();
		LAB_02ab508c:
		uVar13 = lVar12 - 4;
		if (uVar7 <= uVar13) goto LAB_02ab5158;
		pUVar10 = pUVar5[lVar12 + -4];
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Inequality(pUVar10,null);
		if (bVar2) {
			pUVar5 = *ppUVar9;
			if (pUVar5 == null) goto LAB_02ab507c;
			if ((uint)pUVar5.Length <= uVar13) goto LAB_02ab5158;
			pUVar10 = pUVar5[lVar12 + -4];
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Equality(pUVar10,null);
			if (bVar2) {
				pUVar5 = this.mine;
				if (pUVar5 == null) goto LAB_02ab507c;
				if ((uint)pUVar5.Length <= uVar13) goto LAB_02ab5158;
				if (pUVar5[lVar12 + -4] == null) goto LAB_02ab507c;
				UnityEngine_Renderer.SetPropertyBlock(pUVar5[lVar12 + -4], 0x0);
			}
		}
		pUVar5 = this.mine;
		if (pUVar5 == null) goto LAB_02ab507c;
		uVar1 = (uint)pUVar5.Length;
		uVar7 = (ulong)uVar1;
		lVar8 = lVar12 + -3;
		lVar12 = lVar12 + 1;
		if ((int)uVar1 <= lVar8) {
			return;
		}
		goto LAB_02ab508c;
	}

	public IReadOnlyList<SkinnedMeshRenderer> get_Renderers()
	{
		return this.mine;
	}

	public void .ctor()
	{
		float fVar1;
		UnityEngine_Vector3_c *pUVar2;
		UnityEngine_Vector3_StaticFields *pUVar3;
		float fVar4;

		this.cosmeticsVersion = -0x80000000;
		pUVar2 = UnityEngine_Vector3_TypeInfo;
		pUVar3 = UnityEngine_Vector3_TypeInfo.static_fields;
		fVar1 = (pUVar3.oneVector).y;
		fVar4 = (pUVar3.oneVector).z;
		(this.leftHandScale).x = (pUVar3.oneVector).x;
		(this.leftHandScale).y = fVar1;
		(this.leftHandScale).z = fVar4;
		pUVar3 = pUVar2.static_fields;
		fVar1 = (pUVar3.oneVector).y;
		fVar4 = (pUVar3.oneVector).z;
		(this.rightHandScale).x = (pUVar3.oneVector).x;
		(this.rightHandScale).y = fVar1;
		(this.rightHandScale).z = fVar4;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}
}

