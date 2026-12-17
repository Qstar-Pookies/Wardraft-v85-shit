// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.CargoPlane
public sealed class PlaneJump : MonoBehaviour // TypeDefIndex: 302
{
	// Fields
	[Tooltip("The invisible wall at the ramp's end (off while the ramp is open and a mode is picked).")]
	public Collider endWall; // 0x20
	[Tooltip("World Z of the ramp's end: a head behind it = jumped.")]
	public float jumpZ; // 0x28
	[Tooltip("A head this low (world Y) = jumped (fell off the ramp's side / end).")]
	public float jumpY; // 0x2C
	[Tooltip("The ramp's hinge Z (the sign hangs just inside it).")]
	public float rampHingeZ; // 0x30
	private static readonly int AlarmId; // 0x0
	private const float ArmSeconds = 0.25;
	private bool armed; // 0x34
	private float insideSince; // 0x38
	private bool loggedIgnored; // 0x3C
	[CompilerGenerated]
	private static int <IgnoredUnplaced>k__BackingField; // 0x4
	[CompilerGenerated]
	private static int <Arms>k__BackingField; // 0x8
	[CompilerGenerated]
	private static bool <Armed>k__BackingField; // 0xC
	private const float PastRescueSeconds = 1;
	private float pastSince; // 0x40
	[CompilerGenerated]
	private static int <Rescues>k__BackingField; // 0x10
	private TextMeshPro sign; // 0x48
	private float nextSign; // 0x50
	[CompilerGenerated]
	private static string <SignText>k__BackingField; // 0x18
	[CompilerGenerated]
	private static string <SignShown>k__BackingField; // 0x20
	[CompilerGenerated]
	private static float <SignAlpha>k__BackingField; // 0x28
	private const float SignFadeIn = 0.3;
	private const float SignFadeOut = 0.3;
	private const float SignSwapOut = 0.15;
	private const float SignSwapIn = 0.2;
	private static readonly int FaceColorId; // 0x2C
	private static readonly int OutlineColorId; // 0x30
	private static readonly int UnderlayColorId; // 0x34
	private Material signMat; // 0x58
	private MeshRenderer signRenderer; // 0x60
	private Color faceBase; // 0x68
	private Color outlineBase; // 0x78
	private Color underlayBase; // 0x88
	private string targetSign; // 0x98
	private string shownSign; // 0xA0
	private PlaneParty.SignTint targetTint; // 0xA8
	private PlaneParty.SignTint shownTint; // 0xAC
	private bool signSwap; // 0xB0
	private float signAlpha; // 0xB4
	private float signInSeconds; // 0xB8
	private Nullable<Color> signBaseColor; // 0xBC

	// Properties
	private static bool ModePicked { get; }
	public static bool Open { get; }
	public static int IgnoredUnplaced { get; set; }
	public static int Arms { get; set; }
	public static bool Armed { get; set; }
	private static bool LocalSettled { get; }
	public static int Rescues { get; set; }
	public static string SignText { get; set; }
	public static string SignShown { get; set; }
	public static float SignAlpha { get; set; }

	// Methods

	private static bool get_ModePicked()
	{
		bool bVar1;
		byte bVar2;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *method_00;
		Wardraft_CargoPlane_PlaneParty_o *pWVar3;

		if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar3 = Wardraft_CargoPlane_PlaneParty._Main_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar3,null);
		if (bVar1) {
			method_00 = extraout_x1;
			if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				method_00 = extraout_x1_00;
			}
			if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				method_00 = extraout_x1_02;
			}
			pWVar3 = Wardraft_CargoPlane_PlaneParty._Main_k__BackingField;
			bVar2 = Wardraft_CargoPlane_PlaneParty.get_Mode(pWVar3,method_00);
			bVar1 = bVar2 != 0;
		}
		else {
			bVar1 = false;
		}
		return bVar1;
	}

	public static bool get_Open()
	{
		byte bVar1;
		bool bVar2;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *method_00;
		MethodInfo *method_01;
		Wardraft_CargoPlane_PlaneParty_o *pWVar3;
		Wardraft_CargoPlane_RampDoor_o *this;

		if ((Wardraft_CargoPlane_RampDoor_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_CargoPlane_RampDoor_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		this = Wardraft_CargoPlane_RampDoor._Main_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar2 = UnityEngine_Object.op_Inequality(this,null);
		if (bVar2) {
			bVar2 = Wardraft_CargoPlane_RampDoor.get_NetworkOpen(this,method_01);
			if (bVar2) {
				if ((Wardraft_CargoPlane_PlaneJump_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar3 = Wardraft_CargoPlane_PlaneParty._Main_k__BackingField;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar2 = UnityEngine_Object.op_Inequality(pWVar3,null);
				if (bVar2) {
					method_00 = extraout_x1;
					if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						method_00 = extraout_x1_00;
					}
					if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						method_00 = extraout_x1_02;
					}
					pWVar3 = Wardraft_CargoPlane_PlaneParty._Main_k__BackingField;
					bVar1 = Wardraft_CargoPlane_PlaneParty.get_Mode(pWVar3,method_00);
					bVar2 = bVar1 != 0;
				}
				else {
					bVar2 = false;
				}
				return bVar2;
			}
		}
		return false;
	}

	[CompilerGenerated]
	public static int get_IgnoredUnplaced()
	{
		if ((Wardraft_CargoPlane_PlaneJump_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_CargoPlane_PlaneJump._IgnoredUnplaced_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_IgnoredUnplaced(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_CargoPlane_PlaneJump_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_PlaneJump_TypeInfo,method);
		}
		Wardraft_CargoPlane_PlaneJump._IgnoredUnplaced_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static int get_Arms()
	{
		if ((Wardraft_CargoPlane_PlaneJump_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_CargoPlane_PlaneJump._Arms_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Arms(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_CargoPlane_PlaneJump_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_PlaneJump_TypeInfo,method);
		}
		Wardraft_CargoPlane_PlaneJump._Arms_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static bool get_Armed()
	{
		if ((Wardraft_CargoPlane_PlaneJump_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_CargoPlane_PlaneJump._Armed_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Armed(bool value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_CargoPlane_PlaneJump_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_PlaneJump_TypeInfo,method);
		}
		Wardraft_CargoPlane_PlaneJump._Armed_k__BackingField = value;
		return;
	}

	private static bool get_LocalSettled()
	{
		bool bVar1;

		if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = Wardraft_CargoPlane_PlaneFlow.get_Busy();
		if (!bVar1) {
			if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = Wardraft_CargoPlane_PlaneFlow.get_Jumping();
			if (!bVar1) {
				if ((Wardraft_Loading_PlayerReady_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = Wardraft_Loading_PlayerReady.get_Frozen();
				if (!bVar1) {
					return Wardraft_Maps_MapState.Pending == false;
				}
			}
		}
		return false;
	}

	private void Disarm()
	{
		MethodInfo *extraout_x1;

		if (this.armed != false) {
			if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Debug_TypeInfo,method);
			}
			UnityEngine_Debug.Log("[Plane] Jump check off (trip / loading).");
		}
		this.armed = false;
		if ((Wardraft_CargoPlane_PlaneJump_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_CargoPlane_PlaneJump_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_CargoPlane_PlaneJump._Armed_k__BackingField = false;
		this.insideSince = -1.0;
		this.pastSince = -1.0;
		this.loggedIgnored = false;
		return;
	}

	[CompilerGenerated]
	public static int get_Rescues()
	{
		if ((Wardraft_CargoPlane_PlaneJump_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_CargoPlane_PlaneJump._Rescues_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Rescues(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_CargoPlane_PlaneJump_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_PlaneJump_TypeInfo,method);
		}
		Wardraft_CargoPlane_PlaneJump._Rescues_k__BackingField = value;
		return;
	}

	private void RescueIntoCabin(Player loco, Vector3 head)
	{
		int iVar1;
		bool bVar2;
		System_Collections_Generic_List_Vector3__o *__this_00;
		Wardraft_Combat_SpawnPoint_o *x;
		Il2CppObject *arg0;
		Il2CppObject *arg1;
		System_String_o *message;
		UnityEngine_Transform_o *pUVar3;
		UnityEngine_Vector3_StaticFields *pUVar4;
		undefined4 uVar5;
		undefined4 uVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		UnityEngine_Vector3_o UVar10;
		UnityEngine_Vector3_o UVar11;
		UnityEngine_Vector3_o headPosition;
		float fStack_90;
		float fStack_8c;
		float fStack_88;
		undefined4 uStack_44;

		this.pastSince = -1.0;
		__this_00 =  func_0x02600c80(System_Collections_Generic_List<Vector3>_TypeInfo);
		System_Collections_Generic_List<Vector3>.ctor(__this_00,Method_System_Collections_Generic_List<Vector3>__ctor__);
		if ((Wardraft_Combat_SpawnPoint_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		x = Wardraft_Combat_SpawnPoint.PickFarthest(__this_00);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar2 = UnityEngine_Object.op_Equality(x,null);
		if (bVar2) {
			return;
		}
		if ((Wardraft_CargoPlane_PlaneJump_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_CargoPlane_PlaneJump_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		iVar1 = Wardraft_CargoPlane_PlaneJump._Rescues_k__BackingField;
		if ((Wardraft_CargoPlane_PlaneJump_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_CargoPlane_PlaneJump._Rescues_k__BackingField = iVar1 + 1;
		uStack_44 = 0x3f800000;
		arg0 = func_0x02600b74(float_TypeInfo,&uStack_44);
		fStack_90 = head.x;
		fStack_8c = head.y;
		fStack_88 = head.z;
		arg1 = func_0x02600b74(UnityEngine_Vector3_TypeInfo,&fStack_90);
		message = System_String.Format("[Plane] Placed but outside the cabin for {0:F0} s (head {1}) before the jump check armed: back onto the plane spawn.",arg0,arg1);
		if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Debug_TypeInfo);
		}
		UnityEngine_Debug.LogWarning(message);
		if ((x != null) && (pUVar3 = UnityEngine_Component.get_transform(x), pUVar3 != null)) {
			UVar10 = UnityEngine_Transform.get_position(pUVar3);
			pUVar4 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar7 = (pUVar4.upVector).x;
			fVar8 = (pUVar4.upVector).y;
			fVar9 = (pUVar4.upVector).z;
			pUVar3 = UnityEngine_Component.get_transform(x);
			if (pUVar3 != null) {
				uVar5 = 0;
				uVar6 = 0;
				UVar11 = UnityEngine_Transform.get_eulerAngles(pUVar3);
				if ((Wardraft_Player_LocomotionTeleport_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UVar11.x,CONCAT44(uVar5,UVar11.y),CONCAT44(uVar6,UVar11.z));
				}
				headPosition.y = UVar10.y + fVar8 * 1.5;
				headPosition.x = UVar10.x + fVar7 * 1.5;
				headPosition.z = UVar10.z + fVar9 * 1.5;
				Wardraft_Player_LocomotionTeleport.TeleportHead(loco,headPosition,UVar11.y);
				return;
			}
		}
		ThrowNullReferenceException();
	}

	private void OnEnable()
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_CargoPlane_PlaneJump_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_PlaneJump_TypeInfo,method);
		}
		UnityEngine_Shader.SetGlobalFloat(Wardraft_CargoPlane_PlaneJump.AlarmId,0.0);
		this.armed = false;
		if ((Wardraft_CargoPlane_PlaneJump_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_CargoPlane_PlaneJump._Armed_k__BackingField = false;
		this.insideSince = -1.0;
		return;
	}

	private void OnDisable()
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_CargoPlane_PlaneJump_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_PlaneJump_TypeInfo,method);
		}
		UnityEngine_Shader.SetGlobalFloat(Wardraft_CargoPlane_PlaneJump.AlarmId,0.0);
		this.armed = false;
		if ((Wardraft_CargoPlane_PlaneJump_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_CargoPlane_PlaneJump._Armed_k__BackingField = false;
		return;
	}

	[CompilerGenerated]
	public static string get_SignText()
	{
		if ((Wardraft_CargoPlane_PlaneJump_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_CargoPlane_PlaneJump._SignText_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_SignText(string value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		System_String_o **ppSVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_CargoPlane_PlaneJump_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_PlaneJump_TypeInfo,method);
		}
		ppSVar4 = &Wardraft_CargoPlane_PlaneJump._SignText_k__BackingField;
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

	[CompilerGenerated]
	public static string get_SignShown()
	{
		if ((Wardraft_CargoPlane_PlaneJump_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_CargoPlane_PlaneJump._SignShown_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_SignShown(string value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		System_String_o **ppSVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_CargoPlane_PlaneJump_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_PlaneJump_TypeInfo,method);
		}
		ppSVar4 = &Wardraft_CargoPlane_PlaneJump._SignShown_k__BackingField;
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

	[CompilerGenerated]
	public static float get_SignAlpha()
	{
		if ((Wardraft_CargoPlane_PlaneJump_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_CargoPlane_PlaneJump._SignAlpha_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_SignAlpha(float value)
	{
		if ((Wardraft_CargoPlane_PlaneJump_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_CargoPlane_PlaneJump._SignAlpha_k__BackingField = value;
		return;
	}

	private void UpdateSign()
	{
		undefined4 uVar1;
		undefined4 uVar2;
		undefined4 uVar3;
		undefined4 uVar4;
		undefined4 uVar5;
		undefined4 uVar6;
		bool bVar7;
		Wardraft_CargoPlane_PlaneParty_c *method_00;
		System_String_o *pSVar8;
		System_String_o **ppSVar9;
		System_String_o **ppSVar10;
		UnityEngine_GameObject_o *pUVar11;
		UnityEngine_MeshRenderer_o *pUVar12;
		MethodInfo *extraout_x1;
		MethodInfo *method_01;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_02;
		UnityEngine_Object_o *pUVar13;
		UnityEngine_Material_o *__this_00;
		TMPro_TextMeshPro_o *pTVar14;
		System_Nullable_Color__o *__this_01;
		int iVar15;
		float fVar16;
		float fVar17;
		float fVar18;
		undefined4 uVar21;
		ulong in_d2;
		undefined4 uVar23;
		undefined4 in_s3;
		float fVar24;
		float fVar25;
		float fVar26;
		float fVar27;
		UnityEngine_Color_o value;
		UnityEngine_Color_o UVar28;
		UnityEngine_Color_o value_00;
		UnityEngine_Color_o value_01;
		ulong uVar19;
		undefined8 uVar20;
		undefined8 uVar22;

		fVar16 = UnityEngine_Time.get_unscaledTime();
		if (this.nextSign <= fVar16) {
			fVar16 = UnityEngine_Time.get_unscaledTime();
			this.nextSign = fVar16 + 0.5;
			if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar7 = Wardraft_CargoPlane_Destinations.get_InPlane();
			pSVar8 = "";
			if (bVar7) {
				method_00 = Wardraft_CargoPlane_PlaneParty_TypeInfo;
				if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
					method_00 = func_0x02600b6c();
				}
				pSVar8 = Wardraft_CargoPlane_PlaneParty.RampInfo(method_00);
			}
			if (pSVar8 == null) goto LAB_02cc9fe8;
			if (pSVar8._stringLength < 1) {
				iVar15 = 0;
			}
			else {
				if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				iVar15 = Wardraft_CargoPlane_PlaneParty._RampInfoTint_k__BackingField;
			}
			if ((Wardraft_CargoPlane_PlaneJump_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_CargoPlane_PlaneJump_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			ppSVar9 = &Wardraft_CargoPlane_PlaneJump._SignText_k__BackingField;
			*ppSVar9 = pSVar8;
			func_0x026009b8(ppSVar9,pSVar8);
			this.targetSign = pSVar8;
			func_0x026009b8(&this.targetSign,pSVar8);
			this.targetTint = iVar15;
			bVar7 = System_String.op_Equality(pSVar8,this.shownSign);
			if (bVar7) {
				bVar7 = iVar15 != this.shownTint;
			}
			else {
				bVar7 = true;
			}
			this.signSwap = bVar7;
		}
		fVar16 = UnityEngine_Time.get_unscaledDeltaTime();
		uVar19 = 0x3dcccccd;
		fVar16 = (float)NEON_fminnm(fVar16,0x3dcccccd);
		method_02 = extraout_x1;
		if (this.signSwap != false) {
			fVar17 = this.signAlpha;
			if (0.0 < fVar17) {
				if (this.targetSign == null) goto LAB_02cc9fe8;
				fVar16 = fVar16 / *(float *)(&UNK_01156868 /* constant table: float[] {0.15, 0.3, -7.9, -2.2} or int[] {1041865114, 1050253722, -1057174323, -1072902963} */ + (ulong)(this.targetSign._stringLength == 0) * 4);
				fVar18 = fVar16;
				if (0.0 - fVar17 < 0.0) {
					fVar18 = -fVar16;
				}
				fVar18 = fVar17 + fVar18;
				if (ABS(0.0 - fVar17) <= fVar16) {
					fVar18 = 0.0;
				}
				if (this.signAlpha == fVar18) {
					pUVar13 = this.signMat;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar7 = UnityEngine_Object.op_Inequality(pUVar13,null);
					if (bVar7) {
						return;
					}
				}
				this.signAlpha = fVar18;
				if ((Wardraft_CargoPlane_PlaneJump_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_CargoPlane_PlaneJump_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_CargoPlane_PlaneJump._SignAlpha_k__BackingField = fVar18;
				pUVar13 = this.signMat;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar7 = UnityEngine_Object.op_Inequality(pUVar13,null);
				if (bVar7) {
					uVar5 = (this.underlayBase).r;
					uVar6 = (this.underlayBase).g;
					value_01.g = (float)uVar6;
					value_01.r = (float)uVar5;
					uVar3 = (this.outlineBase).r;
					uVar4 = (this.outlineBase).g;
					value_00.g = (float)uVar4;
					value_00.r = (float)uVar3;
					uVar1 = (this.faceBase).r;
					uVar2 = (this.faceBase).g;
					UVar28.g = (float)uVar2;
					UVar28.r = (float)uVar1;
					fVar16 = (this.underlayBase).b;
					fVar24 = (this.faceBase).b;
					fVar26 = (this.faceBase).a;
					fVar27 = (this.outlineBase).b;
					fVar25 = (this.outlineBase).a;
					fVar17 = (this.underlayBase).a;
					__this_00 = this.signMat;
					if ((Wardraft_CargoPlane_PlaneJump_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if (__this_00 == null) goto LAB_02cca7e0;
					UVar28.a = fVar26 * fVar18;
					UVar28.b = fVar24;
					UnityEngine_Material.SetColor(__this_00,Wardraft_CargoPlane_PlaneJump.FaceColorId, UVar28);
					if (this.signMat == null) goto LAB_02cca7e0;
					value_00.a = fVar25 * fVar18;
					value_00.b = fVar27;
					UnityEngine_Material.SetColor(this.signMat, Wardraft_CargoPlane_PlaneJump.OutlineColorId,value_00);
					if (this.signMat == null) goto LAB_02cca7e0;
					value_01.a = fVar17 * fVar18;
					value_01.b = fVar16;
					UnityEngine_Material.SetColor(this.signMat, Wardraft_CargoPlane_PlaneJump.UnderlayColorId,value_01);
				}
				else {
					pTVar14 = this.sign;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar7 = UnityEngine_Object.op_Inequality(pTVar14,null);
					if (bVar7) {
						if (this.sign == null) goto LAB_02cca7e0;
						TMPro_TMP_Text.set_alpha(this.sign,fVar18);
					}
				}
				pUVar13 = this.signRenderer;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar7 = UnityEngine_Object.op_Inequality(pUVar13,null);
				if (!bVar7) {
					return;
				}
				if (this.signRenderer != null) {
					bVar7 = UnityEngine_Renderer.get_enabled(this.signRenderer);
					if (0.0 < fVar18 == bVar7) {
						return;
					}
					pUVar12 = this.signRenderer;
					if (pUVar12 != null) {
						if (pcRam0000000005e1a1e8 == (code *)0x0) {
							pcRam0000000005e1a1e8 = (code *)func_0x026009d0(&UNK_0117476c /* constant table: int[] {1953066581, 1735279993, 778399337, 1684956498} */);
						}
						(*pcRam0000000005e1a1e8)(pUVar12,0.0 < fVar18);
						return;
					}
				}
		LAB_02cca7e0:
				ThrowNullReferenceException();
			}
			ppSVar9 = &this.shownSign;
			if (*ppSVar9 == null) goto LAB_02cc9fe8;
			iVar15 = (*ppSVar9)._stringLength;
			this.signSwap = false;
			this.shownSign = this.targetSign;
			func_0x026009b8(ppSVar9);
			this.shownTint = this.targetTint;
			pSVar8 = this.shownSign;
			if ((Wardraft_CargoPlane_PlaneJump_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_CargoPlane_PlaneJump_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			ppSVar10 = &Wardraft_CargoPlane_PlaneJump._SignShown_k__BackingField;
			*ppSVar10 = pSVar8;
			func_0x026009b8(ppSVar10,pSVar8);
			if (*ppSVar9 == null) goto LAB_02cc9fe8;
			if ((*ppSVar9)._stringLength == 0) {
				pTVar14 = this.sign;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar7 = UnityEngine_Object.op_Inequality(pTVar14,null);
				if (!bVar7) {
					return;
				}
				if ((this.sign != null) && (pUVar11 = UnityEngine_Component.get_gameObject(this.sign), pUVar11 != null)) {
					bVar7 = UnityEngine_GameObject.get_activeSelf(pUVar11);
					if (!bVar7) {
						return;
					}
					if ((this.sign != null) && (pUVar11 = UnityEngine_Component.get_gameObject(this.sign), pUVar11 != null)) {
						if (pcRam0000000005e1ae08 == (code *)0x0) {
							pcRam0000000005e1ae08 = (code *)func_0x026009d0(&UNK_01187218 /* constant table: int[] {1953066581, 1735279993, 778399337, 1701667143} */);
						}
						(*pcRam0000000005e1ae08)(pUVar11,0);
						return;
					}
				}
				goto LAB_02cc9fe8;
			}
			Wardraft_CargoPlane_PlaneJump.EnsureSign(this,method_01);
			__this_01 = &this.signBaseColor;
			if (__this_01.hasValue == false) {
				pTVar14 = this.sign;
				if (pTVar14 == null) goto LAB_02cc9fe8;
				value.r = (*(pTVar14.klass.vtable)._22_get_color.methodPtr) (pTVar14,(pTVar14.klass.vtable)._22_get_color.method);
				value.g = (undefined4)uVar19;
				value.b = (undefined4)in_d2;
				value.a = (float)in_s3;
				in_d2 = in_d2 & 0xffffffff00000000;
				uVar19 = uVar19 & 0xffffffff00000000;
				System_Nullable<Color>.ctor(&stack0xffffffffffffffa8,value, Method_System_Nullable<Color>__ctor__);
				(this.signBaseColor).value.a = 0.0;
				(this.signBaseColor).value.g = 0.0;
				(this.signBaseColor).value.b = 0.0;
				__this_01.hasValue = false;
				*(undefined3 *)&__this_01.field_0x1 = 0;
				(__this_01.value).r = 0.0;
			}
			uVar23 = (undefined4)(in_d2 >> 0x20);
			uVar21 = (undefined4)(uVar19 >> 0x20);
			pTVar14 = this.sign;
			if (this.shownTint == 1) {
				uVar20 = 0x3e6147ae;
				uVar22 = 0x3e3851ec;
				fVar18 = 1.0;
				fVar17 = 1.0;
			}
			else if (this.shownTint == 2) {
				fVar17 = 0.3;
				uVar22 = 0x3ec28f5c;
				fVar18 = 1.0;
				uVar20 = 0x3f800000;
			}
			else {
				UVar28 = System_Nullable<Color>.get_Value(__this_01,Method_System_Nullable<Color>_get_Value__);
				fVar18 = UVar28.a;
				uVar22 = CONCAT44(uVar23,UVar28.b);
				uVar20 = CONCAT44(uVar21,UVar28.g);
				fVar17 = UVar28.r;
			}
			if (pTVar14 == null) goto LAB_02cc9fe8;
			(*(pTVar14.klass.vtable)._23_set_color.methodPtr) (fVar17,uVar20,uVar22,fVar18,pTVar14,(pTVar14.klass.vtable)._23_set_color.method);
			if (this.sign == null) goto LAB_02cc9fe8;
			TMPro_TMP_Text.SetText(this.sign,this.shownSign,true);
			if ((this.sign == null) || (pUVar11 = UnityEngine_Component.get_gameObject(this.sign), pUVar11 == null)) goto LAB_02cc9fe8;
			bVar7 = UnityEngine_GameObject.get_activeSelf(pUVar11);
			method_02 = extraout_x1_00;
			if (!bVar7) {
				if ((this.sign == null) || (pUVar11 = UnityEngine_Component.get_gameObject(this.sign), pUVar11 == null)) goto LAB_02cc9fe8;
				UnityEngine_GameObject.SetActive(pUVar11,true);
				method_02 = extraout_x1_01;
			}
			this.signInSeconds = *(float *)(&UNK_01157460 /* constant table: float[] {0.3, 0.2, 87, 3} or int[] {1050253722, 1045220557, 1118699520, 1077936128} */ + (ulong)(0 < iVar15) * 4);
		}
		if (this.shownSign != null) {
			if ((0 < this.shownSign._stringLength) && (fVar17 = this.signAlpha, fVar17 < 1.0)) {
				fVar16 = fVar16 / this.signInSeconds;
				fVar18 = fVar16;
				if (1.0 - fVar17 < 0.0) {
					fVar18 = -fVar16;
				}
				fVar18 = fVar17 + fVar18;
				if (ABS(1.0 - fVar17) <= fVar16) {
					fVar18 = 1.0;
				}
				Wardraft_CargoPlane_PlaneJump.SetSignAlpha(this,fVar18,method_02);
			}
			return;
		}
		LAB_02cc9fe8:
		ThrowNullReferenceException();
	}

	private bool EnsureSign()
	{
		undefined1 auVar1 [12];
		bool bVar2;
		Wardraft_Combat_DeathScreenSettings_o *__this_00;
		UnityEngine_Transform_o *pUVar3;
		UnityEngine_Object_o *x;
		TMPro_TMP_FontAsset_o *pTVar4;
		UnityEngine_Object_o *__this_01;
		UnityEngine_MeshRenderer_o *pUVar5;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		UnityEngine_Vector3_StaticFields *pUVar6;
		TMPro_TextMeshPro_o **ppTVar7;
		TMPro_TextMeshPro_o *pTVar8;
		UnityEngine_Material_o **ppUVar9;
		UnityEngine_Material_o *pUVar10;
		float fVar11;
		float fVar12;
		float fVar13;
		float fVar14;
		UnityEngine_Vector3_o UVar15;
		UnityEngine_Quaternion_o rotation;
		UnityEngine_Color_o UVar16;

		ppTVar7 = &this.sign;
		pTVar8 = *ppTVar7;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar2 = UnityEngine_Object.op_Inequality(pTVar8,null);
		if (bVar2) {
			return true;
		}
		__this_00 = Wardraft_Combat_DeathScreenSettings.Get();
		pUVar3 = UnityEngine_Component.get_transform(this);
		if (__this_00 != null) {
			fVar14 = __this_00.footerSize;
			UVar16 = __this_00.titleColor;
			UVar15 = UnityEngine_Vector3.zeroVector;
			if ((Wardraft_Match_MatchUi_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pTVar8 = Wardraft_Match_MatchUi.Text(pUVar3,"RampSign",UVar15, (UnityEngine_Vector2_o)0x3df5c28f3f1eb852,fVar14 * 1.1,fVar14 * 0.6,UVar16, 0x202,true,0);
			*ppTVar7 = pTVar8;
			func_0x026009b8(ppTVar7,pTVar8);
			if (*ppTVar7 != null) {
				pUVar3 = TMPro_TextMeshPro.get_transform(*ppTVar7);
				fVar14 = this.rampHingeZ;
				rotation = UnityEngine_Quaternion.Internal_FromEulerRad((UnityEngine_Vector3_o)(ZEXT412(0x40490fdb) << 0x20));
				if (pUVar3 != null) {
					auVar1._4_4_ = fVar14 + 0.18;
					auVar1._0_4_ = 0x40033333;
					auVar1._8_4_ = 0;
					UnityEngine_Transform.SetPositionAndRotation(pUVar3,(UnityEngine_Vector3_o)(auVar1 << 0x20),rotation);
					if (*ppTVar7 != null) {
						pUVar3 = TMPro_TextMeshPro.get_transform(*ppTVar7);
						if (pUVar3 != null) {
							pUVar6 = UnityEngine_Vector3_TypeInfo.static_fields;
							UVar15.z = (pUVar6.oneVector).z * 3.2;
							UVar15.y = (pUVar6.oneVector).y * 3.2;
							UVar15.x = (pUVar6.oneVector).x * 3.2;
							UnityEngine_Transform.set_localScale(pUVar3,UVar15);
							x =  UnityEngine_Resources.Load<object>("UI/RampSignText", Method_UnityEngine_Resources_Load<Material>__);
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(UnityEngine_Object_TypeInfo);
							}
							bVar2 = UnityEngine_Object.op_Equality(x,null);
							if (bVar2) {
								if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								UnityEngine_Debug.LogWarning("[Plane] Resources/UI/RampSignText.mat missing: the ramp sign uses the font's own material.");
								pTVar4 = Wardraft_Combat_DeathScreenSettings.get_TitleFont(__this_00);
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c(UnityEngine_Object_TypeInfo);
								}
								bVar2 = UnityEngine_Object.op_Inequality(pTVar4,null);
								x = 0x0;
								if (bVar2) {
									pTVar4 = Wardraft_Combat_DeathScreenSettings.get_TitleFont(__this_00);
									if (pTVar4 == null) goto LAB_02ccadf0;
									x = pTVar4.material;
								}
							}
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar2 = UnityEngine_Object.op_Inequality(x,null);
							if (bVar2) {
								__this_01 = func_0x02600c80(UnityEngine_Material_TypeInfo);
								UnityEngine_Material.ctor(__this_01,x);
								if (__this_01 == null) goto LAB_02ccadf0;
								UnityEngine_Object.set_name(__this_01,"RampSign (depth-tested)");
								ppUVar9 = &this.signMat;
								*ppUVar9 = __this_01;
								func_0x026009b8(ppUVar9,__this_01);
								pTVar8 = this.sign;
								if (pTVar8 == null) goto LAB_02ccadf0;
								(*(pTVar8.klass.vtable)._68_set_fontSharedMaterial.methodPtr) (pTVar8,*ppUVar9,(pTVar8.klass.vtable)._68_set_fontSharedMaterial.method);
								pUVar10 = *ppUVar9;
								if ((Wardraft_CargoPlane_PlaneJump_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								if (pUVar10 == null) goto LAB_02ccadf0;
								bVar2 = UnityEngine_Material.HasProperty(pUVar10,Wardraft_CargoPlane_PlaneJump. FaceColorId);
								if (bVar2) {
									pUVar10 = *ppUVar9;
									if ((Wardraft_CargoPlane_PlaneJump_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									if (pUVar10 == null) goto LAB_02ccadf0;
									UVar16 = UnityEngine_Material.GetColor(pUVar10,Wardraft_CargoPlane_PlaneJump. FaceColorId);
									fVar13 = UVar16.a;
									fVar12 = UVar16.b;
									fVar11 = UVar16.g;
									fVar14 = UVar16.r;
								}
								else {
									fVar14 = 1.0;
									fVar11 = 1.0;
									fVar12 = 1.0;
									fVar13 = 1.0;
								}
								(this.faceBase).r = fVar14;
								(this.faceBase).g = fVar11;
								(this.faceBase).b = fVar12;
								(this.faceBase).a = fVar13;
								pUVar10 = this.signMat;
								if ((Wardraft_CargoPlane_PlaneJump_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								if (pUVar10 == null) goto LAB_02ccadf0;
								bVar2 = UnityEngine_Material.HasProperty(pUVar10,Wardraft_CargoPlane_PlaneJump. OutlineColorId);
								if (bVar2) {
									pUVar10 = *ppUVar9;
									if ((Wardraft_CargoPlane_PlaneJump_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									if (pUVar10 == null) goto LAB_02ccadf0;
									UVar16 = UnityEngine_Material.GetColor(pUVar10,Wardraft_CargoPlane_PlaneJump. OutlineColorId);
									fVar13 = UVar16.a;
									fVar12 = UVar16.b;
									fVar11 = UVar16.g;
									fVar14 = UVar16.r;
								}
								else {
									fVar13 = 1.0;
									fVar14 = 0.0;
									fVar11 = 0.0;
									fVar12 = 0.0;
								}
								(this.outlineBase).r = fVar14;
								(this.outlineBase).g = fVar11;
								(this.outlineBase).b = fVar12;
								(this.outlineBase).a = fVar13;
								pUVar10 = this.signMat;
								if ((Wardraft_CargoPlane_PlaneJump_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								if (pUVar10 == null) goto LAB_02ccadf0;
								bVar2 = UnityEngine_Material.HasProperty(pUVar10,Wardraft_CargoPlane_PlaneJump. UnderlayColorId);
								if (bVar2) {
									pUVar10 = *ppUVar9;
									if ((Wardraft_CargoPlane_PlaneJump_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									if (pUVar10 == null) goto LAB_02ccadf0;
									UVar16 = UnityEngine_Material.GetColor(pUVar10,Wardraft_CargoPlane_PlaneJump. UnderlayColorId);
									fVar13 = UVar16.a;
									fVar12 = UVar16.b;
									fVar11 = UVar16.g;
									fVar14 = UVar16.r;
								}
								else {
									fVar14 = 0.0;
									fVar11 = 0.0;
									fVar12 = 0.0;
									fVar13 = 0.0;
								}
								(this.underlayBase).r = fVar14;
								(this.underlayBase).g = fVar11;
								(this.underlayBase).b = fVar12;
								(this.underlayBase).a = fVar13;
							}
							if (*ppTVar7 != null) {
								pUVar5 =  UnityEngine_Component.GetComponent<object>(*ppTVar7,  Method_UnityEngine_Component_GetComponent<MeshRenderer>__);
								this.signRenderer = pUVar5;
								func_0x026009b8();
								this.signAlpha = 1.0;
								Wardraft_CargoPlane_PlaneJump.SetSignAlpha(this,0.0,method_00);
								return true;
							}
						}
					}
				}
			}
		}
		LAB_02ccadf0:
		ThrowNullReferenceException();
	}

	private void SetSignAlpha(float a)
	{
		undefined4 uVar1;
		undefined4 uVar2;
		undefined4 uVar3;
		undefined4 uVar4;
		undefined4 uVar5;
		undefined4 uVar6;
		bool bVar7;
		UnityEngine_MeshRenderer_o *pUVar8;
		MethodInfo *extraout_x1;
		UnityEngine_Object_o *pUVar9;
		UnityEngine_Material_o *__this_00;
		TMPro_TextMeshPro_o *x;
		float fVar10;
		float fVar11;
		float fVar12;
		float fVar13;
		float fVar14;
		float fVar15;
		UnityEngine_Color_o value;
		UnityEngine_Color_o value_00;
		UnityEngine_Color_o value_01;

		if (this.signAlpha == a) {
			pUVar9 = this.signMat;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
			}
			bVar7 = UnityEngine_Object.op_Inequality(pUVar9,null);
			if (bVar7) {
				return;
			}
		}
		this.signAlpha = a;
		if ((Wardraft_CargoPlane_PlaneJump_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_CargoPlane_PlaneJump_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_CargoPlane_PlaneJump._SignAlpha_k__BackingField = a;
		pUVar9 = this.signMat;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar7 = UnityEngine_Object.op_Inequality(pUVar9,null);
		if (bVar7) {
			uVar5 = (this.underlayBase).r;
			uVar6 = (this.underlayBase).g;
			value_01.g = (float)uVar6;
			value_01.r = (float)uVar5;
			uVar3 = (this.outlineBase).r;
			uVar4 = (this.outlineBase).g;
			value_00.g = (float)uVar4;
			value_00.r = (float)uVar3;
			uVar1 = (this.faceBase).r;
			uVar2 = (this.faceBase).g;
			value.g = (float)uVar2;
			value.r = (float)uVar1;
			fVar10 = (this.underlayBase).b;
			fVar12 = (this.faceBase).b;
			fVar14 = (this.faceBase).a;
			fVar15 = (this.outlineBase).b;
			fVar13 = (this.outlineBase).a;
			fVar11 = (this.underlayBase).a;
			__this_00 = this.signMat;
			if ((Wardraft_CargoPlane_PlaneJump_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (__this_00 == null) goto LAB_02cca7e0;
			value.a = fVar14 * a;
			value.b = fVar12;
			UnityEngine_Material.SetColor(__this_00,Wardraft_CargoPlane_PlaneJump.FaceColorId,value);
			if (this.signMat == null) goto LAB_02cca7e0;
			value_00.a = fVar13 * a;
			value_00.b = fVar15;
			UnityEngine_Material.SetColor(this.signMat,Wardraft_CargoPlane_PlaneJump.OutlineColorId,value_00);
			if (this.signMat == null) goto LAB_02cca7e0;
			value_01.a = fVar11 * a;
			value_01.b = fVar10;
			UnityEngine_Material.SetColor(this.signMat, Wardraft_CargoPlane_PlaneJump.UnderlayColorId,value_01);
		}
		else {
			x = this.sign;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar7 = UnityEngine_Object.op_Inequality(x,null);
			if (bVar7) {
				if (this.sign == null) goto LAB_02cca7e0;
				TMPro_TMP_Text.set_alpha(this.sign,a);
			}
		}
		pUVar9 = this.signRenderer;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar7 = UnityEngine_Object.op_Inequality(pUVar9,null);
		if (!bVar7) {
			return;
		}
		if (this.signRenderer != null) {
			bVar7 = UnityEngine_Renderer.get_enabled(this.signRenderer);
			if (0.0 < a == bVar7) {
				return;
			}
			pUVar8 = this.signRenderer;
			if (pUVar8 != null) {
				if (pcRam0000000005e1a1e8 == (code *)0x0) {
					pcRam0000000005e1a1e8 = (code *)func_0x026009d0(&UNK_0117476c /* constant table: int[] {1953066581, 1735279993, 778399337, 1684956498} */);
				}
				(*pcRam0000000005e1a1e8)(pUVar8,0.0 < a);
				return;
			}
		}
		LAB_02cca7e0:
		ThrowNullReferenceException();
	}

	private void OnDestroy()
	{
		System_String_o *pSVar1;
		bool bVar2;
		System_String_o **ppSVar3;
		MethodInfo *extraout_x1;
		UnityEngine_Object_o *pUVar4;

		pUVar4 = this.signMat;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar2 = UnityEngine_Object.op_Inequality(pUVar4,null);
		if (bVar2) {
			pUVar4 = this.signMat;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UnityEngine_Object.Destroy(pUVar4);
		}
		if ((Wardraft_CargoPlane_PlaneJump_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar1 = "";
		if ((Wardraft_CargoPlane_PlaneJump_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		ppSVar3 = &Wardraft_CargoPlane_PlaneJump._SignShown_k__BackingField;
		*ppSVar3 = pSVar1;
		func_0x026009b8(ppSVar3,pSVar1);
		if ((Wardraft_CargoPlane_PlaneJump_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_CargoPlane_PlaneJump._SignAlpha_k__BackingField = 0.0;
		return;
	}

	private void Update()
	{
		int iVar1;
		bool bVar2;
		bool bVar3;
		byte mode;
		Wardraft_CargoPlane_PlaneJump_c *pWVar4;
		UnityEngine_Transform_o *__this_00;
		Il2CppObject *pIVar5;
		System_String_o *pSVar6;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		MethodInfo *method_01;
		UnityEngine_Vector3_StaticFields *pUVar7;
		Wardraft_CargoPlane_PlaneParty_o *__this_01;
		UnityEngine_Object_o *pUVar8;
		GorillaLocomotion_Player_o *pGVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		float fVar13;
		UnityEngine_Vector3_o UVar14;
		float fStack_60;
		float fStack_5c;
		float fStack_58;

		Wardraft_CargoPlane_PlaneJump.UpdateSign(this,method);
		pWVar4 = Wardraft_CargoPlane_PlaneJump_TypeInfo;
		if ((Wardraft_CargoPlane_PlaneJump_TypeInfo._2).cctor_finished == 0) {
			pWVar4 = func_0x02600b6c();
		}
		bVar2 = Wardraft_CargoPlane_PlaneJump.get_Open(pWVar4);
		pUVar8 = this.endWall;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar3 = UnityEngine_Object.op_Inequality(pUVar8,null);
		if (bVar3) {
			if (this.endWall == null) goto LAB_02ccb42c;
			bVar3 = UnityEngine_Collider.get_enabled(this.endWall);
			if (bVar2 == bVar3) {
				if (this.endWall == null) goto LAB_02ccb42c;
				UnityEngine_Collider.set_enabled(this.endWall,(bool)(~bVar2 & 1));
			}
		}
		pGVar9 = GorillaLocomotion_Player._instance;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		method_01 = 0x0;
		bVar3 = UnityEngine_Object.op_Equality(pGVar9,null);
		if (bVar3) {
		Wardraft_CargoPlane_PlaneJump__Disarm:
			if (this.armed != false) {
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				UnityEngine_Debug.Log("[Plane] Jump check off (trip / loading).");
			}
			this.armed = false;
			if ((Wardraft_CargoPlane_PlaneJump_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_CargoPlane_PlaneJump_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_CargoPlane_PlaneJump._Armed_k__BackingField = false;
			this.insideSince = -1.0;
			this.pastSince = -1.0;
			this.loggedIgnored = false;
			return;
		}
		if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = Wardraft_CargoPlane_Destinations.get_InPlane();
		if (!bVar3) goto Wardraft_CargoPlane_PlaneJump__Disarm;
		if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = Wardraft_CargoPlane_PlaneFlow.get_Jumping();
		if (bVar3) goto Wardraft_CargoPlane_PlaneJump__Disarm;
		pWVar4 = Wardraft_CargoPlane_PlaneJump_TypeInfo;
		if ((Wardraft_CargoPlane_PlaneJump_TypeInfo._2).cctor_finished == 0) {
			pWVar4 = func_0x02600b6c();
		}
		bVar3 = Wardraft_CargoPlane_PlaneJump.get_LocalSettled(pWVar4);
		if (!bVar3) goto Wardraft_CargoPlane_PlaneJump__Disarm;
		if (((pGVar9 == null) || (pGVar9.headCollider == null)) || (__this_00 = UnityEngine_Component.get_transform(pGVar9.headCollider), __this_00 == null)) {
		LAB_02ccb42c:
			ThrowNullReferenceException();
		}
		UVar14 = UnityEngine_Transform.get_position(__this_00);
		fVar10 = UVar14.y;
		if (this.jumpZ <= UVar14.z) {
			bVar3 = fVar10 < this.jumpY;
			if (this.armed == false) {
				if (fVar10 < this.jumpY) goto LAB_02ccb1b0;
				this.pastSince = -1.0;
				if (this.insideSince < 0.0) {
					fVar10 = UnityEngine_Time.get_unscaledTime();
					this.insideSince = fVar10;
				}
				fVar10 = UnityEngine_Time.get_unscaledTime();
				if (fVar10 - this.insideSince < 0.25) {
					return;
				}
				this.armed = true;
				if ((Wardraft_CargoPlane_PlaneJump_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_CargoPlane_PlaneJump_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar4 = Wardraft_CargoPlane_PlaneJump_TypeInfo;
				Wardraft_CargoPlane_PlaneJump._Armed_k__BackingField = true;
				if ((pWVar4._2).cctor_finished == 0) {
					func_0x02600b6c();
					pWVar4 = Wardraft_CargoPlane_PlaneJump_TypeInfo;
				}
				iVar1 = pWVar4.static_fields._Arms_k__BackingField;
				if ((pWVar4._2).cctor_finished == 0) {
					func_0x02600b6c();
					pWVar4 = Wardraft_CargoPlane_PlaneJump_TypeInfo;
				}
				bVar3 = false;
				pWVar4.static_fields._Arms_k__BackingField = iVar1 + 1;
			}
		}
		else {
			if (this.armed == false) {
		LAB_02ccb1b0:
				this.insideSince = -1.0;
				if (bVar2) {
					if ((Wardraft_CargoPlane_PlaneJump_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if ((Wardraft_CargoPlane_PlaneJump_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					iVar1 = Wardraft_CargoPlane_PlaneJump. _IgnoredUnplaced_k__BackingField;
					if ((Wardraft_CargoPlane_PlaneJump_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_CargoPlane_PlaneJump._IgnoredUnplaced_k__BackingField = iVar1 + 1;
					if (this.loggedIgnored == false) {
						this.loggedIgnored = true;
						fStack_60 = UVar14.x;
						fStack_5c = fVar10;
						fStack_58 = UVar14.z;
						pIVar5 = func_0x02600b74(UnityEngine_Vector3_TypeInfo,&fStack_60);
						method_01 = 0x0;
						pSVar6 = System_String.Format("[Plane] Jump ignored: not placed in the plane yet (head {0}, ramp open).",pIVar5);
						if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Debug_TypeInfo);
						}
						UnityEngine_Debug.LogWarning(pSVar6);
					}
				}
				fVar11 = this.pastSince;
				fVar10 = UnityEngine_Time.get_unscaledTime();
				if (fVar11 < 0.0) {
					this.pastSince = fVar10;
					return;
				}
				if (fVar10 - this.pastSince <= 1.0) {
					return;
				}
				Wardraft_CargoPlane_PlaneJump.RescueIntoCabin(this,pGVar9,UVar14,method_01);
				return;
			}
			bVar3 = true;
		}
		if ((bVar2 & bVar3) == 0) {
			return;
		}
		if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		__this_01 = Wardraft_CargoPlane_PlaneParty._Main_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar2 = UnityEngine_Object.op_Inequality(__this_01,null);
		if (bVar2) {
			if (__this_01 == null) goto LAB_02ccb770;
			mode = Wardraft_CargoPlane_PlaneParty.get_Mode(__this_01,method_00);
		}
		else {
			mode = 0;
		}
		pIVar5 =  func_0x02600b74(Wardraft_CargoPlane_PartyMode_TypeInfo,&stack0xffffffffffffffdc);
		pSVar6 = System_String.Format("[Plane] Jumped out ({0}).",pIVar5);
		if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Debug_TypeInfo);
		}
		UnityEngine_Debug.Log(pSVar6);
		pGVar9 = GorillaLocomotion_Player._instance;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Inequality(pGVar9,null);
		pUVar8 = 0x0;
		if (bVar2) {
			if (pGVar9 == null) goto LAB_02ccb770;
			pUVar8 =  UnityEngine_Component.GetComponent<object>(pGVar9, Method_UnityEngine_Component_GetComponent<Rigidbody>__);
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Inequality(pUVar8,null);
		if (bVar2) {
			if (pUVar8 == null) {
		LAB_02ccb770:
				ThrowNullReferenceException();
			}
			bVar2 = UnityEngine_Rigidbody.get_isKinematic(pUVar8);
			if (!bVar2) {
				UVar14 = UnityEngine_Rigidbody.get_velocity(pUVar8);
				fVar12 = UVar14.z;
				fVar11 = UVar14.y;
				fVar10 = UVar14.x;
				goto LAB_02ccb6ac;
			}
		}
		pUVar7 = UnityEngine_Vector3_TypeInfo.static_fields;
		fVar10 = (pUVar7.zeroVector).x;
		fVar11 = (pUVar7.zeroVector).y;
		fVar12 = (pUVar7.zeroVector).z;
		LAB_02ccb6ac:
		fVar13 = fVar12 * fVar12 + fVar10 * fVar10 + fVar11 * fVar11;
		if (64.0 < fVar13) {
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar13 = SQRT(fVar13);
			fVar10 = (fVar10 / fVar13) * 8.0;
			fVar11 = (fVar11 / fVar13) * 8.0;
			fVar12 = (fVar12 / fVar13) * 8.0;
		}
		if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		UVar14.y = fVar11;
		UVar14.x = fVar10;
		UVar14.z = fVar12;
		Wardraft_CargoPlane_PlaneFlow.Jump(mode,UVar14);
		return;
	}

	private void Jump()
	{
		bool bVar1;
		byte mode;
		Il2CppObject *arg0;
		System_String_o *message;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *method_00;
		UnityEngine_Vector3_StaticFields *pUVar2;
		Wardraft_CargoPlane_PlaneParty_o *__this_00;
		UnityEngine_Object_o *x;
		GorillaLocomotion_Player_o *x_00;
		float fVar3;
		float fVar4;
		float fVar5;
		float fVar6;
		UnityEngine_Vector3_o UVar7;
		byte abStack_24 [4];

		if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_PlaneParty_TypeInfo,method);
			method = extraout_x1_00;
		}
		if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_PlaneParty_TypeInfo,method);
			method = extraout_x1_02;
		}
		__this_00 = Wardraft_CargoPlane_PlaneParty._Main_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(__this_00,null);
		if (bVar1) {
			if (__this_00 == null) goto LAB_02ccb770;
			mode = Wardraft_CargoPlane_PlaneParty.get_Mode(__this_00,method_00);
		}
		else {
			mode = 0;
		}
		abStack_24[0] = mode;
		arg0 = func_0x02600b74(Wardraft_CargoPlane_PartyMode_TypeInfo,abStack_24);
		message = System_String.Format("[Plane] Jumped out ({0}).",arg0);
		if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Debug_TypeInfo);
		}
		UnityEngine_Debug.Log(message);
		x_00 = GorillaLocomotion_Player._instance;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(x_00,null);
		x = 0x0;
		if (bVar1) {
			if (x_00 == null) goto LAB_02ccb770;
			x =  UnityEngine_Component.GetComponent<object>(x_00, Method_UnityEngine_Component_GetComponent<Rigidbody>__);
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar1) {
			if (x == null) {
		LAB_02ccb770:
				ThrowNullReferenceException();
			}
			bVar1 = UnityEngine_Rigidbody.get_isKinematic(x);
			if (!bVar1) {
				UVar7 = UnityEngine_Rigidbody.get_velocity(x);
				fVar5 = UVar7.z;
				fVar4 = UVar7.y;
				fVar3 = UVar7.x;
				goto LAB_02ccb6ac;
			}
		}
		pUVar2 = UnityEngine_Vector3_TypeInfo.static_fields;
		fVar3 = (pUVar2.zeroVector).x;
		fVar4 = (pUVar2.zeroVector).y;
		fVar5 = (pUVar2.zeroVector).z;
		LAB_02ccb6ac:
		fVar6 = fVar5 * fVar5 + fVar3 * fVar3 + fVar4 * fVar4;
		if (64.0 < fVar6) {
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar6 = SQRT(fVar6);
			fVar3 = (fVar3 / fVar6) * 8.0;
			fVar4 = (fVar4 / fVar6) * 8.0;
			fVar5 = (fVar5 / fVar6) * 8.0;
		}
		if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		UVar7.y = fVar4;
		UVar7.x = fVar3;
		UVar7.z = fVar5;
		Wardraft_CargoPlane_PlaneFlow.Jump(mode,UVar7);
		return;
	}

	public void .ctor()
	{
		this.rampHingeZ = -4.0;
		this.insideSince = -1.0;
		this.jumpZ = -7.9;
		this.jumpY = -2.2;
		this.pastSince = -1.0;
		this.targetSign = "";
		func_0x026009b8();
		this.shownSign = "";
		func_0x026009b8();
		this.signInSeconds = 0.3;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}

	private static void .cctor()
	{
		int iVar1;
		Wardraft_CargoPlane_PlaneJump_StaticFields *pWVar2;
		System_String_o **ppSVar3;

		iVar1 = UnityEngine_Shader.PropertyToID("_PlaneAlarm");
		pWVar2 = Wardraft_CargoPlane_PlaneJump_TypeInfo.static_fields;
		pWVar2.AlarmId = iVar1;
		ppSVar3 = &pWVar2._SignText_k__BackingField;
		*ppSVar3 = "";
		func_0x026009b8(ppSVar3);
		Wardraft_CargoPlane_PlaneJump._SignShown_k__BackingField = "";
		func_0x026009b8();
		iVar1 = UnityEngine_Shader.PropertyToID("_FaceColor");
		Wardraft_CargoPlane_PlaneJump.FaceColorId = iVar1;
		iVar1 = UnityEngine_Shader.PropertyToID("_OutlineColor");
		Wardraft_CargoPlane_PlaneJump.OutlineColorId = iVar1;
		iVar1 = UnityEngine_Shader.PropertyToID("_UnderlayColor");
		Wardraft_CargoPlane_PlaneJump.UnderlayColorId = iVar1;
		return;
	}
}

