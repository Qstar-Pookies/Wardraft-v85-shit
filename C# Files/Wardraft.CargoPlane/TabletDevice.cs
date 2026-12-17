// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.CargoPlane
[RequireComponent(typeof(Grabbable))]
[DefaultExecutionOrder(1050)]
public sealed class TabletDevice : MonoBehaviour // TypeDefIndex: 356
{
	// Fields
	[CompilerGenerated]
	private static TabletDevice <Local>k__BackingField; // 0x0
	[Header("Parts (builder)")]
	public MeshRenderer screen; // 0x20
	[Header("Parts (builder)")]
	public MeshRenderer body; // 0x28
	[Tooltip("Centre of the glass surface (local; the screen faces -Z) and its visible size (m).")]
	public Vector3 screenCenter; // 0x30
	public Vector2 screenSize; // 0x3C
	public TabletDock dock; // 0x48
	[Tooltip("The two grip frames of the Grabbable (right / left hand), for the remote copies.")]
	public Transform rightSnap; // 0x50
	[Tooltip("The two grip frames of the Grabbable (right / left hand), for the remote copies.")]
	public Transform leftSnap; // 0x58
	[Tooltip("The holo dissolve (return to the dock) and its sound.")]
	public Material dissolveMaterial; // 0x60
	public AudioClip recallClip; // 0x68
	public float dissolveSeconds; // 0x70
	[Header("UI (builder)")]
	public TMP_FontAsset font; // 0x78
	public Material uiMaterial; // 0x80
	public Material textMaterial; // 0x88
	[Header("Area")]
	[Tooltip("The plane's inside (world): outside it the tablet goes straight back to the dock.")]
	public Bounds cabin; // 0x90
	[Header("Touch")]
	public float fingertipRadius; // 0xA8
	[Tooltip("A tip this close to the glass (m, beyond its radius) counts as touching.")]
	public float touchSlop; // 0xAC
	[Tooltip("Every tip must be this far off the glass (m) before the next tap.")]
	public float liftHeight; // 0xB0
	public float tapCooldown; // 0xB4
	[Range(0, 1)]
	public float hapticAmplitude; // 0xB8
	public float hapticDuration; // 0xBC
	[Tooltip("Let go this close (m) to the dock = it docks itself.")]
	public float dockSnapDistance; // 0xC0
	[Header("Shape (grab area + finger contact; tablet space, the guards are the outermost parts)")]
	public Vector2 solidHalf; // 0xC4
	public float solidFront; // 0xCC
	public float solidBack; // 0xD0
	[Tooltip("The palm / back fingers count as touching the edge / back this close to it (m).")]
	public float grabTouch; // 0xD4
	[Tooltip("Gap left between a finger pad and the tablet's surface by the contact solve (m).")]
	public float contactGap; // 0xD8
	private Grabbable grab; // 0xE0
	private TabletUi ui; // 0xE8
	private MaterialPropertyBlock mpb; // 0xF0
	private MaterialPropertyBlock bodyMpb; // 0xF8
	private bool touching; // 0x100
	private bool armed; // 0x101
	private float lastTap; // 0x104
	private float shownTransition; // 0x108
	private Rect shownFocus; // 0x10C
	private Rect shownCursor; // 0x11C
	private Material bodyMat; // 0x130
	private Material screenMat; // 0x138
	private SoundSet recallSet; // 0x140
	private int recallPhase; // 0x148
	private float recallStart; // 0x14C
	private static readonly int MainTexId; // 0x8
	private static readonly int TransId; // 0xC
	private static readonly int FlashId; // 0x10
	private static readonly int FlashTId; // 0x14
	private static readonly int CursorId; // 0x18
	private static readonly int FocusId; // 0x1C
	private static readonly int PulseId; // 0x20
	private static readonly int ProgressId; // 0x24
	[CompilerGenerated]
	private bool <Docked>k__BackingField; // 0x150
	private Rect shownLiveDot; // 0x154
	private static readonly int LiveDotId; // 0x28
	private readonly bool[] solved; // 0x168
	private int solveSide; // 0x170
	private int solveFrames; // 0x174
	[TupleElementNames(new[] { "t", "i", "ip", "g" })]
	private Dictionary<HandPose, ValueTuple<FingerPose, FingerPose, FingerPose, FingerPose>> original; // 0x178

	// Properties
	public static TabletDevice Local { get; set; }
	public TabletUi Ui { get; }
	public static bool CodePageShown { get; }
	public bool Held { get; }
	public bool Docked { get; set; }

	// Methods

	[CompilerGenerated]
	public static TabletDevice get_Local()
	{
		if ((Wardraft_CargoPlane_TabletDevice_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_CargoPlane_TabletDevice._Local_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Local(TabletDevice value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_CargoPlane_TabletDevice_StaticFields *pWVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_CargoPlane_TabletDevice_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_TabletDevice_TypeInfo,method);
		}
		Wardraft_CargoPlane_TabletDevice._Local_k__BackingField = value;
		pWVar4 = Wardraft_CargoPlane_TabletDevice_TypeInfo.static_fields;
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

	public TabletUi get_Ui()
	{
		return this.ui;
	}

	public static bool get_CodePageShown()
	{
		bool bVar1;
		Wardraft_CargoPlane_TabletUi_o *pWVar2;
		Wardraft_CargoPlane_TabletDevice_o *pWVar3;

		if ((Wardraft_CargoPlane_TabletDevice_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_CargoPlane_TabletDevice_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar3 = Wardraft_CargoPlane_TabletDevice._Local_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar3,null);
		if (!bVar1) {
			return false;
		}
		if ((Wardraft_CargoPlane_TabletDevice_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_CargoPlane_TabletDevice_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar3 = Wardraft_CargoPlane_TabletDevice._Local_k__BackingField;
		if (pWVar3 != null) {
			if (pWVar3._Docked_k__BackingField != false) {
				return false;
			}
			if ((Wardraft_CargoPlane_TabletDevice_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_CargoPlane_TabletDevice_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar3 = Wardraft_CargoPlane_TabletDevice._Local_k__BackingField;
			if (pWVar3 != null) {
				if (pWVar3.ui == null) {
					return false;
				}
				if ((Wardraft_CargoPlane_TabletDevice_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_CargoPlane_TabletDevice_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar3 = Wardraft_CargoPlane_TabletDevice._Local_k__BackingField;
				if ((pWVar3 != null) && (pWVar2 = pWVar3.ui, pWVar2 != null)) {
					return pWVar2._Current_k__BackingField == 3;
				}
			}
		}
		ThrowNullReferenceException();
	}

	public bool get_Held()
	{
		bool bVar1;
		byte bVar2;
		MethodInfo *extraout_x1;
		Wardraft_Interaction_HandGrabber_o *pWVar3;
		Wardraft_Interaction_Grabbable_o *pWVar4;

		pWVar4 = this.grab;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar4,null);
		if (bVar1) {
			pWVar4 = this.grab;
			if (pWVar4 != null) {
				pWVar3 = pWVar4._Holder_k__BackingField;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = FUN_0546718c(pWVar3,0);
				return (bool)(~bVar2 & 1);
			}
			ThrowNullReferenceException();
		}
		return false;
	}

	[CompilerGenerated]
	public bool get_Docked()
	{
		return this._Docked_k__BackingField;
	}

	[CompilerGenerated]
	private void set_Docked(bool value)
	{
		this._Docked_k__BackingField = value;
		return;
	}

	private void Awake()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Interaction_Grabbable_o *pWVar4;
		Wardraft_Interaction_Grabbable_o **ppWVar5;

		pWVar4 =  UnityEngine_Component.GetComponent<object>(this, Method_UnityEngine_Component_GetComponent<Grabbable>__);
		ppWVar5 = &this.grab;
		*ppWVar5 = pWVar4;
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

	private void OnEnable()
	{
		System_Action_HandGrabber__c *pSVar1;
		bool bVar2;
		System_Action_HandGrabber__o *pSVar3;
		System_Action_object__o *__this_00;
		System_Delegate_o *pSVar4;
		long lVar5;
		System_Action_HandGrabber__o *pSVar6;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		Wardraft_Interaction_Grabbable_o *pWVar7;
		System_Action_HandGrabber__o **ppSVar8;

		if ((Wardraft_CargoPlane_TabletDevice_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_TabletDevice_TypeInfo,method);
			method = extraout_x1_00;
		}
		if ((Wardraft_CargoPlane_TabletDevice_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_TabletDevice_TypeInfo,method);
		}
		Wardraft_CargoPlane_TabletDevice._Local_k__BackingField = this;
		func_0x026009b8(Wardraft_CargoPlane_TabletDevice_TypeInfo.static_fields,this);
		pWVar7 = this.grab;
		pSVar3 = func_0x02600c80(System_Action<HandGrabber>_TypeInfo);
		System_Action<object>.ctor(pSVar3,this, (longlong)Method_Wardraft_CargoPlane_TabletDevice_OnGrabbed__,null);
		if (pWVar7 != null) {
			Wardraft_Interaction_Grabbable.add_Grabbed(pWVar7,pSVar3);
			pWVar7 = this.grab;
			__this_00 = func_0x02600c80(System_Action<HandGrabber>_TypeInfo);
			System_Action<object>.ctor(__this_00,this, (longlong)Method_Wardraft_CargoPlane_TabletDevice_OnReleased__, 0x0);
			if (pWVar7 != null) {
				ppSVar8 = &pWVar7.Released;
				pSVar3 = *ppSVar8;
				do {
					pSVar4 = System_Delegate.Combine(pSVar3,__this_00);
					pSVar1 = System_Action<HandGrabber>_TypeInfo;
					if (pSVar4 == null) {
						lVar5 = 0;
					}
					else {
						lVar5 = func_0x02600b70(pSVar4,System_Action<HandGrabber>_TypeInfo);
						if (lVar5 == 0) {
							ThrowInvalidCastException(pSVar4,pSVar1);
						}
					}
					pSVar6 = func_0x025c3720(ppSVar8,lVar5,pSVar3);
					bVar2 = pSVar3 != pSVar6;
					pSVar3 = pSVar6;
				} while (bVar2);
				return;
			}
		}
		ThrowNullReferenceException();
	}

	private void OnDisable()
	{
		bool bVar1;
		System_Action_HandGrabber__o *pSVar2;
		MethodInfo *extraout_x1;
		Wardraft_Interaction_Grabbable_o *pWVar3;
		Wardraft_CargoPlane_TabletDevice_o *x;

		pWVar3 = this.grab;
		pSVar2 =  func_0x02600c80(System_Action<HandGrabber>_TypeInfo,method);
		System_Action<object>.ctor(pSVar2,this, (longlong)Method_Wardraft_CargoPlane_TabletDevice_OnGrabbed__,null);
		if (pWVar3 != null) {
			Wardraft_Interaction_Grabbable.remove_Grabbed(pWVar3,pSVar2);
			pWVar3 = this.grab;
			pSVar2 = func_0x02600c80(System_Action<HandGrabber>_TypeInfo);
			System_Action<object>.ctor(pSVar2,this, (longlong)Method_Wardraft_CargoPlane_TabletDevice_OnReleased__, 0x0);
			if (pWVar3 != null) {
				Wardraft_Interaction_Grabbable.remove_Released(pWVar3,pSVar2);
				if ((Wardraft_CargoPlane_TabletDevice_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_CargoPlane_TabletDevice_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				x = Wardraft_CargoPlane_TabletDevice._Local_k__BackingField;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar1 = UnityEngine_Object.op_Equality(x,this);
				if (bVar1) {
					if ((Wardraft_CargoPlane_TabletDevice_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if ((Wardraft_CargoPlane_TabletDevice_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_CargoPlane_TabletDevice._Local_k__BackingField = 0x0;
					func_0x026009b8(Wardraft_CargoPlane_TabletDevice_TypeInfo.static_fields,0);
				}
				if ((Wardraft_CargoPlane_TabletSync_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_CargoPlane_TabletSync.LocalState = 0;
				return;
			}
		}
		ThrowNullReferenceException();
	}

	private void Start()
	{
		TMPro_TMP_FontAsset_o *font;
		int iVar1;
		bool bVar2;
		UnityEngine_MaterialPropertyBlock_o *pUVar3;
		UnityEngine_Material_o *pUVar4;
		Wardraft_CargoPlane_TabletUi_o *pWVar5;
		UnityEngine_Transform_o *pUVar6;
		MethodInfo *extraout_x1;
		UnityEngine_MaterialPropertyBlock_o **ppUVar7;
		UnityEngine_Object_o *pUVar8;
		Wardraft_CargoPlane_TabletUi_o **ppWVar9;
		Wardraft_CargoPlane_TabletDock_o *x;
		UnityEngine_Transform_o *pUVar10;
		UnityEngine_Material_o *textMaterial;
		float fVar11;
		float fVar12;
		UnityEngine_Vector3_o UVar13;
		UnityEngine_Vector4_o value;
		UnityEngine_Vector4_o value_00;
		UnityEngine_Quaternion_o UVar14;

		pUVar3 =  func_0x02600c80(UnityEngine_MaterialPropertyBlock_TypeInfo,method);
		UnityEngine_MaterialPropertyBlock.ctor(pUVar3);
		ppUVar7 = &this.mpb;
		*ppUVar7 = pUVar3;
		func_0x026009b8(ppUVar7,pUVar3);
		pUVar3 =  func_0x02600c80(UnityEngine_MaterialPropertyBlock_TypeInfo);
		UnityEngine_MaterialPropertyBlock.ctor(pUVar3);
		this.bodyMpb = pUVar3;
		func_0x026009b8(&this.bodyMpb,pUVar3);
		pUVar8 = this.body;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Inequality(pUVar8,null);
		if (bVar2) {
			if (this.body == null) goto LAB_026fcf48;
			pUVar4 = UnityEngine_Renderer.get_sharedMaterial(this.body);
			this.bodyMat = pUVar4;
			func_0x026009b8(&this.bodyMat);
		}
		pUVar8 = this.screen;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Inequality(pUVar8,null);
		if (bVar2) {
			if (this.screen == null) goto LAB_026fcf48;
			pUVar4 = UnityEngine_Renderer.get_sharedMaterial(this.screen);
			this.screenMat = pUVar4;
			func_0x026009b8(&this.screenMat);
		}
		font = this.font;
		pUVar4 = this.uiMaterial;
		textMaterial = this.textMaterial;
		pWVar5 = func_0x02600c80(Wardraft_CargoPlane_TabletUi_TypeInfo);
		Wardraft_CargoPlane_TabletUi.ctor(pWVar5,font,pUVar4,textMaterial,(UnityEngine_Vector3_o)ZEXT812(0xc57a000000000000));
		ppWVar9 = &this.ui;
		*ppWVar9 = pWVar5;
		func_0x026009b8(ppWVar9,pWVar5);
		pUVar8 = this.screen;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Inequality(pUVar8,null);
		if (bVar2) {
			if (this.screen == null) {
		LAB_026fcf48:
				ThrowNullReferenceException();
			}
			UnityEngine_Renderer.GetPropertyBlock(this.screen,*ppUVar7);
			pUVar3 = *ppUVar7;
			if ((Wardraft_CargoPlane_TabletDevice_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((*ppWVar9 == null) || (pUVar3 == null)) goto LAB_026fcf48;
			UnityEngine_MaterialPropertyBlock.SetTexture(pUVar3,Wardraft_CargoPlane_TabletDevice.MainTexId, (*ppWVar9).Rt);
			pWVar5 = *ppWVar9;
			if ((pWVar5 == null) || (*ppUVar7 == null)) goto LAB_026fcf48;
			fVar11 = (pWVar5.PulseRect).m_XMin;
			fVar12 = (pWVar5.PulseRect).m_YMin;
			value.w = 1.0 - fVar12 / 640.0;
			value.z = (fVar11 + (pWVar5.PulseRect).m_Width) * 0.0009765625;
			value.y = 1.0 - (fVar12 + (pWVar5.PulseRect).m_Height) / 640.0;
			value.x = fVar11 * 0.0009765625;
			UnityEngine_MaterialPropertyBlock.SetVector(*ppUVar7,Wardraft_CargoPlane_TabletDevice.PulseId,value);
			pUVar3 = *ppUVar7;
			iVar1 = Wardraft_CargoPlane_TabletDevice.FlashId;
			if (pUVar3 == null) goto LAB_026fcf48;
			UnityEngine_MaterialPropertyBlock.SetVector(pUVar3,iVar1,UnityEngine_Vector4.zeroVector);
			if (*ppUVar7 == null) goto LAB_026fcf48;
			UnityEngine_MaterialPropertyBlock.SetFloat(*ppUVar7,Wardraft_CargoPlane_TabletDevice.FlashTId,-10.0);
			pUVar3 = *ppUVar7;
			iVar1 = Wardraft_CargoPlane_TabletDevice.CursorId;
			if (pUVar3 == null) goto LAB_026fcf48;
			UnityEngine_MaterialPropertyBlock.SetVector(pUVar3,iVar1,UnityEngine_Vector4.zeroVector);
			if (*ppWVar9 == null) goto LAB_026fcf48;
			pUVar3 = *ppUVar7;
			iVar1 = Wardraft_CargoPlane_TabletDevice.TransId;
			fVar11 = Wardraft_CargoPlane_TabletUi.get_ContentX0(*ppWVar9);
			if (pUVar3 == null) goto LAB_026fcf48;
			value_00.y = fVar11;
			value_00.x = -20.0;
			value_00.z = 0.0;
			value_00.w = 0.0;
			UnityEngine_MaterialPropertyBlock.SetVector(pUVar3,iVar1,value_00);
			if (this.screen == null) goto LAB_026fcf48;
			UnityEngine_Renderer.SetPropertyBlock(this.screen,*ppUVar7);
		}
		x = this.dock;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Equality(x,null);
		if (bVar2) {
			return;
		}
		if (this.dock != null) {
			pUVar10 = this.dock.slot;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Equality(pUVar10,null);
			if (bVar2) {
				return;
			}
			if (this.grab != null) {
				bVar2 = Wardraft_Interaction_Grabbable.get_IsHeld(this.grab);
				if (bVar2) {
					if (this.grab == null) goto LAB_026fd1cc;
					Wardraft_Interaction_Grabbable.ForceRelease(this.grab);
				}
				if (this.grab != null) {
					Wardraft_Interaction_Grabbable.set_HoldStill(this.grab,false);
					if (this.grab != null) {
						Wardraft_Interaction_Grabbable.set_HoldStill(this.grab,true);
						if (this.grab != null) {
							pUVar8 = this.grab.body;
							pUVar10 = UnityEngine_Component.get_transform(this);
							if ((this.dock != null) && (pUVar6 = this.dock.slot, pUVar6 != null)) {
								UVar13 = UnityEngine_Transform.get_position(pUVar6);
								if ((this.dock != null) && ((pUVar6 = this.dock.slot, pUVar6 != 0x0 && (UVar14 = UnityEngine_Transform.get_rotation(pUVar6), pUVar10 != null)))) {
									UnityEngine_Transform.SetPositionAndRotation(pUVar10,UVar13,UVar14);
									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									bVar2 = UnityEngine_Object.op_Inequality(pUVar8,null);
									if (bVar2) {
										if (((this.dock == null) || (pUVar10 = this.dock.slot, pUVar10 == null)) || (UVar13 = UnityEngine_Transform.get_position(pUVar10), pUVar8 == null)) goto LAB_026fd1cc;
										UnityEngine_Rigidbody.set_position(pUVar8,UVar13);
										if ((this.dock == null) || (pUVar10 = this.dock.slot, pUVar10 == null)) goto LAB_026fd1cc;
										UVar14 = UnityEngine_Transform.get_rotation(pUVar10);
										UnityEngine_Rigidbody.set_rotation(pUVar8,UVar14);
									}
									this._Docked_k__BackingField = true;
									if (this.dock != null) {
										Wardraft_CargoPlane_TabletDock.SetDocked(this.dock,true);
										return;
									}
								}
							}
						}
					}
				}
			}
		}
		LAB_026fd1cc:
		ThrowNullReferenceException();
	}

	private void OnDestroy()
	{
		Il2CppObject *x;
		bool bVar1;
		Wardraft_CargoPlane_TabletUi_o *__this_00;
		undefined1 auStack_250 [60];
		longlong lStack_214;
		UnityEngine_Object_c *pUStack_20c;
		undefined4 uStack_204;
		undefined1 auStack_200 [40];
		undefined8 uStack_1d8;
		undefined8 uStack_1d0;
		undefined4 uStack_1c8;
		UnityEngine_Object_c *pUStack_1b0;
		void *pvStack_1a8;
		undefined4 uStack_1a0;
		System_Collections_Generic_Dictionary_Enumerator_TKey__TValue__o aSStack_190 [2];
		UnityEngine_Object_c *pUStack_120;
		void *pvStack_118;
		undefined4 uStack_110;
		System_Collections_Generic_Dictionary_Enumerator_TKey__TValue__o SStack_d0;
		undefined8 uStack_a8;
		undefined8 uStack_a0;
		undefined8 uStack_98;
		undefined8 uStack_90;
		undefined8 uStack_88;
		undefined8 uStack_80;
		undefined8 uStack_78;
		undefined8 uStack_70;
		undefined8 uStack_68;

		__this_00 = this.ui;
		if (__this_00 != null) {
			Wardraft_CargoPlane_TabletUi.Dispose(__this_00);
		}
		this.ui = 0x0;
		func_0x026009b8(&this.ui,0);
		uStack_78 = 0;
		uStack_80 = 0;
		uStack_68 = 0;
		uStack_70 = 0;
		uStack_98 = 0;
		uStack_a0 = 0;
		uStack_88 = 0;
		uStack_90 = 0;
		SStack_d0._current.value = 0x0;
		SStack_d0._current.key = 0x0;
		uStack_a8 = 0;
		SStack_d0._getEnumeratorRetType = 0;
		SStack_d0._36_4_ = 0;
		SStack_d0._version = 0;
		SStack_d0._index = 0;
		SStack_d0._dictionary = 0x0;
		if (this.original != null) {
			System_Collections_Generic_Dictionary<object,_ValueTuple<FingerPose,_FingerPose,_FingerPose,_FingerPose>>.GetEnumerator(aSStack_190,this.original, Method_System_Collections_Generic_Dictionary<HandPose,_ValueTuple<FingerPose,_FingerPose,_FingerPose,_FingerPose>>_GetEnumerator__);
			func_0x05699ae0(&SStack_d0,aSStack_190,0x70);
			while (bVar1 = System_Collections_Generic_Dictionary_Enumerator<object,_ValueTuple<FingerPose,_FingerPose,_FingerPose,_FingerPose>>.MoveNext(&SStack_d0,  Method_System_Collections_Generic_Dictionary_Enumerator<HandPose,_ValueTuple<FingerPose,_FingerPose,_FingerPose,_FingerPose>>_MoveNext__), x = SStack_d0._current.key, bVar1) {
				func_0x05699ae0(&pUStack_120,&SStack_d0._current.value,0x50);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Equality(x,null);
				if (!bVar1) {
					pvStack_1a8 = pvStack_118;
					pUStack_1b0 = pUStack_120;
					uStack_1a0 = uStack_110;
					*(undefined4 *)&(((long)x + 0x18)).m_CachedPtr = uStack_110;
					(((long)x + 0x18)).monitor = pvStack_118;
					(((long)x + 0x18)).klass = pUStack_120;
					func_0x05699ae0(aSStack_190,&pUStack_120,0x50);
					*(undefined8 *)((long)&(((long)x + 0x30)).klass + 4) = aSStack_190[0]._28_8_;
					*(undefined8 *)((long)&(((long)x + 0x18)).m_CachedPtr + 4) = aSStack_190[0]._current._4_8_;
					*(undefined4 *)((long)&(((long)x + 0x30)).monitor + 4) = aSStack_190[0]._36_4_;
					func_0x05699ae0(auStack_200,&pUStack_120,0x50);
					*(undefined8 *)((long)&(((long)x + 0x48)).klass + 4) = uStack_1d0;
					*(undefined8 *)((long)&(((long)x + 0x30)).m_CachedPtr + 4) = uStack_1d8;
					*(undefined4 *)((long)&(((long)x + 0x48)).monitor + 4) = uStack_1c8;
					func_0x05699ae0(auStack_250,&pUStack_120,0x50);
					(((long)x + 0x60)).klass = pUStack_20c;
					(((long)x + 0x48)).m_CachedPtr = lStack_214;
					*(undefined4 *)&(((long)x + 0x60)).monitor = uStack_204;
				}
			}
			System_Collections_Generic_Dictionary_Enumerator<object,_ValueTuple<FingerPose,_FingerPose,_FingerPose,_FingerPose>>.Dispose(&SStack_d0,  Method_System_Collections_Generic_Dictionary_Enumerator<HandPose,_ValueTuple<FingerPose,_FingerPose,_FingerPose,_FingerPose>>_Dispose__);
			System_Collections_Generic_Dictionary<object,_ValueTuple<FingerPose,_FingerPose,_FingerPose,_FingerPose>>.Clear(this.original,  Method_System_Collections_Generic_Dictionary<HandPose,_ValueTuple<FingerPose,_FingerPose,_FingerPose,_FingerPose>>_Clear__);
		}
		return;
	}

	private void Update()
	{
		UnityEngine_Rect_o *pUVar1;
		int iVar2;
		ulong uVar3;
		bool bVar4;
		UnityEngine_Transform_o *pUVar5;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		MethodInfo *in_x2;
		MethodInfo *method_01;
		Wardraft_CargoPlane_TabletUi_o *pWVar6;
		UnityEngine_Vector4_StaticFields *pUVar7;
		UnityEngine_Object_o *x;
		UnityEngine_MaterialPropertyBlock_o *pUVar8;
		ulong uVar9;
		float fVar10;
		float fVar11;
		undefined4 uVar12;
		undefined4 uVar13;
		float fVar14;
		float fVar15;
		float fVar16;
		UnityEngine_Vector3_o UVar17;
		UnityEngine_Vector4_o value;
		UnityEngine_Vector4_o value_00;
		UnityEngine_Vector4_o value_01;
		UnityEngine_Vector4_o value_02;
		bool abStack_54 [4];

		if (this.ui == null) {
			return;
		}
		if (this.recallPhase == 0) {
			if (this.grab == null) goto LAB_026fd5e8;
			bVar4 = Wardraft_Interaction_Grabbable.get_IsHeld(this.grab);
			if ((bVar4) || (this._Docked_k__BackingField != false)) {
		LAB_026fd544:
				if (this.grab == null) goto LAB_026fd5e8;
				bVar4 = Wardraft_Interaction_Grabbable.get_IsHeld(this.grab);
				if (bVar4) {
					pUVar5 = UnityEngine_Component.get_transform(this);
					if (pUVar5 == null) goto LAB_026fd5e8;
					UVar17 = UnityEngine_Transform.get_position(pUVar5);
					bVar4 = UnityEngine_Bounds.Contains(&this.cabin,UVar17);
					if (!bVar4) {
						bVar4 = false;
						goto LAB_026fd598;
					}
				}
			}
			else {
				pUVar5 = UnityEngine_Component.get_transform(this);
				if (pUVar5 == null) goto LAB_026fd5e8;
				UVar17 = UnityEngine_Transform.get_position(pUVar5);
				bVar4 = UnityEngine_Bounds.Contains(&this.cabin,UVar17);
				if (bVar4) goto LAB_026fd544;
				bVar4 = true;
		LAB_026fd598:
				Wardraft_CargoPlane_TabletDevice.ReturnToDock(this,bVar4,in_x2);
			}
		}
		else {
			Wardraft_CargoPlane_TabletDevice.StepRecall(this,method);
		}
		if ((Wardraft_Loading_PlayerReady_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar4 = Wardraft_Loading_PlayerReady.get_Frozen();
		if (!bVar4) {
			Wardraft_CargoPlane_TabletDevice.Touch(this,method_00);
		}
		if (this.ui == null) {
		LAB_026fd5e8:
			ThrowNullReferenceException();
		}
		Wardraft_CargoPlane_TabletUi.Tick(this.ui);
		x = this.screen;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		method_01 = 0x0;
		bVar4 = UnityEngine_Object.op_Equality(x,null);
		if ((!bVar4) && (this.recallPhase == 0)) {
			abStack_54[0] = false;
			pWVar6 = this.ui;
			if (pWVar6 == null) goto LAB_026fe31c;
			if (pWVar6._TransitionAt_k__BackingField != this.shownTransition) {
				this.shownTransition = pWVar6._TransitionAt_k__BackingField;
				Wardraft_CargoPlane_TabletDevice.Begin(this,abStack_54,method_01);
				pUVar8 = this.mpb;
				if ((Wardraft_CargoPlane_TabletDevice_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				iVar2 = Wardraft_CargoPlane_TabletDevice.TransId;
				value.x = UnityEngine_Time.get_timeSinceLevelLoad();
				if ((this.ui == null) || (uVar9._4_4_ = Wardraft_CargoPlane_TabletUi.get_ContentX0(this.ui), pUVar8 == null)) goto LAB_026fe31c;
				method_01 = 0x0;
				value.y = uVar9._4_4_;
				value.z = 0.0;
				value.w = 0.0;
				UnityEngine_MaterialPropertyBlock.SetVector(pUVar8,iVar2,value);
				pWVar6 = this.ui;
				if (pWVar6 == null) goto LAB_026fe31c;
			}
			pUVar1 = &this.shownFocus;
			if (((((pWVar6._FocusRect_k__BackingField).m_XMin != pUVar1.m_XMin) || ((pWVar6._FocusRect_k__BackingField).m_Height != (this.shownFocus).m_Height)) || ((pWVar6._FocusRect_k__BackingField).m_Width != (this.shownFocus).m_Width)) || ((pWVar6._FocusRect_k__BackingField).m_YMin != (this.shownFocus).m_YMin)) {
				Wardraft_CargoPlane_TabletDevice.Begin(this,abStack_54,method_01);
				pWVar6 = this.ui;
				if (pWVar6 == null) goto LAB_026fe31c;
				fVar14 = (pWVar6._FocusRect_k__BackingField).m_Height;
				uVar9._0_4_ = (pWVar6._FocusRect_k__BackingField).m_XMin;
				uVar9._4_4_ = (pWVar6._FocusRect_k__BackingField).m_YMin;
				(this.shownFocus).m_Width = (pWVar6._FocusRect_k__BackingField).m_Width;
				(this.shownFocus).m_Height = fVar14;
				pUVar1.m_XMin = (float)(undefined4)uVar9;
				pUVar1.m_YMin = uVar9._4_4_;
				pUVar8 = this.mpb;
				if ((Wardraft_CargoPlane_TabletDevice_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					uVar9._4_4_ = (this.shownFocus).m_YMin;
					uVar3 = (ulong)(uint)(this.shownFocus).m_XMin;
				}
				else {
					uVar3 = uVar9;
				}
				if (pUVar8 == null) goto LAB_026fe31c;
				value_00.w = 1.0 - uVar9._4_4_ / 640.0;
				value_00.z = ((float)uVar3 + (this.shownFocus).m_Width) * 0.0009765625;
				value_00.y = 1.0 - (uVar9._4_4_ + (this.shownFocus).m_Height) / 640.0;
				value_00.x = (float)uVar3 * 0.0009765625;
				method_01 = 0x0;
				UnityEngine_MaterialPropertyBlock.SetVector(pUVar8,Wardraft_CargoPlane_TabletDevice.FocusId,value_00);
				pWVar6 = this.ui;
				if (pWVar6 == null) goto LAB_026fe31c;
			}
			if ((((pWVar6._CursorRect_k__BackingField).m_XMin != (this.shownCursor).m_XMin) || ((pWVar6._CursorRect_k__BackingField).m_Height != (this.shownCursor).m_Height)) || (((pWVar6._CursorRect_k__BackingField).m_Width != (this.shownCursor).m_Width || ((pWVar6._CursorRect_k__BackingField).m_YMin != (this.shownCursor).m_YMin)))) {
				Wardraft_CargoPlane_TabletDevice.Begin(this,abStack_54,method_01);
				pWVar6 = this.ui;
				if (pWVar6 == null) goto LAB_026fe31c;
				fVar10 = (pWVar6._CursorRect_k__BackingField).m_Width;
				uVar12 = (pWVar6._CursorRect_k__BackingField).m_Height;
				uVar9._4_4_ = (pWVar6._CursorRect_k__BackingField).m_XMin;
				fVar14 = (pWVar6._CursorRect_k__BackingField).m_YMin;
				(this.shownCursor).m_Width = fVar10;
				(this.shownCursor).m_Height = (float)uVar12;
				(this.shownCursor).m_XMin = uVar9._4_4_;
				(this.shownCursor).m_YMin = fVar14;
				pUVar8 = this.mpb;
				if ((Wardraft_CargoPlane_TabletDevice_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					fVar10 = (this.shownCursor).m_Width;
				}
				else {
				}
				iVar2 = Wardraft_CargoPlane_TabletDevice.CursorId;
				if (fVar10 <= 0.0) {
					pUVar7 = UnityEngine_Vector4_TypeInfo.static_fields;
					uVar9._4_4_ = (pUVar7.zeroVector).x;
					fVar14 = (pUVar7.zeroVector).y;
					fVar10 = (pUVar7.zeroVector).z;
					fVar11 = (pUVar7.zeroVector).w;
				}
				else {
					fVar14 = (this.shownCursor).m_XMin;
					fVar11 = (this.shownCursor).m_YMin;
					fVar15 = (this.shownCursor).m_Height;
					if ((Wardraft_CargoPlane_TabletDevice_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					uVar9._4_4_ = fVar14 * 0.0009765625;
					fVar10 = (fVar14 + fVar10) * 0.0009765625;
					fVar14 = 1.0 - (fVar11 + fVar15) / 640.0;
					fVar11 = 1.0 - fVar11 / 640.0;
				}
				if (pUVar8 == null) goto LAB_026fe31c;
				method_01 = 0x0;
				value_01.y = fVar14;
				value_01.x = uVar9._4_4_;
				value_01.w = fVar11;
				value_01.z = fVar10;
				UnityEngine_MaterialPropertyBlock.SetVector(pUVar8,iVar2,value_01);
				pWVar6 = this.ui;
				if (pWVar6 == null) goto LAB_026fe31c;
			}
			if ((((pWVar6._LiveDotRect_k__BackingField).m_XMin != (this.shownLiveDot).m_XMin) || ((pWVar6._LiveDotRect_k__BackingField).m_Height != (this.shownLiveDot).m_Height)) || (((pWVar6._LiveDotRect_k__BackingField).m_Width != (this.shownLiveDot).m_Width || ((pWVar6._LiveDotRect_k__BackingField).m_YMin != (this.shownLiveDot).m_YMin)))) {
				Wardraft_CargoPlane_TabletDevice.Begin(this,abStack_54,method_01);
				pWVar6 = this.ui;
				if (pWVar6 == null) goto LAB_026fe31c;
				fVar11 = (pWVar6._LiveDotRect_k__BackingField).m_Width;
				uVar13 = (pWVar6._LiveDotRect_k__BackingField).m_Height;
				uVar9._4_4_ = (pWVar6._LiveDotRect_k__BackingField).m_XMin;
				fVar14 = (pWVar6._LiveDotRect_k__BackingField).m_YMin;
				(this.shownLiveDot).m_Width = fVar11;
				(this.shownLiveDot).m_Height = (float)uVar13;
				(this.shownLiveDot).m_XMin = uVar9._4_4_;
				(this.shownLiveDot).m_YMin = fVar14;
				pUVar8 = this.mpb;
				if ((Wardraft_CargoPlane_TabletDevice_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					fVar11 = (this.shownLiveDot).m_Width;
				}
				else {
				}
				iVar2 = Wardraft_CargoPlane_TabletDevice.LiveDotId;
				if (fVar11 <= 0.0) {
					pUVar7 = UnityEngine_Vector4_TypeInfo.static_fields;
					uVar9._4_4_ = (pUVar7.zeroVector).x;
					fVar14 = (pUVar7.zeroVector).y;
					fVar10 = (pUVar7.zeroVector).z;
					fVar11 = (pUVar7.zeroVector).w;
				}
				else {
					fVar14 = (this.shownLiveDot).m_XMin;
					fVar15 = (this.shownLiveDot).m_YMin;
					fVar16 = (this.shownLiveDot).m_Height;
					if ((Wardraft_CargoPlane_TabletDevice_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					uVar9._4_4_ = fVar14 * 0.0009765625;
					fVar10 = (fVar14 + fVar11) * 0.0009765625;
					fVar14 = 1.0 - (fVar15 + fVar16) / 640.0;
					fVar11 = 1.0 - fVar15 / 640.0;
				}
				if (pUVar8 == null) goto LAB_026fe31c;
				value_02.y = fVar14;
				value_02.x = uVar9._4_4_;
				value_02.w = fVar11;
				value_02.z = fVar10;
				UnityEngine_MaterialPropertyBlock.SetVector(pUVar8,iVar2,value_02);
			}
			if (abStack_54[0] != false) {
				if (this.screen == null) {
		LAB_026fe31c:
					ThrowNullReferenceException();
				}
				UnityEngine_Renderer.SetPropertyBlock(this.screen,this.mpb);
			}
		}
		return;
	}

	private void LateUpdate()
	{
		bool bVar1;
		UnityEngine_Transform_o *pUVar2;
		MethodInfo *extraout_x1;
		Wardraft_CargoPlane_TabletSync_StaticFields *pWVar3;
		Wardraft_Interaction_HandGrabber_o *x;
		byte bVar4;
		UnityEngine_Vector3_o UVar5;
		UnityEngine_Quaternion_o UVar6;

		if (-1 < this.solveSide) {
			Wardraft_CargoPlane_TabletDevice.StepContactSolve(this,method);
		}
		if (this.grab != null) {
			x = this.grab._Holder_k__BackingField;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(x,null);
			if (bVar1) {
				if (x == null) goto LAB_026fe480;
				bVar4 = 1;
				if (x.handNode != 4) {
					bVar4 = 2;
				}
			}
			else {
				bVar4 = 3;
				if (this._Docked_k__BackingField != false) {
					bVar4 = 0;
				}
			}
			if ((Wardraft_CargoPlane_TabletSync_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_CargoPlane_TabletSync.LocalState = bVar4;
			if (bVar4 != 3) {
				return;
			}
			pUVar2 = UnityEngine_Component.get_transform(this);
			if (pUVar2 != null) {
				UVar5 = UnityEngine_Transform.get_position(pUVar2);
				if ((Wardraft_CargoPlane_TabletSync_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar3 = Wardraft_CargoPlane_TabletSync_TypeInfo.static_fields;
				(pWVar3.LocalPos).x = UVar5.x;
				(pWVar3.LocalPos).y = UVar5.y;
				(pWVar3.LocalPos).z = UVar5.z;
				pUVar2 = UnityEngine_Component.get_transform(this);
				if (pUVar2 != null) {
					UVar6 = UnityEngine_Transform.get_rotation(pUVar2);
					pWVar3 = Wardraft_CargoPlane_TabletSync_TypeInfo.static_fields;
					(pWVar3.LocalRot).x = UVar6.x;
					(pWVar3.LocalRot).y = UVar6.y;
					(pWVar3.LocalRot).z = UVar6.z;
					(pWVar3.LocalRot).w = UVar6.w;
					return;
				}
			}
		}
		LAB_026fe480:
		ThrowNullReferenceException();
	}

	private void UpdateScreenFx()
	{
		UnityEngine_Rect_o *pUVar1;
		int iVar2;
		ulong uVar3;
		bool bVar4;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		Wardraft_CargoPlane_TabletUi_o *pWVar5;
		UnityEngine_Vector4_StaticFields *pUVar6;
		UnityEngine_Object_o *x;
		UnityEngine_MaterialPropertyBlock_o *pUVar7;
		ulong uVar8;
		float fVar9;
		float fVar10;
		undefined4 uVar11;
		undefined4 uVar12;
		float fVar13;
		float fVar14;
		float fVar15;
		UnityEngine_Vector4_o value;
		UnityEngine_Vector4_o value_00;
		UnityEngine_Vector4_o value_01;
		UnityEngine_Vector4_o value_02;
		bool abStack_54 [4];

		x = this.screen;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		method_00 = 0x0;
		bVar4 = UnityEngine_Object.op_Equality(x,null);
		if ((!bVar4) && (this.recallPhase == 0)) {
			abStack_54[0] = false;
			pWVar5 = this.ui;
			if (pWVar5 == null) goto LAB_026fe31c;
			if (pWVar5._TransitionAt_k__BackingField != this.shownTransition) {
				this.shownTransition = pWVar5._TransitionAt_k__BackingField;
				Wardraft_CargoPlane_TabletDevice.Begin(this,abStack_54,method_00);
				pUVar7 = this.mpb;
				if ((Wardraft_CargoPlane_TabletDevice_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				iVar2 = Wardraft_CargoPlane_TabletDevice.TransId;
				value.x = UnityEngine_Time.get_timeSinceLevelLoad();
				if ((this.ui == null) || (uVar8._4_4_ = Wardraft_CargoPlane_TabletUi.get_ContentX0(this.ui), pUVar7 == null)) goto LAB_026fe31c;
				method_00 = 0x0;
				value.y = uVar8._4_4_;
				value.z = 0.0;
				value.w = 0.0;
				UnityEngine_MaterialPropertyBlock.SetVector(pUVar7,iVar2,value);
				pWVar5 = this.ui;
				if (pWVar5 == null) goto LAB_026fe31c;
			}
			pUVar1 = &this.shownFocus;
			if (((((pWVar5._FocusRect_k__BackingField).m_XMin != pUVar1.m_XMin) || ((pWVar5._FocusRect_k__BackingField).m_Height != (this.shownFocus).m_Height)) || ((pWVar5._FocusRect_k__BackingField).m_Width != (this.shownFocus).m_Width)) || ((pWVar5._FocusRect_k__BackingField).m_YMin != (this.shownFocus).m_YMin)) {
				Wardraft_CargoPlane_TabletDevice.Begin(this,abStack_54,method_00);
				pWVar5 = this.ui;
				if (pWVar5 == null) goto LAB_026fe31c;
				fVar13 = (pWVar5._FocusRect_k__BackingField).m_Height;
				uVar8._0_4_ = (pWVar5._FocusRect_k__BackingField).m_XMin;
				uVar8._4_4_ = (pWVar5._FocusRect_k__BackingField).m_YMin;
				(this.shownFocus).m_Width = (pWVar5._FocusRect_k__BackingField).m_Width;
				(this.shownFocus).m_Height = fVar13;
				pUVar1.m_XMin = (float)(undefined4)uVar8;
				pUVar1.m_YMin = uVar8._4_4_;
				pUVar7 = this.mpb;
				if ((Wardraft_CargoPlane_TabletDevice_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					uVar8._4_4_ = (this.shownFocus).m_YMin;
					uVar3 = (ulong)(uint)(this.shownFocus).m_XMin;
				}
				else {
					uVar3 = uVar8;
				}
				if (pUVar7 == null) goto LAB_026fe31c;
				value_00.w = 1.0 - uVar8._4_4_ / 640.0;
				value_00.z = ((float)uVar3 + (this.shownFocus).m_Width) * 0.0009765625;
				value_00.y = 1.0 - (uVar8._4_4_ + (this.shownFocus).m_Height) / 640.0;
				value_00.x = (float)uVar3 * 0.0009765625;
				method_00 = 0x0;
				UnityEngine_MaterialPropertyBlock.SetVector(pUVar7,Wardraft_CargoPlane_TabletDevice.FocusId,value_00);
				pWVar5 = this.ui;
				if (pWVar5 == null) goto LAB_026fe31c;
			}
			if ((((pWVar5._CursorRect_k__BackingField).m_XMin != (this.shownCursor).m_XMin) || ((pWVar5._CursorRect_k__BackingField).m_Height != (this.shownCursor).m_Height)) || (((pWVar5._CursorRect_k__BackingField).m_Width != (this.shownCursor).m_Width || ((pWVar5._CursorRect_k__BackingField).m_YMin != (this.shownCursor).m_YMin)))) {
				Wardraft_CargoPlane_TabletDevice.Begin(this,abStack_54,method_00);
				pWVar5 = this.ui;
				if (pWVar5 == null) goto LAB_026fe31c;
				fVar9 = (pWVar5._CursorRect_k__BackingField).m_Width;
				uVar11 = (pWVar5._CursorRect_k__BackingField).m_Height;
				uVar8._4_4_ = (pWVar5._CursorRect_k__BackingField).m_XMin;
				fVar13 = (pWVar5._CursorRect_k__BackingField).m_YMin;
				(this.shownCursor).m_Width = fVar9;
				(this.shownCursor).m_Height = (float)uVar11;
				(this.shownCursor).m_XMin = uVar8._4_4_;
				(this.shownCursor).m_YMin = fVar13;
				pUVar7 = this.mpb;
				if ((Wardraft_CargoPlane_TabletDevice_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					fVar9 = (this.shownCursor).m_Width;
				}
				else {
				}
				iVar2 = Wardraft_CargoPlane_TabletDevice.CursorId;
				if (fVar9 <= 0.0) {
					pUVar6 = UnityEngine_Vector4_TypeInfo.static_fields;
					uVar8._4_4_ = (pUVar6.zeroVector).x;
					fVar13 = (pUVar6.zeroVector).y;
					fVar9 = (pUVar6.zeroVector).z;
					fVar10 = (pUVar6.zeroVector).w;
				}
				else {
					fVar13 = (this.shownCursor).m_XMin;
					fVar10 = (this.shownCursor).m_YMin;
					fVar14 = (this.shownCursor).m_Height;
					if ((Wardraft_CargoPlane_TabletDevice_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					uVar8._4_4_ = fVar13 * 0.0009765625;
					fVar9 = (fVar13 + fVar9) * 0.0009765625;
					fVar13 = 1.0 - (fVar10 + fVar14) / 640.0;
					fVar10 = 1.0 - fVar10 / 640.0;
				}
				if (pUVar7 == null) goto LAB_026fe31c;
				method_00 = 0x0;
				value_01.y = fVar13;
				value_01.x = uVar8._4_4_;
				value_01.w = fVar10;
				value_01.z = fVar9;
				UnityEngine_MaterialPropertyBlock.SetVector(pUVar7,iVar2,value_01);
				pWVar5 = this.ui;
				if (pWVar5 == null) goto LAB_026fe31c;
			}
			if ((((pWVar5._LiveDotRect_k__BackingField).m_XMin != (this.shownLiveDot).m_XMin) || ((pWVar5._LiveDotRect_k__BackingField).m_Height != (this.shownLiveDot).m_Height)) || (((pWVar5._LiveDotRect_k__BackingField).m_Width != (this.shownLiveDot).m_Width || ((pWVar5._LiveDotRect_k__BackingField).m_YMin != (this.shownLiveDot).m_YMin)))) {
				Wardraft_CargoPlane_TabletDevice.Begin(this,abStack_54,method_00);
				pWVar5 = this.ui;
				if (pWVar5 == null) goto LAB_026fe31c;
				fVar10 = (pWVar5._LiveDotRect_k__BackingField).m_Width;
				uVar12 = (pWVar5._LiveDotRect_k__BackingField).m_Height;
				uVar8._4_4_ = (pWVar5._LiveDotRect_k__BackingField).m_XMin;
				fVar13 = (pWVar5._LiveDotRect_k__BackingField).m_YMin;
				(this.shownLiveDot).m_Width = fVar10;
				(this.shownLiveDot).m_Height = (float)uVar12;
				(this.shownLiveDot).m_XMin = uVar8._4_4_;
				(this.shownLiveDot).m_YMin = fVar13;
				pUVar7 = this.mpb;
				if ((Wardraft_CargoPlane_TabletDevice_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					fVar10 = (this.shownLiveDot).m_Width;
				}
				else {
				}
				iVar2 = Wardraft_CargoPlane_TabletDevice.LiveDotId;
				if (fVar10 <= 0.0) {
					pUVar6 = UnityEngine_Vector4_TypeInfo.static_fields;
					uVar8._4_4_ = (pUVar6.zeroVector).x;
					fVar13 = (pUVar6.zeroVector).y;
					fVar9 = (pUVar6.zeroVector).z;
					fVar10 = (pUVar6.zeroVector).w;
				}
				else {
					fVar13 = (this.shownLiveDot).m_XMin;
					fVar14 = (this.shownLiveDot).m_YMin;
					fVar15 = (this.shownLiveDot).m_Height;
					if ((Wardraft_CargoPlane_TabletDevice_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					uVar8._4_4_ = fVar13 * 0.0009765625;
					fVar9 = (fVar13 + fVar10) * 0.0009765625;
					fVar13 = 1.0 - (fVar14 + fVar15) / 640.0;
					fVar10 = 1.0 - fVar14 / 640.0;
				}
				if (pUVar7 == null) goto LAB_026fe31c;
				value_02.y = fVar13;
				value_02.x = uVar8._4_4_;
				value_02.w = fVar10;
				value_02.z = fVar9;
				UnityEngine_MaterialPropertyBlock.SetVector(pUVar7,iVar2,value_02);
			}
			if (abStack_54[0] != false) {
				if (this.screen == null) {
		LAB_026fe31c:
					ThrowNullReferenceException();
				}
				UnityEngine_Renderer.SetPropertyBlock(this.screen,this.mpb);
			}
		}
		return;
	}

	private void Begin(ref bool change)
	{
		if (*change == false) {
			UnityEngine_Renderer.GetPropertyBlock(this.screen,this.mpb);
		}
		*change = true;
		return;
	}

	private static Vector4 PxRect(Rect r)
	{
		UnityEngine_Vector4_o UVar1;

		UVar1.x = r.m_XMin * 0.0009765625;
		UVar1.z = (r.m_Width + r.m_XMin) * 0.0009765625;
		UVar1.y = 1.0 - (r.m_Height + r.m_YMin) / 640.0;
		UVar1.w = 1.0 - r.m_YMin / 640.0;
		return UVar1;
	}

	private void Touch()
	{
		UnityEngine_Transform_o *__this_00;
		bool bVar1;
		bool bVar2;
		UnityEngine_Transform_o *pUVar3;
		Wardraft_Player_PlayerModelRig_o *__this_01;
		Wardraft_Player_FingerCurl_o *pWVar4;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_00;
		MethodInfo *in_x6;
		ulonglong uVar5;
		Wardraft_Combat_CombatNetwork_o *pWVar6;
		GorillaLocomotion_Player_o *x;
		Wardraft_Interaction_HandGrabber_o *pWVar7;
		uint side;
		UnityEngine_Transform_o *pUVar8;
		UnityEngine_Transform_array *pUVar9;
		UnityEngine_Transform_o *__this_02;
		uint uVar10;
		float fVar11;
		float fVar13;
		float fVar14;
		float fVar16;
		UnityEngine_Vector3_o UVar17;
		UnityEngine_Vector3_o UVar18;
		bool abStack_b8 [4];
		int iStack_b4;
		UnityEngine_Vector2_o UStack_b0;
		float fStack_a4;
		float fVar12;
		float fVar15;

		fStack_a4 = 0.0;
		UStack_b0.x = 0.0;
		UStack_b0.y = 0.0;
		iStack_b4 = 0;
		abStack_b8[0] = false;
		if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_CombatNetwork_TypeInfo,method);
			method = extraout_x1_00;
		}
		if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_CombatNetwork_TypeInfo,method);
		}
		pWVar6 = Wardraft_Combat_CombatNetwork._Main_k__BackingField;
		if (this.recallPhase != 0) goto LAB_026fda78;
		x = GorillaLocomotion_Player._instance;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(x,null);
		if ((bVar1) || ((pWVar6 != 0x0 && (pWVar6._LocalDead_k__BackingField != false)))) goto LAB_026fda78;
		pUVar3 = UnityEngine_Component.get_transform(this);
		if (pUVar3 == null) goto LAB_026fde60;
		UVar17 = UnityEngine_Transform.TransformPoint(pUVar3,(this.screenCenter).x,(this.screenCenter).y, (this.screenCenter).z);
		fVar15 = UVar17.z;
		fVar12 = UVar17.y;
		fVar14 = UVar17.x;
		if (x == null) goto LAB_026fde60;
		pUVar3 = x.leftHandFollower;
		__this_00 = x.rightHandFollower;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(pUVar3,null);
		if (bVar1) {
		LAB_026fda18:
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Equality(__this_00,null);
			if (bVar1) {
		LAB_026fda78:
				if ((this.touching != false) && (this.ui != null)) {
					Wardraft_CargoPlane_TabletUi.Release(this.ui);
				}
				this.touching = false;
				return;
			}
			if (__this_00 == null) goto LAB_026fde60;
			UVar17 = UnityEngine_Transform.get_position(__this_00);
			fVar11 = UVar17.x - fVar14;
			fVar13 = UVar17.y - fVar12;
			fVar16 = UVar17.z - fVar15;
			if (0.5 < fVar16 * fVar16 + fVar11 * fVar11 + fVar13 * fVar13) goto LAB_026fda78;
		}
		else {
			if (pUVar3 == null) goto LAB_026fde60;
			UVar17 = UnityEngine_Transform.get_position(pUVar3);
			fVar11 = UVar17.x - fVar14;
			fVar13 = UVar17.y - fVar12;
			fVar16 = UVar17.z - fVar15;
			if (0.5 < fVar16 * fVar16 + fVar11 * fVar11 + fVar13 * fVar13) goto LAB_026fda18;
		}
		if (this.grab == null) {
		LAB_026fde60:
			ThrowNullReferenceException();
		}
		pWVar7 = this.grab._Holder_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		method_00 = 0x0;
		bVar1 = UnityEngine_Object.op_Equality(pWVar7,null);
		uVar10 = 0xffffffff;
		if (!bVar1) {
			if ((this.grab == null) || (pWVar7 = this.grab._Holder_k__BackingField, pWVar7 == null)) goto LAB_026fde60;
			uVar10 = (uint)(pWVar7.handNode != 4);
		}
		fStack_a4 = 3.4028235e+38;
		UStack_b0.x = 0.0;
		UStack_b0.y = 0.0;
		iStack_b4 = -1;
		abStack_b8[0] = false;
		if ((Wardraft_CargoPlane_PlaneButton_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		__this_01 = Wardraft_CargoPlane_PlaneButton.LocalRig();
		side = 0;
		bVar1 = true;
		LAB_026fdb6c:
		if (side == uVar10) goto LAB_026fdc8c;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Equality(__this_01,null);
		if (bVar2) {
			pUVar8 = pUVar3;
			if (!bVar1) {
				pUVar8 = __this_00;
			}
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			method_00 = 0x0;
			bVar2 = UnityEngine_Object.op_Inequality(pUVar8,null);
			if (!bVar2) goto LAB_026fdc8c;
			if (pUVar8 == null) goto LAB_026fde60;
			UVar17 = UnityEngine_Transform.get_position(pUVar8);
			fVar16 = UVar17.z;
			fVar13 = UVar17.y;
			fVar11 = UVar17.x;
		}
		else {
			if (__this_01 == null) goto LAB_026fde60;
			method_00 = 0x0;
			pWVar4 = Wardraft_Player_PlayerModelRig.Fingers(__this_01,bVar1);
			if (((pWVar4 == null) || (pUVar9 = pWVar4.index, pUVar9 == null)) || (uVar5 = pUVar9.Length, uVar5 == 0)) goto LAB_026fdc8c;
			pUVar8 = *(UnityEngine_Transform_o **) ((long)pUVar9.m_Items + ((long)((uVar5 << 0x20) + -0x100000000) >> 0x1d));
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			method_00 = 0x0;
			bVar2 = UnityEngine_Object.op_Equality(pUVar8,null);
			if (bVar2) goto LAB_026fdc8c;
			if (pUVar8 == null) goto LAB_026fde60;
			UVar17 = UnityEngine_Transform.get_position(pUVar8);
			fVar11 = UVar17.x - fVar14;
			fVar13 = UVar17.y - fVar12;
			fVar16 = UVar17.z - fVar15;
			if (0.09 < fVar16 * fVar16 + fVar11 * fVar11 + fVar13 * fVar13) goto LAB_026fdc8c;
			if ((int)pUVar9.Length < 2) {
				__this_02 = 0x0;
			}
			else {
				__this_02 = *(UnityEngine_Transform_o **) ((long)pUVar9.m_Items + ((long)((pUVar9.Length << 0x20) + -0x200000000) >> 0x1d));
			}
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(__this_02,null);
			UVar17 = UnityEngine_Transform.get_position(pUVar8);
			fVar16 = UVar17.z;
			fVar13 = UVar17.y;
			fVar11 = UVar17.x;
			if (!bVar2) goto LAB_026fdbec;
			UVar17 = UnityEngine_Transform.get_position(pUVar8);
			if (__this_02 == null) goto LAB_026fde60;
			UVar18 = UnityEngine_Transform.get_position(__this_02);
			fVar11 = fVar11 + (UVar17.x - UVar18.x) * 0.85;
			fVar13 = fVar13 + (UVar17.y - UVar18.y) * 0.85;
			fVar16 = fVar16 + (UVar17.z - UVar18.z) * 0.85;
		}
		LAB_026fdbec:
		method_00 = &fStack_a4;
		UVar17.y = fVar13;
		UVar17.x = fVar11;
		UVar17.z = fVar16;
		Wardraft_CargoPlane_TabletDevice.Test(this,UVar17,side,(float *)method_00,&UStack_b0,&iStack_b4,abStack_b8,in_x6);
		LAB_026fdc8c:
		side = 1;
		bVar2 = bVar1 == false;
		bVar1 = false;
		if (bVar2) goto LAB_026fdd8c;
		goto LAB_026fdb6c;
		LAB_026fdd8c:
		fVar14 = this.fingertipRadius + this.touchSlop;
		if (fVar14 < fStack_a4) {
			if ((fVar14 + 0.002 < fStack_a4) && (this.touching != false)) {
				if (this.ui != null) {
					Wardraft_CargoPlane_TabletUi.Release(this.ui);
				}
				this.touching = false;
			}
			goto LAB_026fddec;
		}
		if (this.touching == false) {
			if (this.armed == false) goto LAB_026fddec;
			fVar14 = UnityEngine_Time.get_unscaledTime();
			if (this.tapCooldown <= fVar14 - this.lastTap) {
				this.touching = true;
				this.armed = false;
				fVar14 = UnityEngine_Time.get_unscaledTime();
				this.lastTap = fVar14;
				Wardraft_CargoPlane_TabletDevice.Tap(this,UStack_b0,iStack_b4,method_00);
				goto LAB_026fddec;
			}
			if (this.touching == false) goto LAB_026fddec;
		}
		if (this.ui != null) {
			Wardraft_CargoPlane_TabletUi.Drag(this.ui,UStack_b0);
		LAB_026fddec:
			if (this.armed != false || abStack_b8[0] != false) {
				return;
			}
			this.armed = true;
			return;
		}
		goto LAB_026fde60;
	}

	private void EndTouch()
	{
		if ((this.touching != false) && (this.ui != null)) {
			Wardraft_CargoPlane_TabletUi.Release(this.ui);
		}
		this.touching = false;
		return;
	}

	private void Test(Vector3 world, int side, ref float best, ref Vector2 bestPx, ref int bestSide, ref bool anyNear)
	{
		bool bVar1;
		UnityEngine_Transform_o *__this_00;
		float fVar2;
		float fVar3;
		float fVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		UnityEngine_Vector3_o UVar8;

		__this_00 = UnityEngine_Component.get_transform(this);
		if (__this_00 != null) {
			UVar8 = UnityEngine_Transform.InverseTransformPoint(__this_00,world);
			fVar5 = (this.screenCenter).x;
			fVar4 = (this.screenSize).x * 0.5;
			if (ABS(UVar8.x - fVar5) <= fVar4 + 0.004) {
				fVar2 = UVar8.y - (this.screenCenter).y;
				fVar6 = (this.screenSize).y * 0.5;
				if ((ABS(fVar2) <= fVar6 + 0.004) && (fVar7 = UVar8.z - (this.screenCenter).z, fVar7 <= 0.02)) {
					fVar3 = -fVar7;
					if (fVar3 < this.fingertipRadius + this.liftHeight) {
						*anyNear = true;
					}
					if ((fVar3 < *best) && ((fVar7 <= 0.006 || (this.touching != false)))) {
						*best = fVar3;
						*bestSide = side;
						fVar4 = ((UVar8.x - fVar5) + fVar4) / (this.screenSize).x;
						fVar5 = (fVar2 + fVar6) / (this.screenSize).y;
						bVar1 = fVar4 < 0.0;
						if (1.0 < fVar4) {
							fVar4 = 1.0;
						}
						fVar4 = fVar4 * 1024.0;
						fVar2 = fVar5;
						if (1.0 < fVar5) {
							fVar2 = 1.0;
						}
						if (bVar1) {
							fVar4 = 0.0;
						}
						fVar2 = (1.0 - fVar2) * 640.0;
						if (fVar5 < 0.0) {
							fVar2 = 640.0;
						}
						bestPx.x = fVar4;
						bestPx.y = fVar2;
					}
				}
			}
			return;
		}
		ThrowNullReferenceException();
	}

	private void Tap(Vector2 px, int side)
	{
		int nameID;
		Il2CppObject *__this_00;
		bool bVar1;
		bool bVar2;
		UnityEngine_Transform_o *__this_01;
		System_Collections_Generic_List_HandGrabber__o *__this_02;
		Wardraft_CargoPlane_TabletUi_o *pWVar3;
		UnityEngine_Object_o *x;
		UnityEngine_MaterialPropertyBlock_o *pUVar4;
		float fVar5;
		float fVar6;
		UnityEngine_Vector3_o position;
		UnityEngine_Vector4_o value;
		System_Collections_Generic_List_Enumerator_T__o SStack_88;
		System_Collections_Generic_List_Enumerator_T__o SStack_70;

		SStack_70._list = 0x0;
		SStack_70._index = 0;
		SStack_70._version = 0;
		SStack_70._current = 0x0;
		if (this.ui != null) {
			bVar1 = Wardraft_CargoPlane_TabletUi.Tap(this.ui,px);
			__this_01 = UnityEngine_Component.get_transform(this);
			if (__this_01 != null) {
				position = UnityEngine_Transform.TransformPoint(__this_01,(this.screenCenter).x,(this.screenCenter).y, (this.screenCenter).z);
				Wardraft_Audio_UiSounds.PlayTabletTap(position,1.0);
				if ((Wardraft_Interaction_HandGrabber_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				__this_02 = Wardraft_Interaction_HandGrabber.All;
				if (__this_02 != null) {
					System_Collections_Generic_List<object>.GetEnumerator(&SStack_88,__this_02,  Method_System_Collections_Generic_List<HandGrabber>_GetEnumerator__);
					SStack_70._index = SStack_88._index;
					SStack_70._version = SStack_88._version;
					SStack_70._list = SStack_88._list;
					SStack_70._current = SStack_88._current;
					do {
						do {
							bVar2 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_70,  Method_System_Collections_Generic_List_Enumerator<HandGrabber>_MoveNext__);
							__this_00 = SStack_70._current;
							if (!bVar2) goto LAB_026ff0e0;
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar2 = UnityEngine_Object.op_Inequality(__this_00,null);
						} while (!bVar2);
					} while ((side == 0) == (*(int *)((long)__this_00 + 0x20) != 4));
					Wardraft_Interaction_HandGrabber.Haptic(__this_00,this.hapticAmplitude, this.hapticDuration);
		LAB_026ff0e0:
					System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_70,  Method_System_Collections_Generic_List_Enumerator<HandGrabber>_Dispose__);
					if (bVar1) {
						x = this.screen;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar1 = UnityEngine_Object.op_Inequality(x,null);
						if (bVar1) {
							if (this.screen != null) {
								UnityEngine_Renderer.GetPropertyBlock(this.screen,this.mpb);
								pUVar4 = this.mpb;
								if ((Wardraft_CargoPlane_TabletDevice_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								pWVar3 = this.ui;
								if ((pWVar3 != null) && (pUVar4 != null)) {
									fVar5 = (pWVar3._LastHitRect_k__BackingField).m_XMin;
									fVar6 = (pWVar3._LastHitRect_k__BackingField).m_YMin;
									value.w = 1.0 - fVar6 / 640.0;
									value.z = (fVar5 + (pWVar3._LastHitRect_k__BackingField).m_Width) * 0.0009765625;
									value.y = 1.0 - (fVar6 + (pWVar3._LastHitRect_k__BackingField).m_Height) / 640.0;
									value.x = fVar5 * 0.0009765625;
									UnityEngine_MaterialPropertyBlock.SetVector(pUVar4,Wardraft_CargoPlane_TabletDevice.FlashId, value);
									pUVar4 = this.mpb;
									nameID = Wardraft_CargoPlane_TabletDevice.FlashTId;
									fVar5 = UnityEngine_Time.get_timeSinceLevelLoad();
									if (pUVar4 != null) {
										UnityEngine_MaterialPropertyBlock.SetFloat(pUVar4,nameID,fVar5);
										if (this.screen != null) {
											UnityEngine_Renderer.SetPropertyBlock(this.screen,this.mpb);
											return;
										}
									}
								}
							}
							goto LAB_026ff208;
						}
					}
					return;
				}
			}
		}
		LAB_026ff208:
		ThrowNullReferenceException();
	}

	private void OnGrabbed(HandGrabber hand)
	{
		bool bVar1;
		bool bVar2;
		ulong uVar3;
		System_Boolean_array *pSVar4;
		Wardraft_CargoPlane_TabletDock_o *pWVar5;

		bVar2 = this._Docked_k__BackingField;
		this._Docked_k__BackingField = false;
		pWVar5 = this.dock;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar5,null);
		if (bVar1) {
			if (this.dock == null) goto LAB_026ff3d4;
			Wardraft_CargoPlane_TabletDock.SetDocked(this.dock,false);
			if (bVar2 != false && bVar1) goto LAB_026ff320;
		}
		else if (bVar2 != false) {
		LAB_026ff320:
			pWVar5 = this.dock;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(pWVar5,null);
			if (bVar2) {
				if (this.dock == null) goto LAB_026ff3d4;
				Wardraft_CargoPlane_TabletDock.PlayUndock(this.dock);
			}
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Inequality(hand,null);
		if (bVar2) {
			if (hand == null) goto LAB_026ff3d4;
			uVar3 = (ulong)(hand.handNode != 4);
		}
		else {
			uVar3 = 1;
		}
		pSVar4 = this.solved;
		if (pSVar4 != null) {
			if (pSVar4[uVar3] == false) {
				this.solveSide = (uint)uVar3;
				this.solveFrames = 2;
			}
			return;
		}
		LAB_026ff3d4:
		ThrowNullReferenceException();
	}

	private float Sdf(Vector3 l)
	{
		MethodInfo *extraout_x1;
		float fVar1;
		float fVar2;
		float fVar3;
		float fVar4;
		float fVar5;

		fVar1 = ABS(l.x) - (this.solidHalf).x;
		fVar2 = ABS(l.y) - (this.solidHalf).y;
		fVar3 = ABS(l.z - (this.solidFront + this.solidBack) * 0.5) - (this.solidBack - this.solidFront) * 0.5;
		fVar5 = fVar1;
		if (fVar1 <= 0.0) {
			fVar5 = 0.0;
		}
		fVar4 = fVar2;
		if (fVar2 <= 0.0) {
			fVar4 = 0.0;
		}
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(System_Math_TypeInfo,method);
		}
		if (fVar2 <= fVar3) {
			fVar2 = fVar3;
		}
		if (fVar1 <= fVar2) {
			fVar1 = fVar2;
		}
		fVar1 = (float)NEON_fminnm(fVar1,0);
		return SQRT(fVar5 * fVar5 + fVar4 * fVar4 + fVar3 * fVar3) + fVar1;
	}

	private bool OnScreenFace(Vector3 l, float margin)
	{
		if ((l.z < (this.screenCenter).z + margin) && (ABS(l.x - (this.screenCenter).x) < (this.screenSize).x * 0.5 + 0.003)) {
			return ABS(l.y - (this.screenCenter).y) < (this.screenSize).y * 0.5 + 0.003;
		}
		return false;
	}

	private static Vector3 Tip(Transform[] chain)
	{
		bool bVar1;
		ulonglong uVar2;
		UnityEngine_Transform_o *this;
		UnityEngine_Transform_o *__this_00;
		float fVar3;
		float fVar4;
		float fVar5;
		UnityEngine_Vector3_o UVar6;
		UnityEngine_Vector3_o UVar7;
		undefined1 auVar8 [16];

		auVar8._8_8_ = method;
		auVar8._0_8_ = chain;
		fVar3 = 0.0;
		if ((chain != null) && (uVar2 = chain.Length, uVar2 != 0)) {
			if ((int)uVar2 == 0) {
				ThrowIndexOutOfRangeException(auVar8._0_8_,auVar8._8_8_);
			}
			if ((int)uVar2 < 2) {
				this = 0x0;
			}
			else {
				this = *(UnityEngine_Transform_o **) ((long)chain.m_Items + ((long)((uVar2 << 0x20) + -0x200000000) >> 0x1d));
			}
			__this_00 = *(UnityEngine_Transform_o **) ((long)chain.m_Items + ((long)((uVar2 << 0x20) + -0x100000000) >> 0x1d));
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Equality(__this_00,null);
			if (!bVar1) {
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Inequality(this,null);
				if (__this_00 == null) {
		LAB_026ff68c:
					ThrowNullReferenceException();
				}
				UVar6 = UnityEngine_Transform.get_position(__this_00);
				fVar5 = UVar6.z;
				fVar3 = UVar6.y;
				fVar4 = UVar6.x;
				if (bVar1) {
					UVar6 = UnityEngine_Transform.get_position(__this_00);
					if (this == null) goto LAB_026ff68c;
					UVar7 = UnityEngine_Transform.get_position(this);
					fVar4 = fVar4 + (UVar6.x - UVar7.x) * 0.85;
					fVar3 = fVar3 + (UVar6.y - UVar7.y) * 0.85;
					fVar5 = fVar5 + (UVar6.z - UVar7.z) * 0.85;
				}
				goto LAB_026ff5c8;
			}
		}
		fVar4 = NAN;
		fVar5 = 0.0;
		LAB_026ff5c8:
		UVar6.y = fVar3;
		UVar6.x = fVar4;
		UVar6.z = fVar5;
		return UVar6;
	}

	private bool AllowGrab(HandGrabber hand)
	{
		int iVar1;
		UnityEngine_Vector3_o *pUVar2;
		UnityEngine_Vector3_o *pUVar3;
		bool bVar4;
		Wardraft_Player_PlayerModelRig_o *__this_00;
		UnityEngine_Transform_o *pUVar5;
		UnityEngine_Transform_o *__this_01;
		Wardraft_Player_FingerCurl_o *pWVar6;
		Wardraft_Player_ArmIK_o *pWVar7;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_02;
		MethodInfo *method_03;
		MethodInfo *method_04;
		MethodInfo *pMVar8;
		UnityEngine_Vector3_o *pUVar9;
		UnityEngine_Vector3_StaticFields *pUVar10;
		UnityEngine_Transform_array *chain;
		float fVar11;
		UnityEngine_Vector3_o UVar12;
		UnityEngine_Vector3_o UVar13;
		UnityEngine_Vector3_o UVar14;
		UnityEngine_Vector3_o position;
		UnityEngine_Quaternion_o rotation;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar4 = UnityEngine_Object.op_Equality(hand,null);
		if (((bVar4) || (this.recallPhase != 0)) || (this.touching != false)) {
		LAB_026ff72c:
			bVar4 = false;
		}
		else {
			if (hand == null) goto LAB_026ffb0c;
			iVar1 = hand.handNode;
			if ((Wardraft_CargoPlane_PlaneButton_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			__this_00 = Wardraft_CargoPlane_PlaneButton.LocalRig();
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar4 = UnityEngine_Object.op_Equality(__this_00,null);
			if (bVar4) {
				pUVar5 = UnityEngine_Component.get_transform(this);
				__this_01 = UnityEngine_Component.get_transform(hand);
				if ((__this_01 == null) || (UVar12 = UnityEngine_Transform.get_position(__this_01), pUVar5 == null)) goto LAB_026ffb0c;
				UVar12 = UnityEngine_Transform.InverseTransformPoint(pUVar5,UVar12);
				fVar11 = Wardraft_CargoPlane_TabletDevice.Sdf(this,UVar12,method_00);
				if (fVar11 <= this.grabTouch) {
					bVar4 = Wardraft_CargoPlane_TabletDevice.OnScreenFace(this,UVar12,0.01,method_01);
					return !bVar4;
				}
				goto LAB_026ff72c;
			}
			if (__this_00 == null) goto LAB_026ffb0c;
			pWVar6 = Wardraft_Player_PlayerModelRig.Fingers(__this_00,iVar1 == 4);
			if (pWVar6 == null) {
				chain = 0x0;
			}
			else {
				chain = pWVar6.index;
			}
			pMVar8 = extraout_x1;
			if ((Wardraft_CargoPlane_TabletDevice_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar8 = extraout_x1_00;
			}
			UVar12 = Wardraft_CargoPlane_TabletDevice.Tip(chain,pMVar8);
			if ((uint)ABS(UVar12.x) < 0x7f800001) {
				pUVar5 = UnityEngine_Component.get_transform(this);
				if (pUVar5 == null) goto LAB_026ffb0c;
				UVar12 = UnityEngine_Transform.InverseTransformPoint(pUVar5,UVar12);
				bVar4 = Wardraft_CargoPlane_TabletDevice.OnScreenFace(this,UVar12,0.02,method_02);
				if ((bVar4) && (fVar11 = Wardraft_CargoPlane_TabletDevice.Sdf(this,UVar12,method_03), fVar11 < 0.02)) goto LAB_026ff72c;
			}
			pMVar8 = 0x0;
			pWVar7 = Wardraft_Player_PlayerModelRig.Arm(__this_00,iVar1 == 4);
			if (pWVar7 == null) {
		LAB_026ffae0:
				if ((pWVar6 == null) || ((bVar4 = Wardraft_CargoPlane_TabletDevice.TouchesChain(this,pWVar6.grip,pMVar8), !bVar4 && (bVar4 = Wardraft_CargoPlane_TabletDevice.TouchesChain(this,pWVar6.thumb,pMVar8), !bVar4)))) goto LAB_026ff72c;
			}
			else {
				pUVar5 = pWVar7.hand;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pMVar8 = 0x0;
				bVar4 = UnityEngine_Object.op_Inequality(pUVar5,null);
				if (!bVar4) goto LAB_026ffae0;
				pMVar8 = 0x0;
				rotation = Wardraft_Player_PlayerModelRig.HandAnatomyRotation(__this_00,iVar1 == 4);
				if (iVar1 == 4) {
					pUVar10 = UnityEngine_Vector3_TypeInfo.static_fields;
					pUVar9 = &pUVar10.rightVector;
					pUVar2 = &pUVar10.rightVector;
					pUVar3 = &pUVar10.rightVector;
				}
				else {
					pUVar10 = UnityEngine_Vector3_TypeInfo.static_fields;
					pUVar9 = &pUVar10.leftVector;
					pUVar2 = &pUVar10.leftVector;
					pUVar3 = &pUVar10.leftVector;
				}
				UVar12.z = pUVar3.z;
				UVar12.y = pUVar2.y;
				UVar12.x = pUVar9.x;
				UVar12 = UnityEngine_Quaternion.op_Multiply(rotation,UVar12);
				if (pWVar7.hand == null) {
		LAB_026ffb0c:
					ThrowNullReferenceException();
				}
				UVar13 = UnityEngine_Transform.get_position(pWVar7.hand);
				UVar14 = UnityEngine_Quaternion.op_Multiply(rotation,UnityEngine_Vector3.forwardVector);
				pUVar5 = UnityEngine_Component.get_transform(this);
				if (pUVar5 == null) goto LAB_026ffb0c;
				position.z = UVar12.z * 0.012 + UVar13.z + UVar14.z * 0.045;
				position.y = UVar12.y * 0.012 + UVar13.y + UVar14.y * 0.045;
				position.x = UVar12.x * 0.012 + UVar13.x + UVar14.x * 0.045;
				UVar12 = UnityEngine_Transform.InverseTransformPoint(pUVar5,position);
				bVar4 = Wardraft_CargoPlane_TabletDevice.Touches(this,UVar12,method_04);
				if (!bVar4) goto LAB_026ffae0;
			}
			bVar4 = true;
		}
		return bVar4;
	}

	private bool Touches(Vector3 l)
	{
		bool bVar1;
		MethodInfo *method_00;
		float fVar2;

		fVar2 = Wardraft_CargoPlane_TabletDevice.Sdf(this,l,method);
		if (fVar2 <= this.grabTouch) {
			bVar1 = Wardraft_CargoPlane_TabletDevice.OnScreenFace(this,l,0.004,method_00);
			bVar1 = !bVar1;
		}
		else {
			bVar1 = false;
		}
		return bVar1;
	}

	private bool TouchesChain(Transform[] chain)
	{
		uint uVar1;
		bool bVar2;
		MethodInfo *method_00;
		UnityEngine_Transform_array *extraout_x1;
		UnityEngine_Transform_array *extraout_x1_00;
		MethodInfo *method_01;
		UnityEngine_Transform_array *extraout_x1_01;
		UnityEngine_Transform_array *method_02;
		UnityEngine_Transform_array *extraout_x1_02;
		MethodInfo *method_03;
		ulong uVar3;
		long lVar4;
		UnityEngine_Transform_o *pUVar5;
		long lVar6;
		float fVar7;
		UnityEngine_Vector3_o UVar8;

		method_02 = chain;
		if (chain != null) {
			if (1 < (int)chain.Length) {
				uVar3 = chain.Length & 0xffffffff;
				lVar6 = 5;
				do {
					if (uVar3 <= lVar6 - 4U) {
		LAB_026ffd20:
						ThrowIndexOutOfRangeException();
					}
					pUVar5 = chain[lVar6 + -4];
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar2 = UnityEngine_Object.op_Inequality(pUVar5,null);
					method_02 = extraout_x1_00;
					if (bVar2) {
						pUVar5 = UnityEngine_Component.get_transform(this);
						if ((ulong)(uint)chain.Length <= lVar6 - 4U) goto LAB_026ffd20;
						if ((chain[lVar6 + -4] == null) || (UVar8 = UnityEngine_Transform.get_position(chain[lVar6 + -4]), pUVar5 == null)) goto LAB_026ffd24;
						UVar8 = UnityEngine_Transform.InverseTransformPoint(pUVar5,UVar8);
						bVar2 = Wardraft_CargoPlane_TabletDevice.Touches(this,UVar8,method_01);
						method_02 = extraout_x1_01;
						if (bVar2) {
							return true;
						}
					}
					uVar1 = (uint)chain.Length;
					uVar3 = (ulong)uVar1;
					lVar4 = lVar6 + -3;
					lVar6 = lVar6 + 1;
				} while (lVar4 < (int)uVar1);
			}
			if ((Wardraft_CargoPlane_TabletDevice_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				method_02 = extraout_x1_02;
			}
			UVar8 = Wardraft_CargoPlane_TabletDevice.Tip(chain,method_02);
			if ((uint)ABS(UVar8.x) < 0x7f800001) {
				pUVar5 = UnityEngine_Component.get_transform(this);
				if (pUVar5 != null) {
					UVar8 = UnityEngine_Transform.InverseTransformPoint(pUVar5,UVar8);
					fVar7 = Wardraft_CargoPlane_TabletDevice.Sdf(this,UVar8,method_03);
					if (fVar7 <= this.grabTouch) {
						bVar2 = Wardraft_CargoPlane_TabletDevice.OnScreenFace(this,UVar8,0.004,method_00);
						bVar2 = !bVar2;
					}
					else {
						bVar2 = false;
					}
					return bVar2;
				}
		LAB_026ffd24:
				ThrowNullReferenceException();
			}
		}
		return false;
	}

	private void StepContactSolve()
	{
		System_Collections_Generic_Dictionary_HandPose__ValueTuple_FingerPose__FingerPose__FingerPose__FingerPose___o **ppSVar1;
		Wardraft_Interaction_FingerPose_o *pWVar2;
		Wardraft_Interaction_FingerPose_o *pWVar3;
		System_String_o **ppSVar4;
		int iVar5;
		MethodInfo *method_00;
		bool bVar6;
		bool bVar7;
		Wardraft_Player_PlayerModelRig_o *__this_00;
		Wardraft_Interaction_HandGrabPoint_o *__this_01;
		Wardraft_Player_FingerCurl_o *f;
		System_Collections_Generic_Dictionary_TKey__TValue__o *pSVar8;
		System_Object_array *args;
		long lVar9;
		Il2CppObject *pIVar10;
		System_String_o *pSVar11;
		undefined8 uVar12;
		MethodInfo *extraout_x1;
		Wardraft_Interaction_FingerPose_o *pWVar13;
		Wardraft_Interaction_FingerPose_o *in_x4;
		System_Boolean_array *pSVar14;
		Wardraft_Interaction_HandGrabber_o *x;
		Wardraft_Interaction_HandPose_o *x_00;
		System_String_o *pSVar15;
		uint uVar16;
		float fStack_224;
		Wardraft_Interaction_FingerPose_o WStack_220;
		Wardraft_Interaction_FingerPose_o WStack_200;
		Wardraft_Interaction_FingerPose_o WStack_1e0;
		UnityEngine_Vector3_o UStack_1c0;
		float fStack_1b0;
		UnityEngine_Vector3_o UStack_1a0;
		float fStack_190;
		UnityEngine_Vector3_o UStack_180;
		float fStack_170;
		System_ValueTuple_FingerPose__FingerPose__FingerPose__FingerPose__o SStack_160;
		Wardraft_Interaction_FingerPose_o WStack_110;
		Wardraft_Interaction_FingerPose_o WStack_f0;
		Wardraft_Interaction_FingerPose_o WStack_d0;
		System_ValueTuple_FingerPose__FingerPose__FingerPose__FingerPose__o SStack_b0;

		if (this.grab == null) goto LAB_026fed14;
		x = this.grab._Holder_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar6 = UnityEngine_Object.op_Equality(x,null);
		if (bVar6) {
			bVar6 = false;
			uVar16 = 0xffffffff;
		}
		else {
			if (x == null) goto LAB_026fed14;
			bVar6 = x.handNode == 4;
			uVar16 = (uint)!bVar6;
		}
		if (uVar16 == this.solveSide) {
			if ((Wardraft_CargoPlane_PlaneButton_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			__this_00 = Wardraft_CargoPlane_PlaneButton.LocalRig();
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar7 = UnityEngine_Object.op_Equality(__this_00,null);
			if (!bVar7) {
				if (__this_00 != null) {
					bVar7 = Wardraft_Player_PlayerModelRig.IsHandOverridden(__this_00,bVar6);
					if (!bVar7) {
						return;
					}
					iVar5 = this.solveFrames + -1;
					this.solveFrames = iVar5;
					if (0 < iVar5) {
						return;
					}
					this.solveSide = -1;
					__this_01 =  UnityEngine_Component.GetComponentInChildren<object>(this,  Method_UnityEngine_Component_GetComponentInChildren<HandGrabPoint>__);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					bVar7 = UnityEngine_Object.op_Inequality(__this_01,null);
					x_00 = 0x0;
					if (bVar7) {
						if (__this_01 == null) goto LAB_026fed14;
						x_00 = Wardraft_Interaction_HandGrabPoint.GetPose(__this_01,bVar6);
					}
					f = Wardraft_Player_PlayerModelRig.Fingers(__this_00,bVar6);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					bVar7 = UnityEngine_Object.op_Equality(x_00,null);
					if (f == null) {
						return;
					}
					if (bVar7) {
						return;
					}
					pSVar8 = this.original;
					ppSVar1 = &this.original;
					if (pSVar8 == null) {
						pSVar8 =  func_0x02600c80(System_Collections_Generic_Dictionary<HandPose,_ValueTuple<FingerPose,_FingerPose,_FingerPose,_FingerPose>>_TypeInfo);
						System_Collections_Generic_Dictionary<object,_ValueTuple<FingerPose,_FingerPose,_FingerPose,_FingerPose>>.ctor(pSVar8, Method_System_Collections_Generic_Dictionary<HandPose,_ValueTuple<FingerPose,_FingerPose,_FingerPose,_FingerPose>>__ctor__);
						*ppSVar1 = pSVar8;
						func_0x026009b8(ppSVar1,pSVar8);
						pSVar8 = *ppSVar1;
						if (pSVar8 == null) goto LAB_026fed14;
					}
					bVar7 = System_Collections_Generic_Dictionary<object,_ValueTuple<FingerPose,_FingerPose,_FingerPose,_FingerPose>>.ContainsKey(pSVar8,x_00,  Method_System_Collections_Generic_Dictionary<HandPose,_ValueTuple<FingerPose,_FingerPose,_FingerPose,_FingerPose>>_ContainsKey__);
					if (bVar7) {
		LAB_026fe854:
						WStack_1e0.twist = (x_00.index).twist;
						WStack_1e0._8_8_ = *(undefined8 *)&(x_00.index).curl.z;
						WStack_1e0.curl.x = (x_00.index).curl.x;
						WStack_1e0.curl.y = (x_00.index).curl.y;
						Wardraft_CargoPlane_TabletDevice.SolveCurl(&SStack_160.Item1,this,f,1,&WStack_1e0,in_x4);
						pWVar2 = &x_00.index;
						SStack_b0.Item1.curl.z = SStack_160.Item1.curl.z;
						SStack_b0.Item1.spread = SStack_160.Item1.spread;
						SStack_b0.Item1.curl.x = SStack_160.Item1.curl.x;
						SStack_b0.Item1.curl.y = SStack_160.Item1.curl.y;
						SStack_b0.Item1.twist = SStack_160.Item1.twist;
						(x_00.index).twist = SStack_160.Item1.twist;
						*(undefined8 *)&(x_00.index).curl.z = SStack_160.Item1._8_8_;
						(pWVar2.curl).x = SStack_160.Item1.curl.x;
						(pWVar2.curl).y = SStack_160.Item1.curl.y;
						WStack_200.twist = (x_00.grip).twist;
						WStack_200._8_8_ = *(undefined8 *)&(x_00.grip).curl.z;
						WStack_200.curl.x = (x_00.grip).curl.x;
						WStack_200.curl.y = (x_00.grip).curl.y;
						(x_00.indexPulled).twist = SStack_160.Item1.twist;
						*(undefined8 *)&(x_00.indexPulled).curl.z = SStack_160.Item1._8_8_;
						(x_00.indexPulled).curl.x = SStack_160.Item1.curl.x;
						(x_00.indexPulled).curl.y = SStack_160.Item1.curl.y;
						pWVar13 = &WStack_200;
						Wardraft_CargoPlane_TabletDevice.SolveCurl(&WStack_d0,this,f,2,pWVar13,in_x4);
						pWVar3 = &x_00.grip;
						SStack_160.Item1.curl.z = WStack_d0.curl.z;
						SStack_160.Item1.spread = WStack_d0.spread;
						SStack_160.Item1.curl.x = WStack_d0.curl.x;
						SStack_160.Item1.curl.y = WStack_d0.curl.y;
						SStack_160.Item1.twist = WStack_d0.twist;
						(x_00.grip).twist = WStack_d0.twist;
						*(undefined8 *)&(x_00.grip).curl.z = WStack_d0._8_8_;
						(pWVar3.curl).x = WStack_d0.curl.x;
						(pWVar3.curl).y = WStack_d0.curl.y;
						WStack_220.twist = (x_00.thumb).twist;
						WStack_220._8_8_ = *(undefined8 *)&(x_00.thumb).curl.z;
						WStack_220.curl.x = (x_00.thumb).curl.x;
						WStack_220.curl.y = (x_00.thumb).curl.y;
						Wardraft_CargoPlane_TabletDevice.SolveThumb(&WStack_f0,this,f,&WStack_220,pWVar13);
						pWVar13 = &x_00.thumb;
						WStack_d0.curl.z = WStack_f0.curl.z;
						WStack_d0.spread = WStack_f0.spread;
						WStack_d0.curl.x = WStack_f0.curl.x;
						WStack_d0.curl.y = WStack_f0.curl.y;
						WStack_d0.twist = WStack_f0.twist;
						(x_00.thumb).twist = WStack_f0.twist;
						*(undefined8 *)&(x_00.thumb).curl.z = WStack_f0._8_8_;
						(pWVar13.curl).x = WStack_f0.curl.x;
						(pWVar13.curl).y = WStack_f0.curl.y;
						pSVar14 = this.solved;
						pSVar14[uVar16] = true;
						args = func_0x02600adc(object___TypeInfo,7);
						pSVar11 = "[Plane] Tablet {0} hold: fingers fitted onto the tablet (index {1:F0}/{2:F0}, grip {3:F0}/{4:F0}, thumb {5:F0}/{6:F0} deg).";
						ppSVar4 = &"left";
						if (!bVar6) {
							ppSVar4 = &"right";
						}
						pSVar15 = *ppSVar4;
						if ((pSVar15 != null) && (lVar9 = func_0x02600b70(pSVar15,(((args.obj).klass)._1).element_class), lVar9 == 0))
						{
							uVar12 = func_0x02600cac();
							FUN_02600b5c(uVar12,0);
						}
						args[0] = pSVar15;
						func_0x026009b8(args.m_Items,pSVar15);
						SStack_b0.Item1.curl.x = (pWVar2.curl).x;
						pIVar10 = func_0x02600b74(float_TypeInfo,&SStack_b0);
						if ((pIVar10 != null) && (lVar9 = func_0x02600b70(pIVar10,(((args.obj).klass)._1).element_class), lVar9 == 0))
						{
							uVar12 = func_0x02600cac();
							FUN_02600b5c(uVar12,0);
						}
						args[1] = pIVar10;
						func_0x026009b8(args.m_Items + 1,pIVar10);
						SStack_160.Item1.curl.x = (x_00.index).curl.y;
						pIVar10 = func_0x02600b74(float_TypeInfo,&SStack_160);
						if ((pIVar10 != null) && (lVar9 = func_0x02600b70(pIVar10,(((args.obj).klass)._1).element_class), lVar9 == 0))
						{
							uVar12 = func_0x02600cac();
							FUN_02600b5c(uVar12,0);
						}
						args[2] = pIVar10;
						func_0x026009b8(args.m_Items + 2,pIVar10);
						WStack_d0.curl.x = (pWVar3.curl).x;
						pIVar10 = func_0x02600b74(float_TypeInfo,&WStack_d0);
						if ((pIVar10 != null) && (lVar9 = func_0x02600b70(pIVar10,(((args.obj).klass)._1).element_class), lVar9 == 0))
						{
							uVar12 = func_0x02600cac();
							FUN_02600b5c(uVar12,0);
						}
						args[3] = pIVar10;
						func_0x026009b8(args.m_Items + 3,pIVar10);
						WStack_f0.curl.x = (x_00.grip).curl.y;
						pIVar10 = func_0x02600b74(float_TypeInfo,&WStack_f0);
						if ((pIVar10 != null) && (lVar9 = func_0x02600b70(pIVar10,(((args.obj).klass)._1).element_class), lVar9 == 0))
						{
							uVar12 = func_0x02600cac();
							FUN_02600b5c(uVar12,0);
						}
						args[4] = pIVar10;
						func_0x026009b8(args.m_Items + 4,pIVar10);
						WStack_110.curl.x = (pWVar13.curl).x;
						pIVar10 = func_0x02600b74(float_TypeInfo,&WStack_110);
						if ((pIVar10 != null) && (lVar9 = func_0x02600b70(pIVar10,(((args.obj).klass)._1).element_class), lVar9 == 0))
						{
							uVar12 = func_0x02600cac();
							FUN_02600b5c(uVar12,0);
						}
						args[5] = pIVar10;
						func_0x026009b8(args.m_Items + 5,pIVar10);
						fStack_224 = (x_00.thumb).curl.y;
						pIVar10 = func_0x02600b74(float_TypeInfo,&fStack_224);
						if ((pIVar10 != null) && (lVar9 = func_0x02600b70(pIVar10,(((args.obj).klass)._1).element_class), lVar9 == 0))
						{
							uVar12 = func_0x02600cac();
							FUN_02600b5c(uVar12,0);
						}
						if (6 < (uint)args.Length) {
							args[6] = pIVar10;
							func_0x026009b8(args.m_Items + 6,pIVar10);
							pSVar11 = System_String.Format(pSVar11,args);
							if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							UnityEngine_Debug.Log(pSVar11);
							return;
						}
						ThrowIndexOutOfRangeException();
					}
					if (x_00 != null) {
						fStack_170 = (x_00.thumb).twist;
						register0x00005008 = *(undefined8 *)&(x_00.thumb).curl.z;
						UStack_180.x = (x_00.thumb).curl.x;
						UStack_180.y = (x_00.thumb).curl.y;
						pSVar8 = *ppSVar1;
						fStack_190 = (x_00.index).twist;
						register0x00005008 = *(undefined8 *)&(x_00.index).curl.z;
						UStack_1a0.x = (x_00.index).curl.x;
						UStack_1a0.y = (x_00.index).curl.y;
						register0x00005008 = *(undefined8 *)&(x_00.indexPulled).curl.z;
						UStack_1c0.x = (x_00.indexPulled).curl.x;
						UStack_1c0.y = (x_00.indexPulled).curl.y;
						fStack_1b0 = (x_00.indexPulled).twist;
						SStack_160.Item3.twist = 0.0;
						SStack_160.Item4.curl.x = 0.0;
						SStack_160.Item3.curl.z = 0.0;
						SStack_160.Item3.spread = 0.0;
						SStack_160.Item4.spread = 0.0;
						SStack_160.Item4.twist = 0.0;
						SStack_160.Item4.curl.y = 0.0;
						SStack_160.Item4.curl.z = 0.0;
						SStack_160.Item2.curl.y = 0.0;
						SStack_160.Item2.curl.z = 0.0;
						SStack_160.Item1.twist = 0.0;
						SStack_160.Item2.curl.x = 0.0;
						SStack_160.Item3.curl.x = 0.0;
						SStack_160.Item3.curl.y = 0.0;
						SStack_160.Item2.spread = 0.0;
						SStack_160.Item2.twist = 0.0;
						SStack_160.Item1.curl.z = 0.0;
						SStack_160.Item1.spread = 0.0;
						SStack_160.Item1.curl.x = 0.0;
						SStack_160.Item1.curl.y = 0.0;
						WStack_110._8_8_ = *(undefined8 *)&(x_00.grip).curl.z;
						WStack_110.curl.x = (x_00.grip).curl.x;
						WStack_110.curl.y = (x_00.grip).curl.y;
						WStack_110.twist = (x_00.grip).twist;
						in_x4 = &WStack_110;
						WStack_f0.curl._0_8_ = UStack_1c0._0_8_;
						WStack_f0._8_8_ = register0x00005008;
						WStack_f0.twist = fStack_1b0;
						WStack_d0.curl._0_8_ = UStack_1a0._0_8_;
						WStack_d0._8_8_ = register0x00005008;
						WStack_d0.twist = fStack_190;
						SStack_b0.Item1.curl._0_8_ = UStack_180._0_8_;
						SStack_b0.Item1._8_8_ = register0x00005008;
						SStack_b0.Item1.twist = fStack_170;
						System_ValueTuple<FingerPose,_FingerPose,_FingerPose,_FingerPose>.ctor(&SStack_160,&SStack_b0.Item1,&WStack_d0,&WStack_f0,in_x4,  Method_System_ValueTuple<FingerPose,_FingerPose,_FingerPose,_FingerPose>__ctor__);
						method_00 = Method_System_Collections_Generic_Dictionary<HandPose,_ValueTuple<FingerPose,_FingerPose,_FingerPose,_FingerPose>>_set_Item__;
						if (pSVar8 != null) {
							func_0x05699ae0(&SStack_b0,&SStack_160,0x50);
							System_Collections_Generic_Dictionary<object,_ValueTuple<FingerPose,_FingerPose,_FingerPose,_FingerPose>>.set_Item(pSVar8,x_00,&SStack_b0,method_00);
							goto LAB_026fe854;
						}
					}
				}
		LAB_026fed14:
				ThrowNullReferenceException();
			}
		}
		this.solveSide = -1;
		return;
	}

	public static FingerPose Natural(FingerPose p, bool thumb)
	{
		bool bVar1;
		float fVar2;
		float fVar3;
		float fVar4;
		float fVar5;
		float fVar6;
		float fVar7;

		fVar2 = (p.curl).x;
		if (thumb) {
			fVar4 = (p.curl).y;
			fVar5 = (p.curl).z;
			bVar1 = fVar2 < -15.0;
			if (70.0 < fVar2) {
				fVar2 = 70.0;
			}
			if (bVar1) {
				fVar2 = -15.0;
			}
			fVar3 = fVar4;
			if (70.0 < fVar4) {
				fVar3 = 70.0;
			}
			if (fVar4 < 0.0) {
				fVar3 = 0.0;
			}
			bVar1 = fVar5 < 0.0;
			if (60.0 < fVar5) {
				fVar5 = 60.0;
			}
			if (bVar1) {
				fVar5 = 0.0;
			}
			fVar4 = p.spread;
			fVar6 = p.twist;
			fVar7 = fVar4;
			if (60.0 < fVar4) {
				fVar7 = 60.0;
			}
			if (fVar4 < -20.0) {
				fVar7 = -20.0;
			}
			fVar4 = fVar6;
			if (30.0 < fVar6) {
				fVar4 = 30.0;
			}
			if (fVar6 < -30.0) {
				fVar4 = -30.0;
			}
		}
		else {
			fVar3 = (p.curl).y;
			fVar4 = (p.curl).z;
			bVar1 = fVar2 < 0.0;
			if (90.0 < fVar2) {
				fVar2 = 90.0;
			}
			if (bVar1) {
				fVar2 = 0.0;
			}
			fVar5 = fVar4;
			if (80.0 < fVar4) {
				fVar5 = 80.0;
			}
			if (fVar3 < 0.0) {
				fVar3 = 0.0;
			}
			fVar7 = p.spread;
			fVar6 = p.twist;
			if (fVar4 < 0.0) {
				fVar5 = 0.0;
			}
			bVar1 = fVar7 < -15.0;
			if (15.0 < fVar7) {
				fVar7 = 15.0;
			}
			fVar4 = fVar6;
			if (15.0 < fVar6) {
				fVar4 = 15.0;
			}
			if (bVar1) {
				fVar7 = -15.0;
			}
			if (fVar6 < -15.0) {
				fVar4 = -15.0;
			}
		}
		(__return_storage_ptr__.curl).x = 0.0;
		(__return_storage_ptr__.curl).y = 0.0;
		*(undefined8 *)&(__return_storage_ptr__.curl).z = 0;
		__return_storage_ptr__.twist = 0.0;
		(__return_storage_ptr__.curl).x = fVar2;
		(__return_storage_ptr__.curl).y = fVar3;
		(__return_storage_ptr__.curl).z = fVar5;
		__return_storage_ptr__.spread = fVar7;
		__return_storage_ptr__.twist = fVar4;
		return;
	}

	private float FingerDistance(Transform[] chain, out Vector3 tipLocal)
	{
		uint uVar1;
		bool bVar2;
		UnityEngine_Transform_array *extraout_x1;
		UnityEngine_Transform_array *extraout_x1_00;
		MethodInfo *method_00;
		UnityEngine_Transform_array *extraout_x1_01;
		UnityEngine_Transform_array *method_01;
		UnityEngine_Transform_array *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *method_02;
		MethodInfo *extraout_x1_05;
		float fVar3;
		ulong uVar4;
		UnityEngine_Vector3_StaticFields *pUVar5;
		long lVar6;
		UnityEngine_Transform_o *pUVar7;
		long lVar8;
		float fVar9;
		float fVar10;
		float fVar11;
		UnityEngine_Vector3_o UVar12;
		UnityEngine_Vector3_o UVar13;

		method_01 = chain;
		if (chain != null) {
			if ((int)chain.Length < 2) {
				fVar3 = 3.4028235e+38;
			}
			else {
				uVar4 = chain.Length & 0xffffffff;
				lVar8 = 5;
				fVar3 = 3.4028235e+38;
				do {
					if (uVar4 <= lVar8 - 4U) {
		LAB_0270051c:
						ThrowIndexOutOfRangeException();
					}
					pUVar7 = chain[lVar8 + -4];
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar2 = UnityEngine_Object.op_Inequality(pUVar7,null);
					method_01 = extraout_x1_00;
					if (bVar2) {
						pUVar7 = UnityEngine_Component.get_transform(this);
						if ((ulong)(uint)chain.Length <= lVar8 - 4U) goto LAB_0270051c;
						if ((chain[lVar8 + -4] == null) || (UVar12 = UnityEngine_Transform.get_position(chain[lVar8 + -4]), pUVar7 == null)) goto LAB_02700520;
						UVar12 = UnityEngine_Transform.InverseTransformPoint(pUVar7,UVar12);
						fVar9 = Wardraft_CargoPlane_TabletDevice.Sdf(this,UVar12,method_00);
						method_01 = extraout_x1_01;
						if (fVar9 <= fVar3) {
							fVar3 = fVar9;
						}
					}
					uVar1 = (uint)chain.Length;
					uVar4 = (ulong)uVar1;
					lVar6 = lVar8 + -3;
					lVar8 = lVar8 + 1;
				} while (lVar6 < (int)uVar1);
			}
			if ((Wardraft_CargoPlane_TabletDevice_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				method_01 = extraout_x1_02;
			}
			UVar12 = Wardraft_CargoPlane_TabletDevice.Tip(chain,method_01);
			if ((uint)ABS(UVar12.x) < 0x7f800001) {
				pUVar7 = UnityEngine_Component.get_transform(this);
				if (pUVar7 == null) goto LAB_02700520;
				UVar13 = UnityEngine_Transform.InverseTransformPoint(pUVar7,UVar12);
				fVar11 = UVar13.z;
				fVar10 = UVar13.y;
				fVar9 = UVar13.x;
				method_02 = extraout_x1_05;
			}
			else {
				method_02 = extraout_x1_03;
				pUVar5 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar9 = (pUVar5.zeroVector).x;
				fVar10 = (pUVar5.zeroVector).y;
				fVar11 = (pUVar5.zeroVector).z;
			}
			tipLocal.x = fVar9;
			tipLocal.y = fVar10;
			tipLocal.z = fVar11;
			if (((uint)ABS(UVar12.x) < 0x7f800001) && (UVar12.y = fVar10, UVar12.x = fVar9, UVar12.z = fVar11, fVar9 = Wardraft_CargoPlane_TabletDevice.Sdf(this,UVar12,method_02), fVar9 <= fVar3)) {
				fVar3 = fVar9;
			}
			return fVar3;
		}
		LAB_02700520:
		ThrowNullReferenceException();
	}

	private FingerPose SolveCurl(FingerCurl f, int which, FingerPose fitted)
	{
		long lVar1;
		bool bVar2;
		UnityEngine_Vector3_o *tipLocal;
		MethodInfo *method_00;
		float fVar3;
		UnityEngine_Transform_array *chain;
		int iVar4;
		float fVar5;
		float fVar6;
		undefined8 uVar7;
		float fVar8;
		float fVar9;
		Wardraft_Interaction_FingerPose_o WStack_150;
		Wardraft_Interaction_FingerPose_o WStack_130;
		Wardraft_Interaction_FingerPose_o WStack_110;
		Wardraft_Interaction_FingerPose_o WStack_f8;
		UnityEngine_Vector3_o UStack_e0;
		UnityEngine_Vector3_o UStack_d0;
		float fStack_c4;
		float fStack_c0;
		UnityEngine_Vector3_o UStack_b0;
		float fStack_a4;
		float fStack_a0;

		tipLocal = (ulong)(uint)which;
		UStack_e0.z = 0.0;
		UStack_e0.x = 0.0;
		UStack_e0.y = 0.0;
		lVar1 = 0x18;
		if (which != 1) {
			lVar1 = 0x20;
		}
		chain = *(UnityEngine_Transform_array **)((long)&f.klass + lVar1);
		if ((chain == null) || ((int)chain.Length < 2)) {
			uVar7 = *(undefined8 *)&(fitted.curl).z;
			fVar5 = (fitted.curl).x;
			fVar3 = (fitted.curl).y;
			__return_storage_ptr__.twist = fitted.twist;
			*(undefined8 *)&(__return_storage_ptr__.curl).z = uVar7;
			(__return_storage_ptr__.curl).x = fVar5;
			(__return_storage_ptr__.curl).y = fVar3;
		}
		else {
			register0x00005048 = *(undefined8 *)&(fitted.curl).z;
			UStack_b0.x = (fitted.curl).x;
			UStack_b0.y = (fitted.curl).y;
			fStack_a0 = fitted.twist;
			fVar3 = 3.4028235e+38;
			fVar5 = (fitted.curl).y / 90.0;
			iVar4 = 0;
			if (fVar5 < 0.0) {
				fVar5 = 0.0;
			}
			do {
				fVar9 = (float)iVar4 / 60.0;
				WStack_f8.curl.x = 0.0;
				WStack_f8.curl.y = 0.0;
				WStack_f8.curl.z = 0.0;
				WStack_f8.spread = 0.0;
				WStack_f8.twist = 0.0;
				Wardraft_Interaction_FingerPose.ctor(&WStack_f8,fVar9 * 80.0,fVar9 * 90.0,fVar9 * 54.0,fitted.spread,fitted.twist);
				if ((Wardraft_CargoPlane_TabletDevice_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				WStack_130.twist = WStack_f8.twist;
				WStack_130.curl.z = WStack_f8.curl.z;
				WStack_130.spread = WStack_f8.spread;
				WStack_130.curl.x = WStack_f8.curl.x;
				WStack_130.curl.y = WStack_f8.curl.y;
				Wardraft_CargoPlane_TabletDevice.Natural(&WStack_110,&WStack_130,false,tipLocal);
				method_00 = 0x0;
				fStack_c0 = WStack_110.twist;
				UStack_d0.z = WStack_110.curl.z;
				fStack_c4 = WStack_110.spread;
				UStack_d0.x = WStack_110.curl.x;
				UStack_d0.y = WStack_110.curl.y;
				WStack_150.curl.z = WStack_110.curl.z;
				WStack_150.spread = WStack_110.spread;
				WStack_150.curl.x = WStack_110.curl.x;
				WStack_150.curl.y = WStack_110.curl.y;
				WStack_150.twist = WStack_110.twist;
				bVar2 = Wardraft_Player_FingerCurl.PoseFingerNow(f,which,&WStack_150);
				if (!bVar2) goto LAB_026fff40;
				tipLocal = &UStack_e0;
				fVar6 = Wardraft_CargoPlane_TabletDevice.FingerDistance(this,chain,tipLocal,method_00);
				fVar8 = fVar6 * -20.0;
				if (0.0 <= fVar6) {
					fVar8 = 0.0;
				}
				fVar9 = ABS(fVar9 - fVar5) * 0.002 + fVar8 + ABS(fVar6 - this.contactGap);
				if (fVar9 < fVar3) {
					UStack_b0.z = UStack_d0.z;
					fStack_a4 = fStack_c4;
					UStack_b0.x = UStack_d0.x;
					UStack_b0.y = UStack_d0.y;
					fStack_a0 = fStack_c0;
					fVar3 = fVar9;
				}
				iVar4 = iVar4 + 1;
			} while (iVar4 != 0x3d);
			if (0.006 <= fVar3) {
		LAB_026fff40:
				fStack_a0 = fitted.twist;
				register0x00005008 = *(undefined8 *)&(fitted.curl).z;
				UStack_b0.x = (fitted.curl).x;
				UStack_b0.y = (fitted.curl).y;
			}
			__return_storage_ptr__.twist = fStack_a0;
			*(undefined8 *)&(__return_storage_ptr__.curl).z = register0x00005008;
			(__return_storage_ptr__.curl).x = UStack_b0.x;
			(__return_storage_ptr__.curl).y = UStack_b0.y;
		}
		return;
	}

	private FingerPose SolveThumb(FingerCurl f, FingerPose fitted)
	{
		UnityEngine_Vector3_o l;
		undefined4 uVar1;
		bool bVar2;
		MethodInfo *method_00;
		Wardraft_Interaction_FingerPose_o *tipLocal;
		MethodInfo *method_01;
		float fVar3;
		UnityEngine_Transform_array *chain;
		float fVar4;
		float fVar5;
		float middle;
		float fVar6;
		float fVar7;
		float knuckle;
		Wardraft_Interaction_FingerPose_o WStack_140;
		Wardraft_Interaction_FingerPose_o WStack_120;
		Wardraft_Interaction_FingerPose_o WStack_100;
		Wardraft_Interaction_FingerPose_o WStack_e8;
		undefined1 auStack_d0 [32];
		float fStack_b0;
		UnityEngine_Vector3_o UStack_a0;
		float fStack_94;
		float fStack_90;

		tipLocal = fitted;
		auStack_d0._8_4_ = 0.0;
		auStack_d0._0_4_ = 0.0;
		auStack_d0._4_4_ = 0.0;
		chain = f.thumb;
		if ((chain != null) && (1 < (int)chain.Length)) {
			fStack_90 = fitted.twist;
			register0x00005008 = *(undefined8 *)&(fitted.curl).z;
			UStack_a0.x = (fitted.curl).x;
			UStack_a0.y = (fitted.curl).y;
			fVar4 = (fitted.curl).x;
			knuckle = fVar4 + -20.0;
			if (knuckle <= fVar4 + 20.0) {
				fVar3 = 3.4028235e+38;
				fVar5 = (fitted.curl).y;
				do {
					middle = fVar5 + -20.0;
					if (middle <= 0.0) {
						middle = 0.0;
					}
					for (; middle <= fVar5 + 20.0; middle = middle + 5.0) {
						WStack_e8.curl.x = 0.0;
						WStack_e8.curl.y = 0.0;
						WStack_e8.curl.z = 0.0;
						WStack_e8.spread = 0.0;
						WStack_e8.twist = 0.0;
						Wardraft_Interaction_FingerPose.ctor(&WStack_e8,knuckle,middle,middle * 0.6,fitted.spread,fitted.twist);
						if ((Wardraft_CargoPlane_TabletDevice_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						WStack_120.twist = WStack_e8.twist;
						WStack_120.curl.z = WStack_e8.curl.z;
						WStack_120.spread = WStack_e8.spread;
						WStack_120.curl.x = WStack_e8.curl.x;
						WStack_120.curl.y = WStack_e8.curl.y;
						Wardraft_CargoPlane_TabletDevice.Natural(&WStack_100,&WStack_120,true,tipLocal);
						method_01 = 0x0;
						fStack_b0 = WStack_100.twist;
						auStack_d0._24_4_ = WStack_100.curl.z;
						auStack_d0._28_4_ = WStack_100.spread;
						auStack_d0._16_4_ = WStack_100.curl.x;
						auStack_d0._20_4_ = WStack_100.curl.y;
						WStack_140.curl.z = WStack_100.curl.z;
						WStack_140.spread = WStack_100.spread;
						WStack_140.curl.x = WStack_100.curl.x;
						WStack_140.curl.y = WStack_100.curl.y;
						WStack_140.twist = WStack_100.twist;
						bVar2 = Wardraft_Player_FingerCurl.PoseFingerNow(f,0,&WStack_140);
						if (!bVar2) goto LAB_02700024;
						tipLocal = auStack_d0;
						fVar4 = Wardraft_CargoPlane_TabletDevice.FingerDistance(this,chain,tipLocal,method_01);
						uVar1 = auStack_d0._8_4_;
						fVar5 = fVar4 * -20.0;
						l.z = (float)auStack_d0._8_4_;
						l.x = (float)auStack_d0._0_4_;
						l.y = (float)auStack_d0._4_4_;
						if (0.0 <= fVar4) {
							fVar5 = 0.0;
						}
						fVar5 = fVar5 + ABS(fVar4 - this.contactGap);
						bVar2 = Wardraft_CargoPlane_TabletDevice.OnScreenFace(this,l,0.004,method_00);
						fVar7 = fVar5 + 1.0;
						if (!bVar2) {
							fVar7 = fVar5;
						}
						fVar4 = (fitted.curl).x;
						fVar5 = (fitted.curl).y;
						fVar6 = fVar7 + 0.02;
						if ((float)uVar1 <= this.solidFront + 0.006) {
							fVar6 = fVar7;
						}
						fVar6 = fVar6 + (ABS(knuckle - fVar4) + ABS(middle - fVar5)) * 2e-05;
						if (fVar6 < fVar3) {
							UStack_a0.z = (float)auStack_d0._24_4_;
							fStack_94 = (float)auStack_d0._28_4_;
							UStack_a0.x = (float)auStack_d0._16_4_;
							UStack_a0.y = (float)auStack_d0._20_4_;
							fStack_90 = fStack_b0;
							fVar3 = fVar6;
						}
					}
					knuckle = knuckle + 4.0;
				} while (knuckle <= fVar4 + 20.0);
				if (fVar3 < 0.03) goto LAB_0270002c;
			}
		}
		LAB_02700024:
		fStack_90 = fitted.twist;
		register0x00005008 = *(undefined8 *)&(fitted.curl).z;
		UStack_a0.x = (fitted.curl).x;
		UStack_a0.y = (fitted.curl).y;
		LAB_0270002c:
		__return_storage_ptr__.twist = fStack_90;
		*(undefined8 *)&(__return_storage_ptr__.curl).z = register0x00005008;
		(__return_storage_ptr__.curl).x = UStack_a0.x;
		(__return_storage_ptr__.curl).y = UStack_a0.y;
		return;
	}

	private void RestorePoses()
	{
		Il2CppObject *x;
		bool bVar1;
		undefined1 auStack_250 [60];
		longlong lStack_214;
		UnityEngine_Object_c *pUStack_20c;
		undefined4 uStack_204;
		undefined1 auStack_200 [40];
		undefined8 uStack_1d8;
		undefined8 uStack_1d0;
		undefined4 uStack_1c8;
		UnityEngine_Object_c *pUStack_1b0;
		void *pvStack_1a8;
		undefined4 uStack_1a0;
		System_Collections_Generic_Dictionary_Enumerator_TKey__TValue__o aSStack_190 [2];
		UnityEngine_Object_c *pUStack_120;
		void *pvStack_118;
		undefined4 uStack_110;
		System_Collections_Generic_Dictionary_Enumerator_TKey__TValue__o SStack_d0;
		undefined8 uStack_a8;
		undefined8 uStack_a0;
		undefined8 uStack_98;
		undefined8 uStack_90;
		undefined8 uStack_88;
		undefined8 uStack_80;
		undefined8 uStack_78;
		undefined8 uStack_70;
		undefined8 uStack_68;

		uStack_78 = 0;
		uStack_80 = 0;
		uStack_68 = 0;
		uStack_70 = 0;
		uStack_98 = 0;
		uStack_a0 = 0;
		uStack_88 = 0;
		uStack_90 = 0;
		SStack_d0._current.value = 0x0;
		SStack_d0._current.key = 0x0;
		uStack_a8 = 0;
		SStack_d0._getEnumeratorRetType = 0;
		SStack_d0._36_4_ = 0;
		SStack_d0._version = 0;
		SStack_d0._index = 0;
		SStack_d0._dictionary = 0x0;
		if (this.original != null) {
			System_Collections_Generic_Dictionary<object,_ValueTuple<FingerPose,_FingerPose,_FingerPose,_FingerPose>>.GetEnumerator(aSStack_190,this.original, Method_System_Collections_Generic_Dictionary<HandPose,_ValueTuple<FingerPose,_FingerPose,_FingerPose,_FingerPose>>_GetEnumerator__);
			func_0x05699ae0(&SStack_d0,aSStack_190,0x70);
			while (bVar1 = System_Collections_Generic_Dictionary_Enumerator<object,_ValueTuple<FingerPose,_FingerPose,_FingerPose,_FingerPose>>.MoveNext(&SStack_d0,  Method_System_Collections_Generic_Dictionary_Enumerator<HandPose,_ValueTuple<FingerPose,_FingerPose,_FingerPose,_FingerPose>>_MoveNext__), x = SStack_d0._current.key, bVar1) {
				func_0x05699ae0(&pUStack_120,&SStack_d0._current.value,0x50);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Equality(x,null);
				if (!bVar1) {
					pvStack_1a8 = pvStack_118;
					pUStack_1b0 = pUStack_120;
					uStack_1a0 = uStack_110;
					*(undefined4 *)&(((long)x + 0x18)).m_CachedPtr = uStack_110;
					(((long)x + 0x18)).monitor = pvStack_118;
					(((long)x + 0x18)).klass = pUStack_120;
					func_0x05699ae0(aSStack_190,&pUStack_120,0x50);
					*(undefined8 *)((long)&(((long)x + 0x30)).klass + 4) = aSStack_190[0]._28_8_;
					*(undefined8 *)((long)&(((long)x + 0x18)).m_CachedPtr + 4) = aSStack_190[0]._current._4_8_;
					*(undefined4 *)((long)&(((long)x + 0x30)).monitor + 4) = aSStack_190[0]._36_4_;
					func_0x05699ae0(auStack_200,&pUStack_120,0x50);
					*(undefined8 *)((long)&(((long)x + 0x48)).klass + 4) = uStack_1d0;
					*(undefined8 *)((long)&(((long)x + 0x30)).m_CachedPtr + 4) = uStack_1d8;
					*(undefined4 *)((long)&(((long)x + 0x48)).monitor + 4) = uStack_1c8;
					func_0x05699ae0(auStack_250,&pUStack_120,0x50);
					(((long)x + 0x60)).klass = pUStack_20c;
					(((long)x + 0x48)).m_CachedPtr = lStack_214;
					*(undefined4 *)&(((long)x + 0x60)).monitor = uStack_204;
				}
			}
			System_Collections_Generic_Dictionary_Enumerator<object,_ValueTuple<FingerPose,_FingerPose,_FingerPose,_FingerPose>>.Dispose(&SStack_d0,  Method_System_Collections_Generic_Dictionary_Enumerator<HandPose,_ValueTuple<FingerPose,_FingerPose,_FingerPose,_FingerPose>>_Dispose__);
			System_Collections_Generic_Dictionary<object,_ValueTuple<FingerPose,_FingerPose,_FingerPose,_FingerPose>>.Clear(this.original,  Method_System_Collections_Generic_Dictionary<HandPose,_ValueTuple<FingerPose,_FingerPose,_FingerPose,_FingerPose>>_Clear__);
		}
		return;
	}

	private void OnReleased(HandGrabber hand)
	{
		bool bVar1;
		UnityEngine_Transform_o *pUVar2;
		UnityEngine_Transform_o *pUVar3;
		Wardraft_Audio_SoundSet_o *pWVar4;
		UnityEngine_AudioClip_array *pUVar5;
		MethodInfo *method_00;
		System_Action_AudioSource__SoundSet__o *pSVar6;
		UnityEngine_AudioClip_o *x;
		Wardraft_Audio_SoundSet_o **ppWVar7;
		UnityEngine_Object_o *pUVar8;
		Wardraft_CargoPlane_TabletDock_o *pWVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		UnityEngine_Vector3_o UVar13;
		UnityEngine_Vector3_o UVar14;
		UnityEngine_Quaternion_o UVar15;

		if (this.recallPhase != 0) {
			return;
		}
		pWVar9 = this.dock;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar9,null);
		if (!bVar1) {
			return;
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(hand,null);
		if (!bVar1) {
			return;
		}
		pUVar3 = UnityEngine_Component.get_transform(this);
		if (pUVar3 == null) {
		LAB_02700660:
			ThrowNullReferenceException();
		}
		UVar13 = UnityEngine_Transform.get_position(pUVar3);
		if ((this.dock == null) || (pUVar3 = this.dock.slot, pUVar3 == null)) goto LAB_02700660;
		UVar14 = UnityEngine_Transform.get_position(pUVar3);
		fVar10 = UVar13.x - UVar14.x;
		fVar11 = UVar13.y - UVar14.y;
		fVar12 = UVar13.z - UVar14.z;
		if (this.dockSnapDistance * this.dockSnapDistance <= fVar12 * fVar12 + fVar10 * fVar10 + fVar11 * fVar11) {
			return;
		}
		pWVar9 = this.dock;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(pWVar9,null);
		if (bVar1) {
			return;
		}
		if (this.dock == null) {
		LAB_026fd1cc:
			ThrowNullReferenceException();
		}
		pUVar3 = this.dock.slot;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(pUVar3,null);
		if (bVar1) {
			return;
		}
		if (this.grab == null) goto LAB_026fd1cc;
		bVar1 = Wardraft_Interaction_Grabbable.get_IsHeld(this.grab);
		if (bVar1) {
			if (this.grab == null) goto LAB_026fd1cc;
			Wardraft_Interaction_Grabbable.ForceRelease(this.grab);
		}
		if (this.grab == null) goto LAB_026fd1cc;
		Wardraft_Interaction_Grabbable.set_HoldStill(this.grab,false);
		if (this.grab == null) goto LAB_026fd1cc;
		Wardraft_Interaction_Grabbable.set_HoldStill(this.grab,true);
		if (this.grab == null) goto LAB_026fd1cc;
		pUVar8 = this.grab.body;
		pUVar3 = UnityEngine_Component.get_transform(this);
		if ((this.dock == null) || (pUVar2 = this.dock.slot, pUVar2 == null)) goto LAB_026fd1cc;
		UVar13 = UnityEngine_Transform.get_position(pUVar2);
		if ((this.dock == null) || ((pUVar2 = this.dock.slot, pUVar2 == 0x0 || (UVar15 = UnityEngine_Transform.get_rotation(pUVar2), pUVar3 == null)))) goto LAB_026fd1cc;
		UnityEngine_Transform.SetPositionAndRotation(pUVar3,UVar13,UVar15);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pUVar8,null);
		if (bVar1) {
			if (((this.dock == null) || (pUVar3 = this.dock.slot, pUVar3 == null)) || (UVar13 = UnityEngine_Transform.get_position(pUVar3), pUVar8 == null)) goto LAB_026fd1cc;
			UnityEngine_Rigidbody.set_position(pUVar8,UVar13);
			if ((this.dock == null) || (pUVar3 = this.dock.slot, pUVar3 == null)) goto LAB_026fd1cc;
			UVar15 = UnityEngine_Transform.get_rotation(pUVar3);
			UnityEngine_Rigidbody.set_rotation(pUVar8,UVar15);
		}
		this._Docked_k__BackingField = true;
		if (this.dock == null) goto LAB_026fd1cc;
		Wardraft_CargoPlane_TabletDock.SetDocked(this.dock,true);
		pWVar9 = this.dock;
		if (pWVar9 == null) goto LAB_026fd1cc;
		x = pWVar9.dockClip;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(x,null);
		if (bVar1) {
			return;
		}
		pUVar3 = pWVar9.slot;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(pUVar3,null);
		if (bVar1) {
			return;
		}
		ppWVar7 = &pWVar9.dockSet;
		if (*ppWVar7 == null) {
			pWVar4 = func_0x02600c80(Wardraft_Audio_SoundSet_TypeInfo);
			Wardraft_Audio_SoundSet.ctor(pWVar4);
			pUVar5 = func_0x02600adc(UnityEngine_AudioClip___TypeInfo,1);
			if (pUVar5 == null) goto LAB_02701184;
			pUVar5[0] = pWVar9.dockClip;
			func_0x026009b8();
			if (pWVar4 == null) goto LAB_02701184;
			pWVar4.clips = pUVar5;
			func_0x026009b8(&pWVar4.clips,pUVar5);
			pWVar4.volume = 0.8;
			pWVar4.minDistance = 0.6;
			pWVar4.maxDistance = 12.0;
			pWVar4.pitch = 1.0;
			pWVar4.pitchRandom = 0.05;
			*ppWVar7 = pWVar4;
			func_0x026009b8(ppWVar7,pWVar4);
		}
		if (pWVar9.slot != null) {
			pWVar4 = *ppWVar7;
			UVar13 = UnityEngine_Transform.get_position(pWVar9.slot);
			method_00 = 0x0;
			pUVar8 = Wardraft_Audio_SfxPool.Prepare(pWVar4,UVar13,1.0,5,method_00);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar1 = UnityEngine_Object.op_Equality(pUVar8,null);
			if (bVar1) {
				return;
			}
			if (pUVar8 != null) {
				fVar10 = UnityEngine_AudioSource.get_pitch(pUVar8);
				UnityEngine_AudioSource.set_pitch(pUVar8,fVar10 * 1.0);
				UnityEngine_AudioSource.set_rolloffMode(pUVar8,0);
				if (pWVar4 != null) {
					UnityEngine_AudioSource.set_minDistance(pUVar8,pWVar4.minDistance);
					UnityEngine_AudioSource.set_maxDistance(pUVar8,pWVar4.maxDistance);
					UnityEngine_AudioSource.Play(pUVar8);
					pSVar6 = Wardraft_Audio_SfxPool.Played;
					if (pSVar6 == null) {
						return;
					}
					(*(code *)pSVar6.invoke_impl)(pSVar6.method_code,pUVar8,pWVar4,pSVar6.method);
					return;
				}
			}
			ThrowNullReferenceException();
		}
		LAB_02701184:
		ThrowNullReferenceException();
	}

	public void Recall()
	{
		bool bVar1;
		UnityEngine_MeshRenderer_o *pUVar2;
		Wardraft_Audio_SoundSet_o *pWVar3;
		UnityEngine_AudioClip_array *pUVar4;
		UnityEngine_Object_o *pUVar5;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		MethodInfo *method_01;
		System_Action_AudioSource__SoundSet__o *pSVar6;
		Wardraft_CargoPlane_TabletDock_o *pWVar7;
		UnityEngine_Object_o *pUVar8;
		UnityEngine_MaterialPropertyBlock_o *pUVar9;
		UnityEngine_AudioClip_o *x;
		UnityEngine_Transform_o *pUVar10;
		Wardraft_Audio_SoundSet_o **ppWVar11;
		float fVar12;
		UnityEngine_Vector3_o UVar13;

		if (this.recallPhase != 0) {
			return;
		}
		if (this._Docked_k__BackingField == false) {
			if (this.grab == null) {
		LAB_027007cc:
				ThrowNullReferenceException();
			}
			bVar1 = Wardraft_Interaction_Grabbable.get_IsHeld(this.grab);
			if (bVar1) {
				if (this.grab == null) goto LAB_027007cc;
				Wardraft_Interaction_Grabbable.ForceRelease(this.grab);
			}
			if (this.grab == null) goto LAB_027007cc;
			Wardraft_Interaction_Grabbable.set_HoldStill(this.grab,false);
			if (this.grab == null) goto LAB_027007cc;
			Wardraft_Interaction_Grabbable.set_HoldStill(this.grab,true);
			if (this.grab == null) goto LAB_027007cc;
			this.grab._CanBeGrabbed_k__BackingField = false;
			this.recallPhase = 1;
			fVar12 = UnityEngine_Time.get_time();
			this.recallStart = fVar12;
			if ((Wardraft_CargoPlane_TabletSync_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_CargoPlane_TabletSync.LocalFx = Wardraft_CargoPlane_TabletSync.LocalFx + 1;
			pUVar10 = UnityEngine_Component.get_transform(this);
			if (pUVar10 == null) goto LAB_027007cc;
			UVar13 = UnityEngine_Transform.get_position(pUVar10);
			Wardraft_CargoPlane_TabletDevice.PlayRecall(this,UVar13,method_00);
			pUVar5 = this.dissolveMaterial;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Equality(pUVar5,null);
			if (!bVar1) {
				pUVar5 = this.body;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Inequality(pUVar5,null);
				if (bVar1) {
					if (this.body == null) goto LAB_02700b80;
					pUVar5 =  UnityEngine_Renderer.get_sharedMaterial(this.body);
					pUVar8 = this.dissolveMaterial;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					bVar1 = UnityEngine_Object.op_Inequality(pUVar5,pUVar8);
					if (bVar1) {
						if (this.body == null) goto LAB_02700b80;
						UnityEngine_Renderer.set_sharedMaterial(this.body,this.dissolveMaterial);
					}
					pUVar9 = this.bodyMpb;
					if ((Wardraft_CargoPlane_TabletDevice_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if (pUVar9 == null) goto LAB_02700b80;
					UnityEngine_MaterialPropertyBlock.SetFloat(pUVar9,Wardraft_CargoPlane_TabletDevice.ProgressId,0.0);
					if (this.body == null) goto LAB_02700b80;
					UnityEngine_Renderer.SetPropertyBlock(this.body,this.bodyMpb);
				}
				pUVar5 = this.screen;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Inequality(pUVar5,null);
				if (bVar1) {
					if (this.screen != null) {
						pUVar5 =  UnityEngine_Renderer.get_sharedMaterial(this.screen);
						pUVar8 = this.dissolveMaterial;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Object_TypeInfo);
						}
						bVar1 = UnityEngine_Object.op_Inequality(pUVar5,pUVar8);
						if (bVar1) {
							if (this.screen == null) goto LAB_02700b80;
							UnityEngine_Renderer.set_sharedMaterial(this.screen,this.dissolveMaterial);
						}
						if (this.screen != null) {
							UnityEngine_Renderer.GetPropertyBlock(this.screen,this.mpb);
							pUVar9 = this.mpb;
							if ((Wardraft_CargoPlane_TabletDevice_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							if (pUVar9 != null) {
								UnityEngine_MaterialPropertyBlock.SetFloat(pUVar9,Wardraft_CargoPlane_TabletDevice.ProgressId,0.0);
								pUVar2 = this.screen;
								if (pUVar2 != null) {
									pUVar9 = this.mpb;
									if (pcRam0000000005e1a1c0 == (code *)0x0) {
										pcRam0000000005e1a1c0 = (code *)func_0x026009d0(&UNK_01165df3 /* constant table: int[] {1953066581, 1735279993, 778399337, 1684956498} */);
									}
									(*pcRam0000000005e1a1c0)(pUVar2,pUVar9);
									return;
								}
							}
						}
					}
		LAB_02700b80:
					ThrowNullReferenceException();
				}
			}
			return;
		}
		pWVar7 = this.dock;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar7,null);
		if (!bVar1) {
			return;
		}
		pWVar7 = this.dock;
		if (pWVar7 == null) goto LAB_027007cc;
		x = pWVar7.dockClip;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(x,null);
		if (bVar1) {
			return;
		}
		pUVar10 = pWVar7.slot;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(pUVar10,null);
		if (bVar1) {
			return;
		}
		ppWVar11 = &pWVar7.dockSet;
		if (*ppWVar11 == null) {
			pWVar3 = func_0x02600c80(Wardraft_Audio_SoundSet_TypeInfo);
			Wardraft_Audio_SoundSet.ctor(pWVar3);
			pUVar4 = func_0x02600adc(UnityEngine_AudioClip___TypeInfo,1);
			if (pUVar4 == null) goto LAB_02701184;
			pUVar4[0] = pWVar7.dockClip;
			func_0x026009b8();
			if (pWVar3 == null) goto LAB_02701184;
			pWVar3.clips = pUVar4;
			func_0x026009b8(&pWVar3.clips,pUVar4);
			pWVar3.volume = 0.8;
			pWVar3.minDistance = 0.6;
			pWVar3.maxDistance = 12.0;
			pWVar3.pitch = 1.0;
			pWVar3.pitchRandom = 0.05;
			*ppWVar11 = pWVar3;
			func_0x026009b8(ppWVar11,pWVar3);
		}
		if (pWVar7.slot != null) {
			pWVar3 = *ppWVar11;
			UVar13 = UnityEngine_Transform.get_position(pWVar7.slot);
			method_01 = 0x0;
			pUVar5 = Wardraft_Audio_SfxPool.Prepare(pWVar3,UVar13,1.0,5,method_01);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar1 = UnityEngine_Object.op_Equality(pUVar5,null);
			if (bVar1) {
				return;
			}
			if (pUVar5 != null) {
				fVar12 = UnityEngine_AudioSource.get_pitch(pUVar5);
				UnityEngine_AudioSource.set_pitch(pUVar5,fVar12 * 1.0);
				UnityEngine_AudioSource.set_rolloffMode(pUVar5,0);
				if (pWVar3 != null) {
					UnityEngine_AudioSource.set_minDistance(pUVar5,pWVar3.minDistance);
					UnityEngine_AudioSource.set_maxDistance(pUVar5,pWVar3.maxDistance);
					UnityEngine_AudioSource.Play(pUVar5);
					pSVar6 = Wardraft_Audio_SfxPool.Played;
					if (pSVar6 == null) {
						return;
					}
					(*(code *)pSVar6.invoke_impl)(pSVar6.method_code,pUVar5,pWVar3,pSVar6.method);
					return;
				}
			}
			ThrowNullReferenceException();
		}
		LAB_02701184:
		ThrowNullReferenceException();
	}

	private void StepRecall()
	{
		bool bVar1;
		UnityEngine_Transform_o *__this_00;
		UnityEngine_MeshRenderer_o *pUVar2;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *in_x2;
		Wardraft_CargoPlane_TabletDock_o *x;
		UnityEngine_Object_o *pUVar3;
		UnityEngine_Object_o *pUVar4;
		UnityEngine_MaterialPropertyBlock_o *pUVar5;
		float fVar6;
		float fVar7;
		UnityEngine_Vector3_o at;

		fVar6 = UnityEngine_Time.get_time();
		fVar7 = this.dissolveSeconds;
		if (this.dissolveSeconds <= 0.05) {
			fVar7 = 0.05;
		}
		fVar7 = (fVar6 - this.recallStart) / fVar7;
		fVar6 = fVar7;
		if (1.0 < fVar7) {
			fVar6 = 1.0;
		}
		if (fVar7 < 0.0) {
			fVar6 = 0.0;
		}
		if (this.recallPhase != 1) {
			Wardraft_CargoPlane_TabletDevice.SetDissolve(this,1.0 - fVar6,method_00);
			if (fVar6 < 1.0) {
				return;
			}
			this.recallPhase = 0;
			if (this.grab == null) goto LAB_026fd840;
			this.grab._CanBeGrabbed_k__BackingField = true;
			pUVar3 = this.body;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(pUVar3,null);
			if (bVar1) {
				if (this.body == null) goto LAB_026fd840;
				UnityEngine_Renderer.set_sharedMaterial(this.body,this.bodyMat);
				if (this.body == null) goto LAB_026fd840;
				UnityEngine_Renderer.SetPropertyBlock(this.body,null);
			}
			pUVar3 = this.screen;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(pUVar3,null);
			if (!bVar1) {
		LAB_026fd828:
				this.shownTransition = -99.0;
				return;
			}
			if (this.screen != null) {
				UnityEngine_Renderer.set_sharedMaterial(this.screen,this.screenMat);
				if (this.screen != null) {
					UnityEngine_Renderer.GetPropertyBlock(this.screen,this.mpb);
					pUVar5 = this.mpb;
					if ((Wardraft_CargoPlane_TabletDevice_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if (pUVar5 != null) {
						UnityEngine_MaterialPropertyBlock.SetFloat(pUVar5,Wardraft_CargoPlane_TabletDevice.ProgressId,0.0);
						if (this.screen != null) {
							UnityEngine_Renderer.SetPropertyBlock(this.screen,this.mpb);
							goto LAB_026fd828;
						}
					}
				}
			}
		LAB_026fd840:
			ThrowNullReferenceException();
		}
		Wardraft_CargoPlane_TabletDevice.SetDissolve(this,fVar6,method_00);
		if (fVar6 < 1.0) {
			return;
		}
		Wardraft_CargoPlane_TabletDevice.ReturnToDock(this,false,in_x2);
		this.recallPhase = 2;
		fVar7 = UnityEngine_Time.get_time();
		this.recallStart = fVar7;
		x = this.dock;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar1) {
			if ((this.dock == null) || (__this_00 = this.dock.slot, __this_00 == null)) goto LAB_026fd840;
			at = UnityEngine_Transform.get_position(__this_00);
			Wardraft_CargoPlane_TabletDevice.PlayRecall(this,at,method_01);
		}
		pUVar3 = this.dissolveMaterial;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(pUVar3,null);
		if (!bVar1) {
			pUVar3 = this.body;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(pUVar3,null);
			if (bVar1) {
				if (this.body == null) goto LAB_02700b80;
				pUVar3 =  UnityEngine_Renderer.get_sharedMaterial(this.body);
				pUVar4 = this.dissolveMaterial;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar1 = UnityEngine_Object.op_Inequality(pUVar3,pUVar4);
				if (bVar1) {
					if (this.body == null) goto LAB_02700b80;
					UnityEngine_Renderer.set_sharedMaterial(this.body,this.dissolveMaterial);
				}
				pUVar5 = this.bodyMpb;
				if ((Wardraft_CargoPlane_TabletDevice_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if (pUVar5 == null) goto LAB_02700b80;
				UnityEngine_MaterialPropertyBlock.SetFloat(pUVar5,Wardraft_CargoPlane_TabletDevice.ProgressId,1.0);
				if (this.body == null) goto LAB_02700b80;
				UnityEngine_Renderer.SetPropertyBlock(this.body,this.bodyMpb);
			}
			pUVar3 = this.screen;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(pUVar3,null);
			if (bVar1) {
				if (this.screen != null) {
					pUVar3 =  UnityEngine_Renderer.get_sharedMaterial(this.screen);
					pUVar4 = this.dissolveMaterial;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					bVar1 = UnityEngine_Object.op_Inequality(pUVar3,pUVar4);
					if (bVar1) {
						if (this.screen == null) goto LAB_02700b80;
						UnityEngine_Renderer.set_sharedMaterial(this.screen,this.dissolveMaterial);
					}
					if (this.screen != null) {
						UnityEngine_Renderer.GetPropertyBlock(this.screen,this.mpb);
						pUVar5 = this.mpb;
						if ((Wardraft_CargoPlane_TabletDevice_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						if (pUVar5 != null) {
							UnityEngine_MaterialPropertyBlock.SetFloat(pUVar5,Wardraft_CargoPlane_TabletDevice.ProgressId, 1.0);
							pUVar2 = this.screen;
							if (pUVar2 != null) {
								pUVar5 = this.mpb;
								if (pcRam0000000005e1a1c0 == (code *)0x0) {
									pcRam0000000005e1a1c0 = (code *)func_0x026009d0(&UNK_01165df3 /* constant table: int[] {1953066581, 1735279993, 778399337, 1684956498} */);
								}
								(*pcRam0000000005e1a1c0)(pUVar2,pUVar5);
								return;
							}
						}
					}
				}
		LAB_02700b80:
				ThrowNullReferenceException();
			}
		}
		return;
	}

	private void SetDissolve(float p)
	{
		bool bVar1;
		UnityEngine_MeshRenderer_o *pUVar2;
		MethodInfo *extraout_x1;
		UnityEngine_Object_o *pUVar3;
		UnityEngine_Object_o *pUVar4;
		UnityEngine_MaterialPropertyBlock_o *pUVar5;

		pUVar3 = this.dissolveMaterial;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Equality(pUVar3,null);
		if (!bVar1) {
			pUVar3 = this.body;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(pUVar3,null);
			if (bVar1) {
				if (this.body == null) goto LAB_02700b80;
				pUVar3 =  UnityEngine_Renderer.get_sharedMaterial(this.body);
				pUVar4 = this.dissolveMaterial;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar1 = UnityEngine_Object.op_Inequality(pUVar3,pUVar4);
				if (bVar1) {
					if (this.body == null) goto LAB_02700b80;
					UnityEngine_Renderer.set_sharedMaterial(this.body,this.dissolveMaterial);
				}
				pUVar5 = this.bodyMpb;
				if ((Wardraft_CargoPlane_TabletDevice_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if (pUVar5 == null) goto LAB_02700b80;
				UnityEngine_MaterialPropertyBlock.SetFloat(pUVar5,Wardraft_CargoPlane_TabletDevice.ProgressId,p);
				if (this.body == null) goto LAB_02700b80;
				UnityEngine_Renderer.SetPropertyBlock(this.body,this.bodyMpb);
			}
			pUVar3 = this.screen;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(pUVar3,null);
			if (bVar1) {
				if (this.screen != null) {
					pUVar3 =  UnityEngine_Renderer.get_sharedMaterial(this.screen);
					pUVar4 = this.dissolveMaterial;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					bVar1 = UnityEngine_Object.op_Inequality(pUVar3,pUVar4);
					if (bVar1) {
						if (this.screen == null) goto LAB_02700b80;
						UnityEngine_Renderer.set_sharedMaterial(this.screen,this.dissolveMaterial);
					}
					if (this.screen != null) {
						UnityEngine_Renderer.GetPropertyBlock(this.screen,this.mpb);
						pUVar5 = this.mpb;
						if ((Wardraft_CargoPlane_TabletDevice_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						if (pUVar5 != null) {
							UnityEngine_MaterialPropertyBlock.SetFloat(pUVar5,Wardraft_CargoPlane_TabletDevice.ProgressId,p);
							pUVar2 = this.screen;
							if (pUVar2 != null) {
								pUVar5 = this.mpb;
								if (pcRam0000000005e1a1c0 == (code *)0x0) {
									pcRam0000000005e1a1c0 = (code *)func_0x026009d0(&UNK_01165df3 /* constant table: int[] {1953066581, 1735279993, 778399337, 1684956498} */);
								}
								(*pcRam0000000005e1a1c0)(pUVar2,pUVar5);
								return;
							}
						}
					}
				}
		LAB_02700b80:
				ThrowNullReferenceException();
			}
		}
		return;
	}

	private void PlayRecall(Vector3 at)
	{
		Wardraft_Audio_SoundSet_o **ppWVar1;
		bool bVar2;
		Wardraft_Audio_SoundSet_o *pWVar3;
		UnityEngine_AudioClip_array *pUVar4;
		UnityEngine_Object_o *x;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		System_Action_AudioSource__SoundSet__o *pSVar5;
		UnityEngine_AudioClip_o *x_00;
		float fVar6;

		x_00 = this.recallClip;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar2 = UnityEngine_Object.op_Equality(x_00,null);
		if (bVar2) {
			return;
		}
		pWVar3 = this.recallSet;
		if (pWVar3 != null) {
		LAB_02700908:
			method_00 = 0x0;
			x = Wardraft_Audio_SfxPool.Prepare(pWVar3,at,1.0,2,method_00);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar2 = UnityEngine_Object.op_Equality(x,null);
			if (bVar2) {
				return;
			}
			if (x != null) {
				fVar6 = UnityEngine_AudioSource.get_pitch(x);
				UnityEngine_AudioSource.set_pitch(x,fVar6 * 1.0);
				UnityEngine_AudioSource.set_rolloffMode(x,0);
				if (pWVar3 != null) {
					UnityEngine_AudioSource.set_minDistance(x,pWVar3.minDistance);
					UnityEngine_AudioSource.set_maxDistance(x,pWVar3.maxDistance);
					UnityEngine_AudioSource.Play(x);
					pSVar5 = Wardraft_Audio_SfxPool.Played;
					if (pSVar5 == null) {
						return;
					}
					(*(code *)pSVar5.invoke_impl)(pSVar5.method_code,x,pWVar3,pSVar5.method);
					return;
				}
			}
			ThrowNullReferenceException();
		}
		pWVar3 = func_0x02600c80(Wardraft_Audio_SoundSet_TypeInfo);
		Wardraft_Audio_SoundSet.ctor(pWVar3);
		pUVar4 = func_0x02600adc(UnityEngine_AudioClip___TypeInfo,1);
		if (pUVar4 != null) {
			pUVar4[0] = this.recallClip;
			func_0x026009b8();
			if (pWVar3 != null) {
				pWVar3.clips = pUVar4;
				ppWVar1 = &this.recallSet;
				func_0x026009b8(&pWVar3.clips,pUVar4);
				pWVar3.volume = 0.55;
				pWVar3.minDistance = 0.8;
				pWVar3.maxDistance = 10.0;
				pWVar3.pitch = 1.0;
				pWVar3.pitchRandom = 0.03;
				*ppWVar1 = pWVar3;
				func_0x026009b8(ppWVar1,pWVar3);
				pWVar3 = *ppWVar1;
				goto LAB_02700908;
			}
		}
		ThrowNullReferenceException();
	}

	public void ReturnToDock(bool sound)
	{
		bool bVar1;
		UnityEngine_Transform_o *pUVar2;
		Wardraft_Audio_SoundSet_o *pWVar3;
		UnityEngine_AudioClip_array *pUVar4;
		MethodInfo *method_00;
		System_Action_AudioSource__SoundSet__o *pSVar5;
		UnityEngine_AudioClip_o *x;
		Wardraft_Audio_SoundSet_o **ppWVar6;
		Wardraft_CargoPlane_TabletDock_o *pWVar7;
		UnityEngine_Transform_o *pUVar8;
		UnityEngine_Object_o *pUVar9;
		float fVar10;
		UnityEngine_Vector3_o UVar11;
		UnityEngine_Quaternion_o UVar12;

		pWVar7 = this.dock;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(pWVar7,null);
		if (bVar1) {
			return;
		}
		if (this.dock == null) {
		LAB_026fd1cc:
			ThrowNullReferenceException();
		}
		pUVar8 = this.dock.slot;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(pUVar8,null);
		if (bVar1) {
			return;
		}
		if (this.grab == null) goto LAB_026fd1cc;
		bVar1 = Wardraft_Interaction_Grabbable.get_IsHeld(this.grab);
		if (bVar1) {
			if (this.grab == null) goto LAB_026fd1cc;
			Wardraft_Interaction_Grabbable.ForceRelease(this.grab);
		}
		if (this.grab == null) goto LAB_026fd1cc;
		Wardraft_Interaction_Grabbable.set_HoldStill(this.grab,false);
		if (this.grab == null) goto LAB_026fd1cc;
		Wardraft_Interaction_Grabbable.set_HoldStill(this.grab,true);
		if (this.grab == null) goto LAB_026fd1cc;
		pUVar9 = this.grab.body;
		pUVar8 = UnityEngine_Component.get_transform(this);
		if ((this.dock == null) || (pUVar2 = this.dock.slot, pUVar2 == null)) goto LAB_026fd1cc;
		UVar11 = UnityEngine_Transform.get_position(pUVar2);
		if ((this.dock == null) || ((pUVar2 = this.dock.slot, pUVar2 == 0x0 || (UVar12 = UnityEngine_Transform.get_rotation(pUVar2), pUVar8 == null)))) goto LAB_026fd1cc;
		UnityEngine_Transform.SetPositionAndRotation(pUVar8,UVar11,UVar12);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pUVar9,null);
		if (bVar1) {
			if (((this.dock == null) || (pUVar8 = this.dock.slot, pUVar8 == null)) || (UVar11 = UnityEngine_Transform.get_position(pUVar8), pUVar9 == null)) goto LAB_026fd1cc;
			UnityEngine_Rigidbody.set_position(pUVar9,UVar11);
			if ((this.dock == null) || (pUVar8 = this.dock.slot, pUVar8 == null)) goto LAB_026fd1cc;
			UVar12 = UnityEngine_Transform.get_rotation(pUVar8);
			UnityEngine_Rigidbody.set_rotation(pUVar9,UVar12);
		}
		this._Docked_k__BackingField = true;
		if (this.dock == null) goto LAB_026fd1cc;
		Wardraft_CargoPlane_TabletDock.SetDocked(this.dock,true);
		if (!sound) {
			return;
		}
		pWVar7 = this.dock;
		if (pWVar7 == null) goto LAB_026fd1cc;
		x = pWVar7.dockClip;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(x,null);
		if (bVar1) {
			return;
		}
		pUVar8 = pWVar7.slot;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(pUVar8,null);
		if (bVar1) {
			return;
		}
		ppWVar6 = &pWVar7.dockSet;
		if (*ppWVar6 == null) {
			pWVar3 = func_0x02600c80(Wardraft_Audio_SoundSet_TypeInfo);
			Wardraft_Audio_SoundSet.ctor(pWVar3);
			pUVar4 = func_0x02600adc(UnityEngine_AudioClip___TypeInfo,1);
			if (pUVar4 == null) goto LAB_02701184;
			pUVar4[0] = pWVar7.dockClip;
			func_0x026009b8();
			if (pWVar3 == null) goto LAB_02701184;
			pWVar3.clips = pUVar4;
			func_0x026009b8(&pWVar3.clips,pUVar4);
			pWVar3.volume = 0.8;
			pWVar3.minDistance = 0.6;
			pWVar3.maxDistance = 12.0;
			pWVar3.pitch = 1.0;
			pWVar3.pitchRandom = 0.05;
			*ppWVar6 = pWVar3;
			func_0x026009b8(ppWVar6,pWVar3);
		}
		if (pWVar7.slot != null) {
			pWVar3 = *ppWVar6;
			UVar11 = UnityEngine_Transform.get_position(pWVar7.slot);
			method_00 = 0x0;
			pUVar9 = Wardraft_Audio_SfxPool.Prepare(pWVar3,UVar11,1.0,5,method_00);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar1 = UnityEngine_Object.op_Equality(pUVar9,null);
			if (bVar1) {
				return;
			}
			if (pUVar9 != null) {
				fVar10 = UnityEngine_AudioSource.get_pitch(pUVar9);
				UnityEngine_AudioSource.set_pitch(pUVar9,fVar10 * 1.0);
				UnityEngine_AudioSource.set_rolloffMode(pUVar9,0);
				if (pWVar3 != null) {
					UnityEngine_AudioSource.set_minDistance(pUVar9,pWVar3.minDistance);
					UnityEngine_AudioSource.set_maxDistance(pUVar9,pWVar3.maxDistance);
					UnityEngine_AudioSource.Play(pUVar9);
					pSVar5 = Wardraft_Audio_SfxPool.Played;
					if (pSVar5 == null) {
						return;
					}
					(*(code *)pSVar5.invoke_impl)(pSVar5.method_code,pUVar9,pWVar3,pSVar5.method);
					return;
				}
			}
			ThrowNullReferenceException();
		}
		LAB_02701184:
		ThrowNullReferenceException();
	}

	public void .ctor()
	{
		System_Boolean_array *pSVar1;

		this.dissolveSeconds = 0.3;
		(this.screenSize).x = 0.31;
		(this.screenSize).y = 0.194;
		this.dockSnapDistance = 0.16;
		*(undefined8 *)&(this.cabin).m_Center.z = 0x4013333340000000;
		(this.cabin).m_Center.x = 0.0;
		(this.cabin).m_Center.y = 1.4;
		this.fingertipRadius = 0.0085;
		this.touchSlop = 0.003;
		(this.cabin).m_Extents.y = 1.8;
		(this.cabin).m_Extents.z = 9.5;
		this.hapticAmplitude = 0.22;
		this.hapticDuration = 0.018;
		this.liftHeight = 0.01;
		this.tapCooldown = 0.12;
		(this.solidHalf).x = 0.1935;
		(this.solidHalf).y = 0.137;
		this.grabTouch = 0.012;
		this.contactGap = 0.0012;
		this.solidFront = -0.0215;
		this.solidBack = 0.0228;
		this.armed = true;
		this.lastTap = -10.0;
		this.shownTransition = -20.0;
		(this.shownCursor).m_Width = 0.0;
		(this.shownCursor).m_Height = 0.0;
		(this.shownCursor).m_XMin = -1.0;
		(this.shownCursor).m_YMin = -1.0;
		pSVar1 = func_0x02600adc(bool___TypeInfo,2);
		this.solved = pSVar1;
		func_0x026009b8(&this.solved);
		this.solveSide = -1;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}

	private static void .cctor()
	{
		int iVar1;

		iVar1 = UnityEngine_Shader.PropertyToID("_MainTex");
		Wardraft_CargoPlane_TabletDevice.MainTexId = iVar1;
		iVar1 = UnityEngine_Shader.PropertyToID("_Trans");
		Wardraft_CargoPlane_TabletDevice.TransId = iVar1;
		iVar1 = UnityEngine_Shader.PropertyToID("_Flash");
		Wardraft_CargoPlane_TabletDevice.FlashId = iVar1;
		iVar1 = UnityEngine_Shader.PropertyToID("_FlashT");
		Wardraft_CargoPlane_TabletDevice.FlashTId = iVar1;
		iVar1 = UnityEngine_Shader.PropertyToID("_Cursor");
		Wardraft_CargoPlane_TabletDevice.CursorId = iVar1;
		iVar1 = UnityEngine_Shader.PropertyToID("_Focus");
		Wardraft_CargoPlane_TabletDevice.FocusId = iVar1;
		iVar1 = UnityEngine_Shader.PropertyToID("_Pulse");
		Wardraft_CargoPlane_TabletDevice.PulseId = iVar1;
		iVar1 = UnityEngine_Shader.PropertyToID("_Progress");
		Wardraft_CargoPlane_TabletDevice.ProgressId = iVar1;
		iVar1 = UnityEngine_Shader.PropertyToID("_LiveDot");
		Wardraft_CargoPlane_TabletDevice.LiveDotId = iVar1;
		return;
	}
}

