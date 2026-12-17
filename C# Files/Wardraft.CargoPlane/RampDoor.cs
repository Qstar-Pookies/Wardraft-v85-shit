// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
private static class RampDoor.Transport // TypeDefIndex: 320
{
	// Methods

	public static int MasterActorOrZero()
	{
		int iVar1;
		undefined8 *puVar2;
		long lVar3;
		ulong uVar4;
		int *piVar5;
		Wardraft_CargoPlane_IPlaneTransport_o *pWVar6;

		pWVar6 = Wardraft_CargoPlane_PlaneEvents.Transport;
		if (pWVar6 == null) {
			return 0;
		}
		lVar3 = *(long *)pWVar6;
		uVar4 = (ulong)*(ushort *)(lVar3 + 0x12e);
		if (uVar4 != 0) {
			piVar5 = (int *)(*(long *)(lVar3 + 0xb0) + 8);
			do {
				if (*(Wardraft_CargoPlane_IPlaneTransport_c **)(piVar5 + -2) == Wardraft_CargoPlane_IPlaneTransport_TypeInfo) {
					puVar2 = (undefined8 *)(lVar3 + (long)(*piVar5 + 2) * 0x10 + 0x138);
					goto LAB_02cd6630;
				}
				uVar4 = uVar4 - 1;
				piVar5 = piVar5 + 4;
			} while (uVar4 != 0);
		}
		puVar2 = (undefined8 *)func_0x025e35b8(pWVar6,Wardraft_CargoPlane_IPlaneTransport_TypeInfo,2);
		LAB_02cd6630:
		iVar1 = (*(code *)*puVar2)(pWVar6,puVar2[1]);
		return iVar1;
	}
}

// Namespace: Wardraft.CargoPlane
public class RampDoor : MonoBehaviour, IMovingSurfaceDriver // TypeDefIndex: 321
{
	// Fields
	[CompilerGenerated]
	private static RampDoor <Main>k__BackingField; // 0x0
	[Header("Parts")]
	public PlaneButton button; // 0x20
	public Transform ramp; // 0x28
	public Transform upperDoor; // 0x30
	public Transform beaconSpin; // 0x38
	public Renderer[] beaconGlow; // 0x40
	[Header("Motion")]
	public float openSeconds; // 0x48
	[Header("Motion")]
	public float closeSeconds; // 0x4C
	[Tooltip("Ramp angle about its hinge (deg): + = up (shut), - = down (open).")]
	public float rampClosedAngle; // 0x50
	[Tooltip("Ramp angle about its hinge (deg): + = up (shut), - = down (open).")]
	public float rampOpenAngle; // 0x54
	[Tooltip("Upper door angle about its hinge (deg) when open (lies under the roof).")]
	public float doorOpenAngle; // 0x58
	public float beaconDegreesPerSecond; // 0x5C
	[Header("Sounds")]
	public AudioClip hydraulicLoop; // 0x60
	[Header("Sounds")]
	public AudioClip buzzerLoop; // 0x68
	[Tooltip("(2026-11-14 part 3) the heavy solid mechanical clunks at the start / stop (null = the map doors' sounds).")]
	public AudioClip clunkStart; // 0x70
	[Tooltip("(2026-11-14 part 3) the heavy solid mechanical clunks at the start / stop (null = the map doors' sounds).")]
	public AudioClip clunkStop; // 0x78
	[Range(0, 1)]
	public float clunkVolume; // 0x80
	private SoundSet startSet; // 0x88
	private SoundSet stopSet; // 0x90
	[Range(0, 1)]
	public float hydraulicVolume; // 0x98
	[Range(0, 1)]
	public float buzzerVolume; // 0x9C
	private bool open; // 0xA0
	private int startMs; // 0xA4
	private float openness; // 0xA8
	private float lastApplied; // 0xAC
	private bool wasMoving; // 0xB0
	private AudioSource hydraulic; // 0xB8
	private AudioSource buzzer; // 0xC0
	private MovingSurface rampSurface; // 0xC8
	private Vector3 rampLocalPos; // 0xD0
	private double smoothMs; // 0xE0
	private int smoothFrame; // 0xE8
	private bool smoothInit; // 0xEC
	private static readonly int RampOpenId; // 0x8
	private bool confirmed; // 0xED
	private float nextRequest; // 0xF0
	[CompilerGenerated]
	private int <RecordRequests>k__BackingField; // 0xF4
	[CompilerGenerated]
	private int <RecordsReceived>k__BackingField; // 0xF8
	[CompilerGenerated]
	private int <IgnoredWhileMoving>k__BackingField; // 0xFC
	[CompilerGenerated]
	private float <LastIgnoredAt>k__BackingField; // 0x100
	private const int Settled = -536870912;
	private bool awaitingRecord; // 0x104
	private float swapAt; // 0x108

	// Properties
	public static RampDoor Main { get; set; }
	public static float Openness { get; }
	public bool IsOpen { get; }
	public bool Moving { get; }
	public bool Confirmed { get; }
	public bool NetworkOpen { get; }
	public int RecordRequests { get; set; }
	public int RecordsReceived { get; set; }
	public int IgnoredWhileMoving { get; set; }
	public float LastIgnoredAt { get; set; }

	// Methods

	[CompilerGenerated]
	public static RampDoor get_Main()
	{
		if ((Wardraft_CargoPlane_RampDoor_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_CargoPlane_RampDoor._Main_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Main(RampDoor value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_CargoPlane_RampDoor_StaticFields *pWVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_CargoPlane_RampDoor_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_RampDoor_TypeInfo,method);
		}
		Wardraft_CargoPlane_RampDoor._Main_k__BackingField = value;
		pWVar4 = Wardraft_CargoPlane_RampDoor_TypeInfo.static_fields;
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

	public static float get_Openness()
	{
		bool bVar1;
		Wardraft_CargoPlane_RampDoor_o *pWVar2;
		float fVar3;

		if ((Wardraft_CargoPlane_RampDoor_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_CargoPlane_RampDoor_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar2 = Wardraft_CargoPlane_RampDoor._Main_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar2,null);
		fVar3 = 0.0;
		if (bVar1) {
			if ((Wardraft_CargoPlane_RampDoor_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_CargoPlane_RampDoor_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar2 = Wardraft_CargoPlane_RampDoor._Main_k__BackingField;
			fVar3 = pWVar2.openness;
		}
		return fVar3;
	}

	public bool get_IsOpen()
	{
		return this.open;
	}

	public bool get_Moving()
	{
		long lVar1;
		int iVar2;
		float fVar3;
		float fVar4;

		iVar2 = Wardraft_CargoPlane_PlaneEvents.get_NowMs();
		lVar1 = 0x4c;
		if (this.open != false) {
			lVar1 = 0x48;
		}
		fVar3 = *(float *)((long)&this.klass + lVar1);
		if (fVar3 <= 0.5) {
			fVar3 = 0.5;
		}
		fVar4 = (float)(iVar2 - this.startMs) / (fVar3 * 1000.0);
		fVar3 = fVar4;
		if (1.0 < fVar4) {
			fVar3 = 1.0;
		}
		if (fVar4 < 0.0) {
			fVar3 = 0.0;
		}
		return fVar3 < 1.0;
	}

	public bool get_Confirmed()
	{
		bool bVar1;

		bVar1 = Wardraft_CargoPlane_PlaneEvents.get_IsMaster();
		if (bVar1) {
			bVar1 = true;
		}
		else {
			bVar1 = this.confirmed != false;
		}
		return bVar1;
	}

	public bool get_NetworkOpen()
	{
		bool bVar1;
		MethodInfo *method_00;

		bVar1 = Wardraft_CargoPlane_PlaneEvents.get_IsMaster();
		if (((bVar1) || (bVar1 = false, this.confirmed != false)) && (bVar1 = false, this.open != false)) {
			bVar1 = Wardraft_CargoPlane_RampDoor.get_Moving(this,method_00);
			bVar1 = !bVar1;
		}
		return bVar1;
	}

	[CompilerGenerated]
	public int get_RecordRequests()
	{
		return this._RecordRequests_k__BackingField;
	}

	[CompilerGenerated]
	private void set_RecordRequests(int value)
	{
		this._RecordRequests_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public int get_RecordsReceived()
	{
		return this._RecordsReceived_k__BackingField;
	}

	[CompilerGenerated]
	private void set_RecordsReceived(int value)
	{
		this._RecordsReceived_k__BackingField = value;
		return;
	}

	private void OnEnable()
	{
		int iVar1;
		System_String_o *pSVar2;
		bool bVar3;
		bool bVar4;
		System_Action_o *pSVar5;
		System_Action_T1__T2__T3__o *__this_00;
		System_Action_int__o *__this_01;
		UnityEngine_AudioSource_o *pUVar6;
		Wardraft_CargoPlane_RampDoor_o *pWVar7;
		UnityEngine_GameObject_o *pUVar8;
		UnityEngine_Rigidbody_o *__this_02;
		Wardraft_Player_MovingSurface_o *pWVar9;
		Wardraft_Player_IMovingSurfaceDriver_o **ppWVar10;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		Wardraft_CargoPlane_RampDoor_o *at;
		MethodInfo *in_x4;
		Wardraft_CargoPlane_PlaneButton_o *pWVar11;
		Wardraft_Player_MovingSurface_o **ppWVar12;
		UnityEngine_Object_o *pUVar13;
		UnityEngine_Transform_o *pUVar14;
		UnityEngine_Vector3_o UVar15;
		UnityEngine_Vector3_o euler;
		UnityEngine_Quaternion_o UVar16;

		if ((Wardraft_CargoPlane_RampDoor_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_RampDoor_TypeInfo,method);
			method = extraout_x1_00;
		}
		if ((Wardraft_CargoPlane_RampDoor_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_RampDoor_TypeInfo,method);
		}
		Wardraft_CargoPlane_RampDoor._Main_k__BackingField = this;
		func_0x026009b8(Wardraft_CargoPlane_RampDoor_TypeInfo.static_fields,this);
		pWVar11 = this.button;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Inequality(pWVar11,null);
		if (bVar3) {
			pWVar11 = this.button;
			pSVar5 = func_0x02600c80(System_Action_TypeInfo);
			System_Action.ctor(pSVar5,this, (longlong)Method_Wardraft_CargoPlane_RampDoor_OnPressed__);
			if (pWVar11 == null) goto LAB_02cd5b04;
			Wardraft_CargoPlane_PlaneButton.add_Pressed(pWVar11,pSVar5);
		}
		__this_00 =  func_0x02600c80(System_Action<int,_PlaneEventCode,_byte[]>_TypeInfo);
		System_Action<int,_ByteEnum,_object>.ctor(__this_00,this, (longlong)Method_Wardraft_CargoPlane_RampDoor_OnReceived__,null);
		Wardraft_CargoPlane_PlaneEvents.add_Received(__this_00);
		__this_01 = func_0x02600c80(System_Action<int>_TypeInfo);
		System_Action<int>.ctor(__this_01,this, (longlong)Method_Wardraft_CargoPlane_RampDoor_OnPlayerJoined__, 0x0);
		Wardraft_CargoPlane_PlaneEvents.add_PlayerJoined(__this_01);
		pSVar5 = func_0x02600c80(System_Action_TypeInfo);
		System_Action.ctor(pSVar5,this, (longlong)Method_Wardraft_CargoPlane_RampDoor_OnNewSession__);
		Wardraft_CargoPlane_PlaneEvents.add_NewSession(pSVar5);
		this.open = false;
		this.startMs = -0x40000000;
		this.confirmed = false;
		bVar4 = Wardraft_CargoPlane_PlaneEvents.get_Online();
		bVar3 = false;
		if (bVar4) {
			bVar3 = Wardraft_CargoPlane_PlaneEvents.get_IsMaster();
			bVar3 = (bool)(~bVar3 & 1);
		}
		pUVar13 = this.hydraulic;
		this.awaitingRecord = bVar3;
		this.nextRequest = 0.0;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Equality(pUVar13,null);
		if (bVar3) {
			pUVar14 = this.ramp;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = UnityEngine_Object.op_Inequality(pUVar14,null);
			pSVar2 = "HydraulicLoop";
			pWVar7 = (ulong)bVar3;
			if (bVar3) {
				at = this.ramp;
			}
			else {
				pWVar7 =  UnityEngine_Component.get_transform(this);
				at = pWVar7;
			}
			pUVar6 = Wardraft_CargoPlane_RampDoor.MakeLoop(pWVar7,pSVar2,at,this.hydraulicLoop,30.0,in_x4);
			this.hydraulic = pUVar6;
			func_0x026009b8(&this.hydraulic,pUVar6);
		}
		pUVar13 = this.buzzer;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Equality(pUVar13,null);
		if (bVar3) {
			pUVar14 = this.beaconSpin;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = UnityEngine_Object.op_Inequality(pUVar14,null);
			pSVar2 = "BuzzerLoop";
			if (bVar3) {
				if (this.beaconSpin == null) goto LAB_02cd5b04;
				pWVar7 =  UnityEngine_Transform.get_parent(this.beaconSpin);
			}
			else {
				pWVar7 =  UnityEngine_Component.get_transform(this);
			}
			pUVar6 = Wardraft_CargoPlane_RampDoor.MakeLoop(pWVar7,pSVar2,pWVar7,this.buzzerLoop,26.0, in_x4);
			this.buzzer = pUVar6;
			func_0x026009b8(&this.buzzer,pUVar6);
		}
		pUVar14 = this.ramp;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Inequality(pUVar14,null);
		if (bVar3) {
			if (this.ramp == null) {
		LAB_02cd5b04:
				ThrowNullReferenceException();
			}
			UVar15 = UnityEngine_Transform.get_localPosition(this.ramp);
			pUVar14 = this.ramp;
			(this.rampLocalPos).x = UVar15.x;
			(this.rampLocalPos).y = UVar15.y;
			(this.rampLocalPos).z = UVar15.z;
			if (pUVar14 == null) goto LAB_02cd5b04;
			pUVar13 =  UnityEngine_Component.GetComponent<object>(pUVar14,  Method_UnityEngine_Component_GetComponent<Rigidbody>__);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar3 = UnityEngine_Object.op_Equality(pUVar13,null);
			if (bVar3) {
				if (((this.ramp == null) || (pUVar8 = UnityEngine_Component.get_gameObject(this.ramp), pUVar8 == null)) || (__this_02 =  UnityEngine_GameObject.AddComponent<object>(pUVar8, Method_UnityEngine_GameObject_AddComponent<Rigidbody>__), __this_02 == null)) goto LAB_02cd5b04;
				UnityEngine_Rigidbody.set_isKinematic(__this_02,true);
				UnityEngine_Rigidbody.set_useGravity(__this_02,false);
			}
			if (this.ramp == null) goto LAB_02cd5b04;
			pWVar9 =  UnityEngine_Component.GetComponent<object>(this.ramp,  Method_UnityEngine_Component_GetComponent<MovingSurface>__);
			ppWVar12 = &this.rampSurface;
			*ppWVar12 = pWVar9;
			func_0x026009b8(ppWVar12,pWVar9);
			pWVar9 = *ppWVar12;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = UnityEngine_Object.op_Equality(pWVar9,null);
			if (bVar3) {
				if ((this.ramp == null) || (pUVar8 = UnityEngine_Component.get_gameObject(this.ramp), pUVar8 == null)) goto LAB_02cd5b04;
				pWVar9 =  UnityEngine_GameObject.AddComponent<object>(pUVar8, Method_UnityEngine_GameObject_AddComponent<MovingSurface>__);
				*ppWVar12 = pWVar9;
				func_0x026009b8(ppWVar12,pWVar9);
			}
			if (*ppWVar12 == null) goto LAB_02cd5b04;
			ppWVar10 = &(*ppWVar12)._Driver_k__BackingField;
			*ppWVar10 = this;
			func_0x026009b8(ppWVar10,this);
		}
		this.smoothInit = false;
		this.openness = 0.0;
		if (ABS(0.0 - this.lastApplied) < 1e-05) {
			return;
		}
		this.lastApplied = 0.0;
		pUVar14 = this.ramp;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Inequality(pUVar14,null);
		if (bVar3) {
			pWVar9 = this.rampSurface;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = UnityEngine_Object.op_Equality(pWVar9,null);
			if (bVar3) {
				pUVar14 = this.ramp;
				UVar15.x = (this.rampClosedAngle + (this.rampOpenAngle - this.rampClosedAngle) * 0.0) * 0.017453292;
				UVar15.y = 0.0;
				UVar15.z = 0.0;
				UVar16 = UnityEngine_Quaternion.Internal_FromEulerRad(UVar15);
				if (pUVar14 == null) goto LAB_02cd5ee8;
				UnityEngine_Transform.set_localRotation(pUVar14,UVar16);
			}
		}
		pUVar14 = this.upperDoor;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Inequality(pUVar14,null);
		if (bVar3) {
			pUVar14 = this.upperDoor;
			euler.x = (this.doorOpenAngle * 0.0 + 0.0) * 0.017453292;
			euler.y = 0.0;
			euler.z = 0.0;
			UVar16 = UnityEngine_Quaternion.Internal_FromEulerRad(euler);
			if (pUVar14 == null) {
		LAB_02cd5ee8:
				ThrowNullReferenceException();
			}
			UnityEngine_Transform.set_localRotation(pUVar14,UVar16);
		}
		if ((Wardraft_CargoPlane_RampDoor_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		iVar1 = Wardraft_CargoPlane_RampDoor.RampOpenId;
		if (pcRam0000000005e1a388 == (code *)0x0) {
			pcRam0000000005e1a388 = (code *)func_0x026009d0(&UNK_0117ccb3 /* constant table: int[] {1953066581, 1735279993, 778399337, 1684105299} */);
		}
		(*pcRam0000000005e1a388)(0,iVar1);
		return;
	}

	private void OnDisable()
	{
		int iVar1;
		bool bVar2;
		System_Action_o *pSVar3;
		System_Action_T1__T2__T3__o *__this_00;
		System_Action_int__o *__this_01;
		Wardraft_Player_IMovingSurfaceDriver_o **ppWVar4;
		MethodInfo *extraout_x1;
		Wardraft_CargoPlane_PlaneButton_o *pWVar5;
		Wardraft_Player_MovingSurface_o *x;
		Wardraft_CargoPlane_RampDoor_o *x_00;

		pWVar5 = this.button;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar2 = UnityEngine_Object.op_Inequality(pWVar5,null);
		if (bVar2) {
			pWVar5 = this.button;
			pSVar3 = func_0x02600c80(System_Action_TypeInfo);
			System_Action.ctor(pSVar3,this, (longlong)Method_Wardraft_CargoPlane_RampDoor_OnPressed__);
			if (pWVar5 == null) goto LAB_02cd61ec;
			Wardraft_CargoPlane_PlaneButton.remove_Pressed(pWVar5,pSVar3);
		}
		__this_00 =  func_0x02600c80(System_Action<int,_PlaneEventCode,_byte[]>_TypeInfo);
		System_Action<int,_ByteEnum,_object>.ctor(__this_00,this, (longlong)Method_Wardraft_CargoPlane_RampDoor_OnReceived__,null);
		Wardraft_CargoPlane_PlaneEvents.remove_Received(__this_00);
		__this_01 = func_0x02600c80(System_Action<int>_TypeInfo);
		System_Action<int>.ctor(__this_01,this, (longlong)Method_Wardraft_CargoPlane_RampDoor_OnPlayerJoined__, 0x0);
		Wardraft_CargoPlane_PlaneEvents.remove_PlayerJoined(__this_01);
		pSVar3 = func_0x02600c80(System_Action_TypeInfo);
		System_Action.ctor(pSVar3,this, (longlong)Method_Wardraft_CargoPlane_RampDoor_OnNewSession__);
		Wardraft_CargoPlane_PlaneEvents.remove_NewSession(pSVar3);
		x = this.rampSurface;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar2) {
			if (this.rampSurface == null) {
		LAB_02cd61ec:
				ThrowNullReferenceException();
			}
			ppWVar4 = &this.rampSurface._Driver_k__BackingField;
			if (*ppWVar4 == this) {
				*ppWVar4 = 0x0;
				func_0x026009b8(ppWVar4,0);
			}
		}
		if ((Wardraft_CargoPlane_RampDoor_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_CargoPlane_RampDoor_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		x_00 = Wardraft_CargoPlane_RampDoor._Main_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar2 = UnityEngine_Object.op_Equality(x_00,this);
		if (bVar2) {
			if ((Wardraft_CargoPlane_RampDoor_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_CargoPlane_RampDoor_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_CargoPlane_RampDoor._Main_k__BackingField = 0x0;
			func_0x026009b8(Wardraft_CargoPlane_RampDoor_TypeInfo.static_fields,0);
		}
		if ((Wardraft_CargoPlane_RampDoor_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		iVar1 = Wardraft_CargoPlane_RampDoor.RampOpenId;
		if (pcRam0000000005e1a388 == (code *)0x0) {
			pcRam0000000005e1a388 = (code *)func_0x026009d0(&UNK_0117ccb3 /* constant table: int[] {1953066581, 1735279993, 778399337, 1684105299} */);
		}
		(*pcRam0000000005e1a388)(0,iVar1);
		return;
	}

	private AudioSource MakeLoop(string name, Transform at, AudioClip clip, float maxDistance)
	{
		UnityEngine_GameObject_o *__this_00;
		UnityEngine_Transform_o *__this_01;
		UnityEngine_AudioSource_o *__this_02;

		__this_00 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
		UnityEngine_GameObject.ctor(__this_00,name);
		if ((__this_00 != null) && (__this_01 = UnityEngine_GameObject.get_transform(__this_00), __this_01 != null)) {
			UnityEngine_Transform.SetParent(__this_01,at,false);
			__this_02 =  UnityEngine_GameObject.AddComponent<object>(__this_00,  Method_UnityEngine_GameObject_AddComponent<AudioSource>__);
			if (__this_02 != null) {
				UnityEngine_AudioSource.set_playOnAwake(__this_02,false);
				UnityEngine_AudioSource.set_loop(__this_02,true);
				UnityEngine_AudioSource.set_clip(__this_02,clip);
				UnityEngine_AudioSource.set_spatialBlend(__this_02,1.0);
				UnityEngine_AudioSource.set_dopplerLevel(__this_02,0.0);
				UnityEngine_AudioSource.set_spread(__this_02,40.0);
				UnityEngine_AudioSource.set_rolloffMode(__this_02,1);
				UnityEngine_AudioSource.set_minDistance(__this_02,2.0);
				UnityEngine_AudioSource.set_maxDistance(__this_02,maxDistance);
				UnityEngine_AudioSource.set_volume(__this_02,0.0);
				if ((Wardraft_Audio_AudioMix_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Audio_AudioMix.Route(__this_02,5);
				return __this_02;
			}
		}
		ThrowNullReferenceException();
	}

	private float Seconds(bool opening)
	{
		long lVar1;
		float fVar2;

		lVar1 = 0x48;
		if (!opening) {
			lVar1 = 0x4c;
		}
		fVar2 = *(float *)((long)&this.klass + lVar1);
		if (fVar2 <= 0.5) {
			fVar2 = 0.5;
		}
		return fVar2;
	}

	private float Progress(int nowMs)
	{
		long lVar1;
		float fVar2;
		float fVar3;

		lVar1 = 0x4c;
		if (this.open != false) {
			lVar1 = 0x48;
		}
		fVar2 = *(float *)((long)&this.klass + lVar1);
		if (fVar2 <= 0.5) {
			fVar2 = 0.5;
		}
		fVar3 = (float)(nowMs - this.startMs) / (fVar2 * 1000.0);
		fVar2 = fVar3;
		if (1.0 < fVar3) {
			fVar2 = 1.0;
		}
		if (fVar3 < 0.0) {
			fVar2 = 0.0;
		}
		return fVar2;
	}

	private void OnPressed()
	{
		System_String_o **ppSVar1;
		bool bVar2;
		int iVar3;
		uint ms;
		System_String_array *values;
		System_String_o *pSVar4;
		undefined8 *puVar5;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		undefined8 extraout_x1_02;
		undefined8 extraout_x1_03;
		MethodInfo *pMVar6;
		MethodInfo *in_x3;
		long lVar7;
		ulong uVar8;
		int *piVar9;
		UnityEngine_ILogger_o *pUVar10;
		Wardraft_CargoPlane_IPlaneTransport_o *pWVar11;
		undefined8 uVar12;
		float fVar13;

		bVar2 = Wardraft_CargoPlane_RampDoor.get_Moving(this,method);
		pSVar4 = "button";
		if (bVar2) {
			this._IgnoredWhileMoving_k__BackingField = this._IgnoredWhileMoving_k__BackingField + 1;
			fVar13 = UnityEngine_Time.get_unscaledTime();
			this._LastIgnoredAt_k__BackingField = fVar13;
			values = func_0x02600adc(string___TypeInfo,5);
			if ((int)values.Length != 0) {
				values[0] = "[Plane] Ramp ";
				func_0x026009b8(values.m_Items);
				if (1 < (uint)values.Length) {
					values[1] = pSVar4;
					func_0x026009b8(values.m_Items + 1,pSVar4);
					if (2 < (uint)values.Length) {
						values[2] = " ignored: the ramp is ";
						func_0x026009b8(values.m_Items + 2);
						ppSVar1 = &"closing";
						if (this.open != false) {
							ppSVar1 = &"opening";
						}
						if (3 < (uint)values.Length) {
							values[3] = *ppSVar1;
							func_0x026009b8(values.m_Items + 3);
							if (4 < (uint)values.Length) {
								values[4] = " (wait until it stops).";
								func_0x026009b8();
								pSVar4 = System_String.Concat(values);
								if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c(UnityEngine_Debug_TypeInfo);
								}
								goto UnityEngine_Debug__Log;
							}
						}
					}
				}
			}
			ThrowIndexOutOfRangeException();
		}
		bVar2 = Wardraft_CargoPlane_PlaneEvents.get_IsMaster();
		if (!bVar2) {
			iVar3 = Wardraft_CargoPlane_RampDoor_Transport.MasterActorOrZero((ulong)bVar2);
			pMVar6 = 0xbe;
			bVar2 = Wardraft_CargoPlane_PlaneEvents.get_Online(pMVar6);
			pMVar6 = Method_System_Array_Empty<byte>__;
			if (!bVar2) {
				return;
			}
			pWVar11 = Wardraft_CargoPlane_PlaneEvents.Transport;
			lVar7 = *(long *)(Method_System_Array_Empty<byte>__ + 0x38);
			if (lVar7 == 0) {
				func_0x025e3510(Method_System_Array_Empty<byte>__);
				lVar7 = *(long *)(pMVar6 + 0x38);
			}
			lVar7 = *(long *)(lVar7 + 0x10);
			if ((*(byte *)(lVar7 + 0x135) & 1) == 0) {
				lVar7 = func_0x025e34b4();
			}
			if (*(int *)(lVar7 + 0xe0) == 0) {
				func_0x02600b6c();
			}
			lVar7 = *(long *)(*(long *)(pMVar6 + 0x38) + 0x10);
			if ((*(byte *)(lVar7 + 0x135) & 1) == 0) {
				lVar7 = func_0x025e34b4();
			}
			uVar12 = **(undefined8 **)(lVar7 + 0xb8);
			lVar7 = *(long *)pWVar11;
			uVar8 = (ulong)*(ushort *)(lVar7 + 0x12e);
			if (uVar8 != 0) {
				piVar9 = (int *)(*(long *)(lVar7 + 0xb0) + 8);
				do {
					if (*(Wardraft_CargoPlane_IPlaneTransport_c **)(piVar9 + -2) == Wardraft_CargoPlane_IPlaneTransport_TypeInfo) {
						puVar5 = (undefined8 *)(lVar7 + (long)(*piVar9 + 4) * 0x10 + 0x138);
						goto LAB_02cbd2d8;
					}
					uVar8 = uVar8 - 1;
					piVar9 = piVar9 + 4;
				} while (uVar8 != 0);
			}
			puVar5 = (undefined8 *)func_0x025e35b8(pWVar11,Wardraft_CargoPlane_IPlaneTransport_TypeInfo,4);
		LAB_02cbd2d8:
			(*(code *)*puVar5)(pWVar11,0xbe,uVar12,iVar3,puVar5[1]);
			return;
		}
		pMVar6 = extraout_x1_00;
		bVar2 = Wardraft_CargoPlane_RampDoor.get_Moving(this,pMVar6);
		if (bVar2) {
			return;
		}
		bVar2 = this.open;
		ms = Wardraft_CargoPlane_PlaneEvents.get_NowMs();
		pMVar6 = (ulong)ms;
		Wardraft_CargoPlane_RampDoor.SetState(this,bVar2 == false,ms,in_x3);
		Wardraft_CargoPlane_RampDoor.Broadcast(this,0,pMVar6);
		ppSVar1 = &"CLOSING";
		if (this.open != false) {
			ppSVar1 = &"OPENING";
		}
		pSVar4 = System_String.Concat("[Plane] Ramp ",*ppSVar1);
		if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Debug_TypeInfo);
		}
		UnityEngine_Debug__Log:
		uVar12 = 0;
		if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			uVar12 = extraout_x1_03;
		}
		if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pUVar10 = UnityEngine_Debug.s_Logger;
		lVar7 = *(long *)pUVar10;
		uVar8 = (ulong)*(ushort *)(lVar7 + 0x12e);
		if (uVar8 != 0) {
			piVar9 = (int *)(*(long *)(lVar7 + 0xb0) + 8);
			do {
				if (*(UnityEngine_ILogger_c **)(piVar9 + -2) == UnityEngine_ILogger_TypeInfo) {
					puVar5 = (undefined8 *)(lVar7 + (long)(*piVar9 + 3) * 0x10 + 0x138);
					goto LAB_05438b74;
				}
				uVar8 = uVar8 - 1;
				piVar9 = piVar9 + 4;
			} while (uVar8 != 0);
		}
		puVar5 = (undefined8 *)func_0x025e35b8(pUVar10,UnityEngine_ILogger_TypeInfo,3);
		LAB_05438b74:
		(*(code *)*puVar5)(pUVar10,3,pSVar4,puVar5[1]);
		return;
	}

	public static void RequestSet(bool wantOpen)
	{
		System_String_o **ppSVar1;
		bool bVar2;
		int iVar3;
		uint ms;
		Wardraft_CargoPlane_PlaneParty_c *pWVar4;
		MethodInfo *pMVar5;
		System_String_array *values;
		System_String_o *pSVar6;
		undefined8 *puVar7;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *extraout_x1_05;
		MethodInfo *extraout_x1_06;
		undefined8 uVar8;
		undefined8 extraout_x1_07;
		undefined8 extraout_x1_08;
		MethodInfo *pMVar9;
		MethodInfo *in_x3;
		long lVar10;
		ulong uVar11;
		int *piVar12;
		Wardraft_CargoPlane_RampDoor_o *this;
		UnityEngine_ILogger_o *pUVar13;
		Wardraft_CargoPlane_IPlaneTransport_o *pWVar14;
		float fVar15;

		if ((Wardraft_CargoPlane_RampDoor_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_RampDoor_TypeInfo,method);
			method = extraout_x1_00;
		}
		if ((Wardraft_CargoPlane_RampDoor_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_RampDoor_TypeInfo,method);
			method = extraout_x1_02;
		}
		this = Wardraft_CargoPlane_RampDoor._Main_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar2 = UnityEngine_Object.op_Equality(this,null);
		if (!bVar2) {
			pWVar4 = Wardraft_CargoPlane_PlaneParty_TypeInfo;
			if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
				pWVar4 = func_0x02600b6c();
			}
			bVar2 = Wardraft_CargoPlane_PlaneParty.get_LocalIsLeader(pWVar4);
			if (bVar2) {
				pMVar9 = extraout_x1_03;
				if (!wantOpen) {
					pWVar4 = Wardraft_CargoPlane_PlaneParty_TypeInfo;
					if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
						pWVar4 = func_0x02600b6c();
					}
					bVar2 = Wardraft_CargoPlane_PlaneParty.get_PartyPlaying(pWVar4);
					pMVar9 = extraout_x1_04;
					if (bVar2) {
						return;
					}
				}
				if (this != null) {
					bVar2 = Wardraft_CargoPlane_RampDoor.get_Moving(this,pMVar9);
					pSVar6 = "request";
					if (bVar2) {
						this._IgnoredWhileMoving_k__BackingField = this._IgnoredWhileMoving_k__BackingField + 1;
						fVar15 = UnityEngine_Time.get_unscaledTime();
						this._LastIgnoredAt_k__BackingField = fVar15;
						values = func_0x02600adc(string___TypeInfo,5);
						if ((int)values.Length != 0) {
							values[0] = "[Plane] Ramp ";
							func_0x026009b8(values.m_Items);
							if (1 < (uint)values.Length) {
								values[1] = pSVar6;
								func_0x026009b8(values.m_Items + 1,pSVar6);
								if (2 < (uint)values.Length) {
									values[2] = " ignored: the ramp is ";
									func_0x026009b8(values.m_Items + 2);
									ppSVar1 = &"closing";
									if (this.open != false) {
										ppSVar1 = &"opening";
									}
									if (3 < (uint)values.Length) {
										values[3] = *ppSVar1;
										func_0x026009b8(values.m_Items + 3);
										if (4 < (uint)values.Length) {
											values[4] = " (wait until it stops).";
											func_0x026009b8();
											pSVar6 = System_String.Concat(values);
											if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c(UnityEngine_Debug_TypeInfo);
											}
											goto UnityEngine_Debug__Log;
										}
									}
								}
							}
						}
						ThrowIndexOutOfRangeException();
					}
					if (this.open == wantOpen) {
						return;
					}
					bVar2 = Wardraft_CargoPlane_PlaneEvents.get_IsMaster();
					if (bVar2) {
						pMVar9 = extraout_x1_05;
						bVar2 = Wardraft_CargoPlane_RampDoor.get_Moving(this,pMVar9);
						if (bVar2) {
							return;
						}
						bVar2 = this.open;
						ms = Wardraft_CargoPlane_PlaneEvents.get_NowMs();
						pMVar9 = (ulong)ms;
						Wardraft_CargoPlane_RampDoor.SetState(this,bVar2 == false,ms,in_x3);
						Wardraft_CargoPlane_RampDoor.Broadcast(this,0,pMVar9);
						ppSVar1 = &"CLOSING";
						if (this.open != false) {
							ppSVar1 = &"OPENING";
						}
						pSVar6 = System_String.Concat("[Plane] Ramp ",*ppSVar1);
						if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Debug_TypeInfo);
						}
		UnityEngine_Debug__Log:
						uVar8 = 0;
						if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
							uVar8 = extraout_x1_08;
						}
						if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pUVar13 = UnityEngine_Debug.s_Logger;
						lVar10 = *(long *)pUVar13;
						uVar11 = (ulong)*(ushort *)(lVar10 + 0x12e);
						if (uVar11 != 0) {
							piVar12 = (int *)(*(long *)(lVar10 + 0xb0) + 8);
							do {
								if (*(UnityEngine_ILogger_c **)(piVar12 + -2) == UnityEngine_ILogger_TypeInfo) {
									puVar7 = (undefined8 *)(lVar10 + (long)(*piVar12 + 3) * 0x10 + 0x138);
									goto LAB_05438b74;
								}
								uVar11 = uVar11 - 1;
								piVar12 = piVar12 + 4;
							} while (uVar11 != 0);
						}
						puVar7 = (undefined8 *)func_0x025e35b8(pUVar13,UnityEngine_ILogger_TypeInfo,3);
		LAB_05438b74:
						(*(code *)*puVar7)(pUVar13,3,pSVar6,puVar7[1]);
						return;
					}
					pMVar9 = func_0x02600adc(byte___TypeInfo,1);
					if (pMVar9 != null) {
						pMVar9[0x20] = (MethodInfo)wantOpen;
						iVar3 = Wardraft_CargoPlane_RampDoor_Transport.MasterActorOrZero(pMVar9);
						pMVar5 = 0xbe;
						bVar2 = Wardraft_CargoPlane_PlaneEvents.get_Online(pMVar5);
						pMVar5 = Method_System_Array_Empty<byte>__;
						if (!bVar2) {
							return;
						}
						pWVar14 = Wardraft_CargoPlane_PlaneEvents.Transport;
						if (pMVar9 == null) {
							lVar10 = *(long *)(Method_System_Array_Empty<byte>__ + 0x38);
							if (lVar10 == 0) {
								func_0x025e3510(Method_System_Array_Empty<byte>__);
								lVar10 = *(long *)(pMVar5 + 0x38);
							}
							lVar10 = *(long *)(lVar10 + 0x10);
							if ((*(byte *)(lVar10 + 0x135) & 1) == 0) {
								lVar10 = func_0x025e34b4();
							}
							if (*(int *)(lVar10 + 0xe0) == 0) {
								func_0x02600b6c();
							}
							lVar10 = *(long *)(*(long *)(pMVar5 + 0x38) + 0x10);
							if ((*(byte *)(lVar10 + 0x135) & 1) == 0) {
								lVar10 = func_0x025e34b4();
							}
							pMVar9 = **(undefined8 **)(lVar10 + 0xb8);
						}
						lVar10 = *(long *)pWVar14;
						uVar11 = (ulong)*(ushort *)(lVar10 + 0x12e);
						if (uVar11 != 0) {
							piVar12 = (int *)(*(long *)(lVar10 + 0xb0) + 8);
							do {
								if (*(Wardraft_CargoPlane_IPlaneTransport_c **)(piVar12 + -2) == Wardraft_CargoPlane_IPlaneTransport_TypeInfo) {
									puVar7 = (undefined8 *)(lVar10 + (long)(*piVar12 + 4) * 0x10 + 0x138);
									goto LAB_02cbd2d8;
								}
								uVar11 = uVar11 - 1;
								piVar12 = piVar12 + 4;
							} while (uVar11 != 0);
						}
						puVar7 = (undefined8 *) func_0x025e35b8(pWVar14,Wardraft_CargoPlane_IPlaneTransport_TypeInfo,4);
		LAB_02cbd2d8:
						(*(code *)*puVar7)(pWVar14,0xbe,pMVar9,iVar3,puVar7[1]);
						return;
					}
				}
				ThrowNullReferenceException();
			}
		}
		return;
	}

	public void AutoSet(bool wantOpen)
	{
		System_String_o **ppSVar1;
		bool bVar2;
		uint ms;
		System_String_o *pSVar3;
		undefined8 *puVar4;
		MethodInfo *method_00;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		undefined8 uVar5;
		undefined8 extraout_x1_01;
		undefined8 extraout_x1_02;
		MethodInfo *pMVar6;
		MethodInfo *in_x3;
		long lVar7;
		ulong uVar8;
		int *piVar9;
		UnityEngine_ILogger_o *pUVar10;

		bVar2 = Wardraft_CargoPlane_PlaneEvents.get_IsMaster();
		if (((!bVar2) || (bVar2 = Wardraft_CargoPlane_RampDoor.get_Moving(this,method_00), bVar2)) || (this.open == wantOpen)) {
			return;
		}
		ppSVar1 = &"open: the party plays a match you can join";
		if (!wantOpen) {
			ppSVar1 = &"shut";
		}
		pSVar3 = System_String.Concat("[Plane] Ramp AUTO ",*ppSVar1);
		if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Debug_TypeInfo);
		}
		UnityEngine_Debug.Log(pSVar3);
		pMVar6 = extraout_x1;
		bVar2 = Wardraft_CargoPlane_RampDoor.get_Moving(this,pMVar6);
		if (bVar2) {
			return;
		}
		bVar2 = this.open;
		ms = Wardraft_CargoPlane_PlaneEvents.get_NowMs();
		pMVar6 = (ulong)ms;
		Wardraft_CargoPlane_RampDoor.SetState(this,bVar2 == false,ms,in_x3);
		Wardraft_CargoPlane_RampDoor.Broadcast(this,0,pMVar6);
		ppSVar1 = &"CLOSING";
		if (this.open != false) {
			ppSVar1 = &"OPENING";
		}
		pSVar3 = System_String.Concat("[Plane] Ramp ",*ppSVar1);
		if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Debug_TypeInfo);
		}
		uVar5 = 0;
		if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			uVar5 = extraout_x1_02;
		}
		if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pUVar10 = UnityEngine_Debug.s_Logger;
		lVar7 = *(long *)pUVar10;
		uVar8 = (ulong)*(ushort *)(lVar7 + 0x12e);
		if (uVar8 != 0) {
			piVar9 = (int *)(*(long *)(lVar7 + 0xb0) + 8);
			do {
				if (*(UnityEngine_ILogger_c **)(piVar9 + -2) == UnityEngine_ILogger_TypeInfo) {
					puVar4 = (undefined8 *)(lVar7 + (long)(*piVar9 + 3) * 0x10 + 0x138);
					goto LAB_05438b74;
				}
				uVar8 = uVar8 - 1;
				piVar9 = piVar9 + 4;
			} while (uVar8 != 0);
		}
		puVar4 = (undefined8 *)func_0x025e35b8(pUVar10,UnityEngine_ILogger_TypeInfo,3);
		LAB_05438b74:
		(*(code *)*puVar4)(pUVar10,3,pSVar3,puVar4[1]);
		return;
	}

	[CompilerGenerated]
	public int get_IgnoredWhileMoving()
	{
		return this._IgnoredWhileMoving_k__BackingField;
	}

	[CompilerGenerated]
	private void set_IgnoredWhileMoving(int value)
	{
		this._IgnoredWhileMoving_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public float get_LastIgnoredAt()
	{
		return this._LastIgnoredAt_k__BackingField;
	}

	[CompilerGenerated]
	private void set_LastIgnoredAt(float value)
	{
		this._LastIgnoredAt_k__BackingField = value;
		return;
	}

	private void NoteIgnored(string what)
	{
		System_String_o **ppSVar1;
		System_String_array *values;
		System_String_o *pSVar2;
		undefined8 *puVar3;
		undefined8 uVar4;
		undefined8 extraout_x1;
		undefined8 extraout_x1_00;
		long lVar5;
		ulong uVar6;
		int *piVar7;
		UnityEngine_ILogger_o *pUVar8;
		float fVar9;

		this._IgnoredWhileMoving_k__BackingField = this._IgnoredWhileMoving_k__BackingField + 1;
		fVar9 = UnityEngine_Time.get_unscaledTime();
		this._LastIgnoredAt_k__BackingField = fVar9;
		values = func_0x02600adc(string___TypeInfo,5);
		if ((int)values.Length != 0) {
			values[0] = "[Plane] Ramp ";
			func_0x026009b8(values.m_Items);
			if (1 < (uint)values.Length) {
				values[1] = what;
				func_0x026009b8(values.m_Items + 1,what);
				if (2 < (uint)values.Length) {
					values[2] = " ignored: the ramp is ";
					func_0x026009b8(values.m_Items + 2);
					ppSVar1 = &"closing";
					if (this.open != false) {
						ppSVar1 = &"opening";
					}
					if (3 < (uint)values.Length) {
						values[3] = *ppSVar1;
						func_0x026009b8(values.m_Items + 3);
						if (4 < (uint)values.Length) {
							values[4] = " (wait until it stops).";
							func_0x026009b8();
							pSVar2 = System_String.Concat(values);
							if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(UnityEngine_Debug_TypeInfo);
							}
							uVar4 = 0;
							if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
								uVar4 = extraout_x1_00;
							}
							if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pUVar8 = UnityEngine_Debug.s_Logger;
							lVar5 = *(long *)pUVar8;
							uVar6 = (ulong)*(ushort *)(lVar5 + 0x12e);
							if (uVar6 != 0) {
								piVar7 = (int *)(*(long *)(lVar5 + 0xb0) + 8);
								do {
									if (*(UnityEngine_ILogger_c **)(piVar7 + -2) == UnityEngine_ILogger_TypeInfo) {
										puVar3 = (undefined8 *)(lVar5 + (long)(*piVar7 + 3) * 0x10 + 0x138);
										goto LAB_05438b74;
									}
									uVar6 = uVar6 - 1;
									piVar7 = piVar7 + 4;
								} while (uVar6 != 0);
							}
							puVar3 = (undefined8 *)func_0x025e35b8(pUVar8,UnityEngine_ILogger_TypeInfo,3);
		LAB_05438b74:
							(*(code *)*puVar3)(pUVar8,3,pSVar2,puVar3[1]);
							return;
						}
					}
				}
			}
		}
		ThrowIndexOutOfRangeException();
	}

	private void Toggle()
	{
		System_String_o **ppSVar1;
		bool bVar2;
		uint ms;
		System_String_o *pSVar3;
		undefined8 *puVar4;
		MethodInfo *extraout_x1;
		undefined8 uVar5;
		undefined8 extraout_x1_00;
		undefined8 extraout_x1_01;
		MethodInfo *method_00;
		MethodInfo *in_x3;
		long lVar6;
		ulong uVar7;
		int *piVar8;
		UnityEngine_ILogger_o *pUVar9;

		bVar2 = Wardraft_CargoPlane_RampDoor.get_Moving(this,method);
		if (bVar2) {
			return;
		}
		bVar2 = this.open;
		ms = Wardraft_CargoPlane_PlaneEvents.get_NowMs();
		method_00 = (ulong)ms;
		Wardraft_CargoPlane_RampDoor.SetState(this,bVar2 == false,ms,in_x3);
		Wardraft_CargoPlane_RampDoor.Broadcast(this,0,method_00);
		ppSVar1 = &"CLOSING";
		if (this.open != false) {
			ppSVar1 = &"OPENING";
		}
		pSVar3 = System_String.Concat("[Plane] Ramp ",*ppSVar1);
		if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Debug_TypeInfo);
		}
		uVar5 = 0;
		if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			uVar5 = extraout_x1_01;
		}
		if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pUVar9 = UnityEngine_Debug.s_Logger;
		lVar6 = *(long *)pUVar9;
		uVar7 = (ulong)*(ushort *)(lVar6 + 0x12e);
		if (uVar7 != 0) {
			piVar8 = (int *)(*(long *)(lVar6 + 0xb0) + 8);
			do {
				if (*(UnityEngine_ILogger_c **)(piVar8 + -2) == UnityEngine_ILogger_TypeInfo) {
					puVar4 = (undefined8 *)(lVar6 + (long)(*piVar8 + 3) * 0x10 + 0x138);
					goto LAB_05438b74;
				}
				uVar7 = uVar7 - 1;
				piVar8 = piVar8 + 4;
			} while (uVar7 != 0);
		}
		puVar4 = (undefined8 *)func_0x025e35b8(pUVar9,UnityEngine_ILogger_TypeInfo,3);
		LAB_05438b74:
		(*(code *)*puVar4)(pUVar9,3,pSVar3,puVar4[1]);
		return;
	}

	private void SetState(bool o, int ms)
	{
		bool bVar1;
		Wardraft_Maps_DoorSettings_o *pWVar2;
		Wardraft_Audio_SoundSet_o *set;
		UnityEngine_Transform_o *pUVar3;
		UnityEngine_AudioClip_o *x;
		UnityEngine_Vector3_o position;

		this.open = o;
		this.startMs = ms;
		pWVar2 = Wardraft_Maps_DoorSettings.Get();
		pUVar3 = this.ramp;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pUVar3,null);
		if (bVar1) {
			pUVar3 = this.ramp;
		}
		else {
			pUVar3 = UnityEngine_Component.get_transform(this);
		}
		if (pUVar3 != null) {
			position = UnityEngine_Transform.get_position(pUVar3);
			x = this.clunkStart;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(x,null);
			if (bVar1) {
				set = Wardraft_CargoPlane_RampDoor.Clunk(this,&this.startSet,this.clunkStart,method);
				Wardraft_Audio_SfxPool.Play(set,position,1.0,5);
			}
			else {
				if (pWVar2 == null) goto LAB_02cd67e8;
				Wardraft_Audio_SfxPool.Play(pWVar2.slam,position,0.75,5,0.85);
				Wardraft_Audio_SfxPool.Play(pWVar2.motorStart,position,1.0,5,0.7);
			}
			this.wasMoving = true;
			return;
		}
		LAB_02cd67e8:
		ThrowNullReferenceException();
	}

	private void Broadcast(int target)
	{
		int value;
		bool bVar1;
		undefined8 *puVar2;
		System_Array_o *array;
		System_Byte_array *__this_00;
		MethodInfo *pMVar3;
		long lVar4;
		ulong uVar5;
		int *piVar6;
		Wardraft_CargoPlane_IPlaneTransport_o *pWVar7;

		array = func_0x02600adc(byte___TypeInfo,5);
		if (array != null) {
			array[0x20] = (System_Array_o)this.open;
			value = this.startMs;
			if (value < -0x3fffffff) {
				value = -0x20000000;
			}
			__this_00 = System_BitConverter.GetBytes(value);
			if (__this_00 != null) {
				System_Array.CopyTo(__this_00,array,1);
				pMVar3 = 0xbf;
				bVar1 = Wardraft_CargoPlane_PlaneEvents.get_Online(pMVar3);
				pMVar3 = Method_System_Array_Empty<byte>__;
				if (!bVar1) {
					return;
				}
				pWVar7 = Wardraft_CargoPlane_PlaneEvents.Transport;
				if (array == null) {
					lVar4 = *(long *)(Method_System_Array_Empty<byte>__ + 0x38);
					if (lVar4 == 0) {
						func_0x025e3510(Method_System_Array_Empty<byte>__);
						lVar4 = *(long *)(pMVar3 + 0x38);
					}
					lVar4 = *(long *)(lVar4 + 0x10);
					if ((*(byte *)(lVar4 + 0x135) & 1) == 0) {
						lVar4 = func_0x025e34b4();
					}
					if (*(int *)(lVar4 + 0xe0) == 0) {
						func_0x02600b6c();
					}
					lVar4 = *(long *)(*(long *)(pMVar3 + 0x38) + 0x10);
					if ((*(byte *)(lVar4 + 0x135) & 1) == 0) {
						lVar4 = func_0x025e34b4();
					}
					array = **(undefined8 **)(lVar4 + 0xb8);
				}
				lVar4 = *(long *)pWVar7;
				uVar5 = (ulong)*(ushort *)(lVar4 + 0x12e);
				if (uVar5 != 0) {
					piVar6 = (int *)(*(long *)(lVar4 + 0xb0) + 8);
					do {
						if (*(Wardraft_CargoPlane_IPlaneTransport_c **)(piVar6 + -2) == Wardraft_CargoPlane_IPlaneTransport_TypeInfo) {
							puVar2 = (undefined8 *)(lVar4 + (long)(*piVar6 + 4) * 0x10 + 0x138);
							goto LAB_02cbd2d8;
						}
						uVar5 = uVar5 - 1;
						piVar6 = piVar6 + 4;
					} while (uVar5 != 0);
				}
				puVar2 = (undefined8 *)func_0x025e35b8(pWVar7,Wardraft_CargoPlane_IPlaneTransport_TypeInfo,4);
		LAB_02cbd2d8:
				(*(code *)*puVar2)(pWVar7,0xbf,array,target,puVar2[1]);
				return;
			}
		}
		ThrowNullReferenceException();
	}

	private void OnReceived(int sender, PlaneEventCode code, byte[] payload)
	{
		System_String_o **ppSVar1;
		System_String_o **ppSVar2;
		byte bVar3;
		bool bVar4;
		uint ms;
		int iVar5;
		int iVar6;
		undefined8 *puVar7;
		Wardraft_Maps_DoorSettings_o *pWVar8;
		Wardraft_Audio_SoundSet_o *set;
		System_Array_o *array;
		System_Byte_array *pSVar9;
		MethodInfo *pMVar10;
		Il2CppObject *arg0;
		System_String_o *pSVar11;
		Wardraft_CargoPlane_PlaneParty_c *method_00;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		undefined8 uVar12;
		undefined8 extraout_x1_04;
		undefined8 extraout_x1_05;
		long lVar13;
		ulong uVar14;
		int *piVar15;
		UnityEngine_ILogger_o *pUVar16;
		Wardraft_CargoPlane_IPlaneTransport_o *pWVar17;
		UnityEngine_Transform_o *pUVar18;
		UnityEngine_AudioClip_o *x;
		float fVar19;
		UnityEngine_Vector3_o position;

		pSVar9 = payload;
		if (code == 0xbe) {
			bVar4 = Wardraft_CargoPlane_PlaneEvents.get_IsMaster();
			if (bVar4) {
				pMVar10 = extraout_x1_00;
				if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar10 = extraout_x1_01;
				}
				bVar4 = Wardraft_CargoPlane_PlaneParty.IsLeaderActor(sender,pMVar10);
				if (bVar4) {
					bVar4 = Wardraft_CargoPlane_RampDoor.get_Moving(this,method_01);
					if (bVar4) {
						arg0 = func_0x02600b74(int_TypeInfo,&stack0xffffffffffffffcc);
						pMVar10 = 0x0;
						pSVar11 = System_String.Format("press from actor {0}",arg0);
						Wardraft_CargoPlane_RampDoor.NoteIgnored(this,pSVar11,pMVar10);
					}
					else if (((payload == null) || ((int)payload.Length < 1)) || (this.open != (payload[0] != 0))) {
						pMVar10 = extraout_x1_02;
						if (this.open != false) {
							method_00 = Wardraft_CargoPlane_PlaneParty_TypeInfo;
							if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
								method_00 = func_0x02600b6c();
							}
							bVar4 = Wardraft_CargoPlane_PlaneParty.get_PartyPlaying(method_00);
							pMVar10 = extraout_x1_03;
							if (bVar4) {
								return;
							}
						}
						bVar4 = Wardraft_CargoPlane_RampDoor.get_Moving(this,pMVar10);
						if (bVar4) {
							return;
						}
						bVar4 = this.open;
						ms = Wardraft_CargoPlane_PlaneEvents.get_NowMs();
						pMVar10 = (ulong)ms;
						Wardraft_CargoPlane_RampDoor.SetState(this,bVar4 == false,ms,pSVar9);
						Wardraft_CargoPlane_RampDoor.Broadcast(this,0,pMVar10);
						ppSVar1 = &"CLOSING";
						if (this.open != false) {
							ppSVar1 = &"OPENING";
						}
						pSVar11 = System_String.Concat("[Plane] Ramp ",*ppSVar1);
						if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Debug_TypeInfo);
						}
						goto UnityEngine_Debug__Log;
					}
				}
			}
		}
		else if (code == 0xbf) {
			if (((payload != null) && (4 < (int)payload.Length)) && (bVar4 = Wardraft_CargoPlane_PlaneEvents.get_IsMaster(), !bVar4)) {
				bVar3 = payload[0];
				bVar4 = bVar3 != 0;
				iVar5 = System_BitConverter.ToInt32(payload,1);
				this._RecordsReceived_k__BackingField = this._RecordsReceived_k__BackingField + 1;
				if ((this.awaitingRecord != false) || (this.confirmed == false)) {
					this.awaitingRecord = false;
					this.confirmed = true;
					this.open = bVar4;
					this.startMs = iVar5;
					iVar6 = Wardraft_CargoPlane_PlaneEvents.get_NowMs();
					lVar13 = 0x48;
					if (bVar3 == 0) {
						lVar13 = 0x4c;
					}
					fVar19 = *(float *)((long)&this.klass + lVar13) * 1000.0;
					ppSVar1 = &"OPEN";
					if (bVar3 == 0) {
						ppSVar1 = &"SHUT";
					}
					this.wasMoving = (float)(iVar6 - iVar5) < fVar19;
					this.smoothInit = false;
					ppSVar2 = &" (moving)";
					if (fVar19 <= (float)(iVar6 - iVar5)) {
						ppSVar2 = &"";
					}
					pSVar11 = System_String.Concat("[Plane] Ramp record received: ",*ppSVar1,*ppSVar2,".");
					if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Debug_TypeInfo);
					}
		UnityEngine_Debug__Log:
					uVar12 = 0;
					if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						uVar12 = extraout_x1_05;
					}
					if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pUVar16 = UnityEngine_Debug.s_Logger;
					lVar13 = *(long *)pUVar16;
					uVar14 = (ulong)*(ushort *)(lVar13 + 0x12e);
					if (uVar14 != 0) {
						piVar15 = (int *)(*(long *)(lVar13 + 0xb0) + 8);
						do {
							if (*(UnityEngine_ILogger_c **)(piVar15 + -2) == UnityEngine_ILogger_TypeInfo) {
								puVar7 = (undefined8 *)(lVar13 + (long)(*piVar15 + 3) * 0x10 + 0x138);
								goto LAB_05438b74;
							}
							uVar14 = uVar14 - 1;
							piVar15 = piVar15 + 4;
						} while (uVar14 != 0);
					}
					puVar7 = (undefined8 *)func_0x025e35b8(pUVar16,UnityEngine_ILogger_TypeInfo,3);
		LAB_05438b74:
					(*(code *)*puVar7)(pUVar16,3,pSVar11,puVar7[1]);
					return;
				}
				if ((this.open != bVar4) || (iVar5 != this.startMs)) {
					iVar6 = Wardraft_CargoPlane_PlaneEvents.get_NowMs();
					lVar13 = 0x48;
					if (bVar3 == 0) {
						lVar13 = 0x4c;
					}
					fVar19 = *(float *)((long)&this.klass + lVar13);
					if (fVar19 <= 0.5) {
						fVar19 = 0.5;
					}
					if ((float)(iVar6 - iVar5) < fVar19 * 1000.0) {
						this.open = bVar3 != 0;
						this.startMs = iVar5;
						pWVar8 = Wardraft_Maps_DoorSettings.Get();
						pUVar18 = this.ramp;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Object_TypeInfo);
						}
						bVar4 = UnityEngine_Object.op_Inequality(pUVar18,null);
						if (bVar4) {
							pUVar18 = this.ramp;
						}
						else {
							pUVar18 = UnityEngine_Component.get_transform(this);
						}
						if (pUVar18 == null) {
		LAB_02cd67e8:
							ThrowNullReferenceException();
						}
						position = UnityEngine_Transform.get_position(pUVar18);
						x = this.clunkStart;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar4 = UnityEngine_Object.op_Inequality(x,null);
						if (bVar4) {
							set = Wardraft_CargoPlane_RampDoor.Clunk(this,&this.startSet,this.clunkStart,pSVar9);
							Wardraft_Audio_SfxPool.Play(set,position,1.0,5);
						}
						else {
							if (pWVar8 == null) goto LAB_02cd67e8;
							Wardraft_Audio_SfxPool.Play(pWVar8.slam,position,0.75,5,0.85);
							Wardraft_Audio_SfxPool.Play(pWVar8.motorStart,position,1.0,5,0.7);
						}
						this.wasMoving = true;
						return;
					}
					this.open = bVar4;
					this.startMs = iVar5;
				}
			}
		}
		else if ((code == 199) && (bVar4 = Wardraft_CargoPlane_PlaneEvents.get_IsMaster(), bVar4)) {
			array = func_0x02600adc(byte___TypeInfo,5);
			if (array != null) {
				array[0x20] = (System_Array_o)this.open;
				iVar5 = this.startMs;
				if (iVar5 < -0x3fffffff) {
					iVar5 = -0x20000000;
				}
				pSVar9 = System_BitConverter.GetBytes(iVar5);
				if (pSVar9 != null) {
					System_Array.CopyTo(pSVar9,array,1);
					pMVar10 = 0xbf;
					bVar4 = Wardraft_CargoPlane_PlaneEvents.get_Online(pMVar10);
					pMVar10 = Method_System_Array_Empty<byte>__;
					if (!bVar4) {
						return;
					}
					pWVar17 = Wardraft_CargoPlane_PlaneEvents.Transport;
					if (array == null) {
						lVar13 = *(long *)(Method_System_Array_Empty<byte>__ + 0x38);
						if (lVar13 == 0) {
							func_0x025e3510(Method_System_Array_Empty<byte>__);
							lVar13 = *(long *)(pMVar10 + 0x38);
						}
						lVar13 = *(long *)(lVar13 + 0x10);
						if ((*(byte *)(lVar13 + 0x135) & 1) == 0) {
							lVar13 = func_0x025e34b4();
						}
						if (*(int *)(lVar13 + 0xe0) == 0) {
							func_0x02600b6c();
						}
						lVar13 = *(long *)(*(long *)(pMVar10 + 0x38) + 0x10);
						if ((*(byte *)(lVar13 + 0x135) & 1) == 0) {
							lVar13 = func_0x025e34b4();
						}
						array = **(undefined8 **)(lVar13 + 0xb8);
					}
					lVar13 = *(long *)pWVar17;
					uVar14 = (ulong)*(ushort *)(lVar13 + 0x12e);
					if (uVar14 != 0) {
						piVar15 = (int *)(*(long *)(lVar13 + 0xb0) + 8);
						do {
							if (*(Wardraft_CargoPlane_IPlaneTransport_c **)(piVar15 + -2) == Wardraft_CargoPlane_IPlaneTransport_TypeInfo) {
								puVar7 = (undefined8 *)(lVar13 + (long)(*piVar15 + 4) * 0x10 + 0x138);
								goto LAB_02cbd2d8;
							}
							uVar14 = uVar14 - 1;
							piVar15 = piVar15 + 4;
						} while (uVar14 != 0);
					}
					puVar7 = (undefined8 *) func_0x025e35b8(pWVar17,Wardraft_CargoPlane_IPlaneTransport_TypeInfo,4);
		LAB_02cbd2d8:
					(*(code *)*puVar7)(pWVar17,0xbf,array,sender,puVar7[1]);
					return;
				}
			}
			ThrowNullReferenceException();
		}
		return;
	}

	private void OnPlayerJoined(int actor)
	{
		int value;
		bool bVar1;
		undefined8 *puVar2;
		System_Array_o *array;
		System_Byte_array *__this_00;
		MethodInfo *pMVar3;
		long lVar4;
		ulong uVar5;
		int *piVar6;
		Wardraft_CargoPlane_IPlaneTransport_o *pWVar7;

		bVar1 = Wardraft_CargoPlane_PlaneEvents.get_IsMaster();
		if (!bVar1) {
			return;
		}
		array = func_0x02600adc(byte___TypeInfo,5);
		if (array != null) {
			array[0x20] = (System_Array_o)this.open;
			value = this.startMs;
			if (value < -0x3fffffff) {
				value = -0x20000000;
			}
			__this_00 = System_BitConverter.GetBytes(value);
			if (__this_00 != null) {
				System_Array.CopyTo(__this_00,array,1);
				pMVar3 = 0xbf;
				bVar1 = Wardraft_CargoPlane_PlaneEvents.get_Online(pMVar3);
				pMVar3 = Method_System_Array_Empty<byte>__;
				if (!bVar1) {
					return;
				}
				pWVar7 = Wardraft_CargoPlane_PlaneEvents.Transport;
				if (array == null) {
					lVar4 = *(long *)(Method_System_Array_Empty<byte>__ + 0x38);
					if (lVar4 == 0) {
						func_0x025e3510(Method_System_Array_Empty<byte>__);
						lVar4 = *(long *)(pMVar3 + 0x38);
					}
					lVar4 = *(long *)(lVar4 + 0x10);
					if ((*(byte *)(lVar4 + 0x135) & 1) == 0) {
						lVar4 = func_0x025e34b4();
					}
					if (*(int *)(lVar4 + 0xe0) == 0) {
						func_0x02600b6c();
					}
					lVar4 = *(long *)(*(long *)(pMVar3 + 0x38) + 0x10);
					if ((*(byte *)(lVar4 + 0x135) & 1) == 0) {
						lVar4 = func_0x025e34b4();
					}
					array = **(undefined8 **)(lVar4 + 0xb8);
				}
				lVar4 = *(long *)pWVar7;
				uVar5 = (ulong)*(ushort *)(lVar4 + 0x12e);
				if (uVar5 != 0) {
					piVar6 = (int *)(*(long *)(lVar4 + 0xb0) + 8);
					do {
						if (*(Wardraft_CargoPlane_IPlaneTransport_c **)(piVar6 + -2) == Wardraft_CargoPlane_IPlaneTransport_TypeInfo) {
							puVar2 = (undefined8 *)(lVar4 + (long)(*piVar6 + 4) * 0x10 + 0x138);
							goto LAB_02cbd2d8;
						}
						uVar5 = uVar5 - 1;
						piVar6 = piVar6 + 4;
					} while (uVar5 != 0);
				}
				puVar2 = (undefined8 *)func_0x025e35b8(pWVar7,Wardraft_CargoPlane_IPlaneTransport_TypeInfo,4);
		LAB_02cbd2d8:
				(*(code *)*puVar2)(pWVar7,0xbf,array,actor,puVar2[1]);
				return;
			}
		}
		ThrowNullReferenceException();
	}

	private void OnNewSession()
	{
		int iVar1;
		bool bVar2;
		UnityEngine_Transform_o *pUVar3;
		Wardraft_Player_MovingSurface_o *x;
		float fVar4;
		UnityEngine_Vector3_o euler;
		UnityEngine_Vector3_o euler_00;
		UnityEngine_Quaternion_o UVar5;

		this.open = false;
		this.smoothInit = false;
		this.confirmed = false;
		this.startMs = -0x40000000;
		this.wasMoving = false;
		fVar4 = UnityEngine_Time.get_unscaledTime();
		this.swapAt = fVar4;
		this.nextRequest = 0.0;
		this.awaitingRecord = true;
		this.lastApplied = -1.0;
		this.openness = 0.0;
		if (ABS(0.0 - this.lastApplied) < 1e-05) {
			return;
		}
		this.lastApplied = 0.0;
		pUVar3 = this.ramp;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Inequality(pUVar3,null);
		if (bVar2) {
			x = this.rampSurface;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Equality(x,null);
			if (bVar2) {
				pUVar3 = this.ramp;
				euler.x = (this.rampClosedAngle + (this.rampOpenAngle - this.rampClosedAngle) * 0.0) * 0.017453292;
				euler.y = 0.0;
				euler.z = 0.0;
				UVar5 = UnityEngine_Quaternion.Internal_FromEulerRad(euler);
				if (pUVar3 == null) goto LAB_02cd5ee8;
				UnityEngine_Transform.set_localRotation(pUVar3,UVar5);
			}
		}
		pUVar3 = this.upperDoor;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Inequality(pUVar3,null);
		if (bVar2) {
			pUVar3 = this.upperDoor;
			euler_00.x = (this.doorOpenAngle * 0.0 + 0.0) * 0.017453292;
			euler_00.y = 0.0;
			euler_00.z = 0.0;
			UVar5 = UnityEngine_Quaternion.Internal_FromEulerRad(euler_00);
			if (pUVar3 == null) {
		LAB_02cd5ee8:
				ThrowNullReferenceException();
			}
			UnityEngine_Transform.set_localRotation(pUVar3,UVar5);
		}
		if ((Wardraft_CargoPlane_RampDoor_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		iVar1 = Wardraft_CargoPlane_RampDoor.RampOpenId;
		if (pcRam0000000005e1a388 == (code *)0x0) {
			pcRam0000000005e1a388 = (code *)func_0x026009d0(&UNK_0117ccb3 /* constant table: int[] {1953066581, 1735279993, 778399337, 1684105299} */);
		}
		(*pcRam0000000005e1a388)(0,iVar1);
		return;
	}

	private void CheckSwapRecord()
	{
		bool bVar1;
		int iVar2;
		MethodInfo *pMVar3;
		undefined8 *puVar4;
		System_Array_o *array;
		System_Byte_array *__this_00;
		MethodInfo *pMVar5;
		MethodInfo *method_00;
		long lVar6;
		ulong uVar7;
		int *piVar8;
		Wardraft_CargoPlane_IPlaneTransport_o *pWVar9;
		float fVar10;

		if (this.awaitingRecord != false) {
			bVar1 = Wardraft_CargoPlane_PlaneEvents.get_Online();
			if (bVar1) {
				bVar1 = Wardraft_CargoPlane_PlaneEvents.get_IsMaster();
				if (bVar1) {
					this.awaitingRecord = false;
					fVar10 = UnityEngine_Time.get_unscaledTime();
					if (0.2 < fVar10 - this.swapAt) {
						array = func_0x02600adc(byte___TypeInfo,5);
						if (array != null) {
							array[0x20] = (System_Array_o)this.open;
							iVar2 = this.startMs;
							if (iVar2 < -0x3fffffff) {
								iVar2 = -0x20000000;
							}
							__this_00 = System_BitConverter.GetBytes(iVar2);
							if (__this_00 != null) {
								System_Array.CopyTo(__this_00,array,1);
								iVar2 = 0;
								pMVar5 = 0xbf;
								goto Wardraft_CargoPlane_PlaneEvents__Send;
							}
						}
						ThrowNullReferenceException();
					}
				}
				else {
					fVar10 = UnityEngine_Time.get_unscaledTime();
					if (this.nextRequest <= fVar10) {
						fVar10 = UnityEngine_Time.get_unscaledTime();
						this.nextRequest = fVar10 + 0.5;
						this._RecordRequests_k__BackingField = this._RecordRequests_k__BackingField + 1;
						iVar2 = Wardraft_CargoPlane_RampDoor_Transport.MasterActorOrZero(method_00);
						pMVar5 = 0xc7;
						array = 0x0;
		Wardraft_CargoPlane_PlaneEvents__Send:
						pMVar3 = pMVar5;
						bVar1 = Wardraft_CargoPlane_PlaneEvents.get_Online(pMVar3);
						pMVar3 = Method_System_Array_Empty<byte>__;
						if (!bVar1) {
							return;
						}
						pWVar9 = Wardraft_CargoPlane_PlaneEvents.Transport;
						if (array == null) {
							lVar6 = *(long *)(Method_System_Array_Empty<byte>__ + 0x38);
							if (lVar6 == 0) {
								func_0x025e3510(Method_System_Array_Empty<byte>__);
								lVar6 = *(long *)(pMVar3 + 0x38);
							}
							lVar6 = *(long *)(lVar6 + 0x10);
							if ((*(byte *)(lVar6 + 0x135) & 1) == 0) {
								lVar6 = func_0x025e34b4();
							}
							if (*(int *)(lVar6 + 0xe0) == 0) {
								func_0x02600b6c();
							}
							lVar6 = *(long *)(*(long *)(pMVar3 + 0x38) + 0x10);
							if ((*(byte *)(lVar6 + 0x135) & 1) == 0) {
								lVar6 = func_0x025e34b4();
							}
							array = **(undefined8 **)(lVar6 + 0xb8);
						}
						lVar6 = *(long *)pWVar9;
						uVar7 = (ulong)*(ushort *)(lVar6 + 0x12e);
						if (uVar7 != 0) {
							piVar8 = (int *)(*(long *)(lVar6 + 0xb0) + 8);
							do {
								if (*(Wardraft_CargoPlane_IPlaneTransport_c **)(piVar8 + -2) == Wardraft_CargoPlane_IPlaneTransport_TypeInfo) {
									puVar4 = (undefined8 *)(lVar6 + (long)(*piVar8 + 4) * 0x10 + 0x138);
									goto LAB_02cbd2d8;
								}
								uVar7 = uVar7 - 1;
								piVar8 = piVar8 + 4;
							} while (uVar7 != 0);
						}
						puVar4 = (undefined8 *) func_0x025e35b8(pWVar9,Wardraft_CargoPlane_IPlaneTransport_TypeInfo,4);
		LAB_02cbd2d8:
						(*(code *)*puVar4)(pWVar9,pMVar5,array,iVar2,puVar4[1]);
						return;
					}
				}
			}
			else {
				this.awaitingRecord = false;
			}
		}
		return;
	}

	private void Update()
	{
		long lVar1;
		uint uVar2;
		bool bVar3;
		bool bVar4;
		int iVar5;
		Wardraft_Maps_DoorSettings_o *pWVar6;
		Wardraft_Audio_SoundSet_o *set;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *pMVar7;
		MethodInfo *in_x3;
		System_Action_AudioSource__SoundSet__o *pSVar8;
		ulong uVar9;
		UnityEngine_Transform_o *pUVar10;
		UnityEngine_Object_o *pUVar11;
		UnityEngine_AudioSource_o *a;
		UnityEngine_AudioClip_o *x;
		UnityEngine_Renderer_array *pUVar12;
		ulong uVar13;
		float fVar14;
		float fVar15;
		double ms;
		UnityEngine_Vector3_o position;

		Wardraft_CargoPlane_RampDoor.CheckSwapRecord(this,method);
		iVar5 = Wardraft_CargoPlane_PlaneEvents.get_NowMs();
		lVar1 = 0x4c;
		if (this.open != false) {
			lVar1 = 0x48;
		}
		fVar14 = *(float *)((long)&this.klass + lVar1);
		if (fVar14 <= 0.5) {
			fVar14 = 0.5;
		}
		fVar15 = (float)(iVar5 - this.startMs) / (fVar14 * 1000.0);
		fVar14 = fVar15;
		if (1.0 < fVar15) {
			fVar14 = 1.0;
		}
		if (fVar15 < 0.0) {
			fVar14 = 0.0;
		}
		ms = Wardraft_CargoPlane_RampDoor.SmoothClockMs(this,method_00);
		fVar15 = Wardraft_CargoPlane_RampDoor.OpennessAt(this,ms,method_01);
		Wardraft_CargoPlane_RampDoor.Apply(this,fVar15,method_02);
		if (1.0 <= fVar14) {
			bVar4 = false;
		}
		else {
			bVar4 = -0x40000000 < this.startMs;
		}
		pUVar10 = this.beaconSpin;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pMVar7 = 0x0;
		bVar3 = UnityEngine_Object.op_Inequality(pUVar10,null);
		if ((bVar3 & bVar4) != 0) {
			pUVar10 = this.beaconSpin;
			fVar15 = this.beaconDegreesPerSecond;
			fVar14 = UnityEngine_Time.get_deltaTime();
			if (pUVar10 == null) goto LAB_02cd71fc;
			pMVar7 = 0x0;
			UnityEngine_Transform.Rotate(pUVar10,0.0,fVar15 * fVar14,0.0,1);
		}
		pUVar12 = this.beaconGlow;
		if ((pUVar12 != null) && (0 < (int)pUVar12.Length)) {
			uVar13 = 0;
			uVar9 = pUVar12.Length & 0xffffffff;
			do {
				pUVar11 = pUVar12[uVar13];
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pMVar7 = 0x0;
				bVar3 = UnityEngine_Object.op_Inequality(pUVar11,null);
				if (bVar3) {
					if (pUVar11 == null) goto LAB_02cd71fc;
					bVar3 = UnityEngine_Renderer.get_enabled(pUVar11);
					if (bVar4 != bVar3) {
						pMVar7 = 0x0;
						UnityEngine_Renderer.set_enabled(pUVar11,bVar4);
					}
				}
				uVar2 = (uint)pUVar12.Length;
				uVar9 = (ulong)uVar2;
				uVar13 = uVar13 + 1;
			} while ((long)uVar13 < (long)(int)uVar2);
		}
		a = this.hydraulic;
		fVar14 = this.hydraulicVolume;
		if ((Wardraft_CargoPlane_RampDoor_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_CargoPlane_RampDoor.Loop(a,bVar4,fVar14,pMVar7);
		Wardraft_CargoPlane_RampDoor.Loop(this.buzzer,bVar4,this.buzzerVolume,pMVar7);
		if ((this.wasMoving == false) || (bVar4 != false)) {
			return;
		}
		this.wasMoving = false;
		pWVar6 = Wardraft_Maps_DoorSettings.Get();
		pUVar10 = this.ramp;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar4 = UnityEngine_Object.op_Inequality(pUVar10,null);
		if (bVar4) {
			pUVar10 = this.ramp;
		}
		else {
			pUVar10 = UnityEngine_Component.get_transform(this);
		}
		if (pUVar10 != null) {
			position = UnityEngine_Transform.get_position(pUVar10);
			x = this.clunkStop;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar4 = UnityEngine_Object.op_Inequality(x,null);
			if (bVar4) {
				set = Wardraft_CargoPlane_RampDoor.Clunk(this,&this.stopSet,this.clunkStop,in_x3);
				fVar14 = 1.0;
			}
			else {
				if (pWVar6 == null) goto LAB_02cd71fc;
				set = pWVar6.slam;
				fVar14 = *(float *)(&UNK_01156c80 /* constant table: float[] {0.8, 0.95, 107.3687} or int[] {1061997773, 1064514355, 512753664, 1121369284} */ + (ulong)(this.open == false) * 4);
			}
			pMVar7 = 0x0;
			pUVar11 = Wardraft_Audio_SfxPool.Prepare(set,position,1.0,5,pMVar7);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar4 = UnityEngine_Object.op_Equality(pUVar11,null);
			if (!bVar4) {
				if (pUVar11 != null) {
					fVar15 = UnityEngine_AudioSource.get_pitch(pUVar11);
					UnityEngine_AudioSource.set_pitch(pUVar11,fVar15 * fVar14);
					UnityEngine_AudioSource.set_rolloffMode(pUVar11,0);
					if (set != null) {
						UnityEngine_AudioSource.set_minDistance(pUVar11,set.minDistance);
						UnityEngine_AudioSource.set_maxDistance(pUVar11,set.maxDistance);
						UnityEngine_AudioSource.Play(pUVar11);
						pSVar8 = Wardraft_Audio_SfxPool.Played;
						if (pSVar8 == null) {
							return;
						}
						(*(code *)pSVar8.invoke_impl)(pSVar8.method_code,pUVar11,set,pSVar8.method);
						return;
					}
				}
				ThrowNullReferenceException();
			}
			return;
		}
		LAB_02cd71fc:
		ThrowNullReferenceException();
	}

	private SoundSet Clunk(ref SoundSet set, AudioClip clip)
	{
		Wardraft_Audio_SoundSet_o *__this_00;
		UnityEngine_AudioClip_array *pUVar1;
		float fVar2;

		if (*set != null) {
			return *set;
		}
		__this_00 = func_0x02600c80(Wardraft_Audio_SoundSet_TypeInfo);
		Wardraft_Audio_SoundSet.ctor(__this_00);
		pUVar1 = func_0x02600adc(UnityEngine_AudioClip___TypeInfo,1);
		if (pUVar1 != null) {
			pUVar1[0] = clip;
			func_0x026009b8(pUVar1.m_Items,clip);
			if (__this_00 != null) {
				__this_00.clips = pUVar1;
				func_0x026009b8(&__this_00.clips,pUVar1);
				fVar2 = this.clunkVolume;
				__this_00.maxDistance = 35.0;
				__this_00.volume = fVar2;
				__this_00.pitchRandom = 0.03;
				__this_00.minDistance = 3.0;
				__this_00.volumeRandom = 0.05;
				__this_00.pitch = 1.0;
				*set = __this_00;
				func_0x026009b8(set,__this_00);
				return *set;
			}
		}
		ThrowNullReferenceException();
	}

	private static void Loop(AudioSource a, bool on, float volume)
	{
		bool bVar1;
		UnityEngine_AudioClip_o *x;
		float fVar2;
		float fVar3;
		float fVar4;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(a,null);
		if (!bVar1) {
			x = UnityEngine_AudioSource.get_clip(a);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar1 = UnityEngine_Object.op_Equality(x,null);
			if (!bVar1) {
				fVar2 = UnityEngine_AudioSource.get_volume(a);
				if (!on) {
					volume = 0.0;
				}
				fVar3 = UnityEngine_Time.get_deltaTime();
				fVar4 = fVar3 * 2.5;
				if (volume - fVar2 < 0.0) {
					fVar4 = -(fVar3 * 2.5);
				}
				fVar4 = fVar2 + fVar4;
				if (ABS(volume - fVar2) <= fVar3 * 2.5) {
					fVar4 = volume;
				}
				fVar2 = UnityEngine_AudioSource.get_volume(a);
				if (fVar4 != fVar2) {
					UnityEngine_AudioSource.set_volume(a,fVar4);
				}
				bVar1 = UnityEngine_AudioSource.get_isPlaying(a);
				if (fVar4 <= 0.001) {
					if (bVar1) {
						if (pcRam0000000005e19738 == (code *)0x0) {
							pcRam0000000005e19738 = (code *)func_0x026009d0(&UNK_01182f9d /* constant table: int[] {1953066581, 1735279993, 778399337, 1768191297} */,0);
						}
						(*pcRam0000000005e19738)(a,1);
						return;
					}
				}
				else if (!bVar1) {
					if (pcRam0000000005e19728 == (code *)0x0) {
						pcRam0000000005e19728 = (code *)func_0x026009d0(&UNK_01168f44 /* constant table: int[] {1953066581, 1735279993, 778399337, 1768191297} */,0);
					}
					(*pcRam0000000005e19728)(a,0);
					return;
				}
			}
		}
		return;
	}

	private void Apply(float o)
	{
		int iVar1;
		bool bVar2;
		MethodInfo *extraout_x1;
		UnityEngine_Transform_o *pUVar3;
		Wardraft_Player_MovingSurface_o *x;
		undefined4 in_register_00005004;
		float fVar4;
		float fVar5;
		UnityEngine_Vector3_o euler;
		UnityEngine_Vector3_o euler_00;
		UnityEngine_Quaternion_o UVar6;

		this.openness = o;
		if (ABS(o - this.lastApplied) < 1e-05) {
			return;
		}
		this.lastApplied = o;
		pUVar3 = this.ramp;
		fVar4 = o / 0.45;
		bVar2 = fVar4 < 0.0;
		if (1.0 < fVar4) {
			fVar4 = 1.0;
		}
		fVar5 = (o + -0.2) / 0.8;
		if (bVar2) {
			fVar4 = 0.0;
		}
		if (fVar5 < 0.0) {
			fVar5 = 0.0;
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar2 = UnityEngine_Object.op_Inequality(pUVar3,null);
		if (bVar2) {
			x = this.rampSurface;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Equality(x,null);
			if (bVar2) {
				fVar5 = fVar5 * fVar5 * (3.0 - (fVar5 + fVar5));
				if (fVar5 < 0.0) {
					fVar5 = 0.0;
				}
				pUVar3 = this.ramp;
				euler.x = (this.rampClosedAngle + fVar5 * (this.rampOpenAngle - this.rampClosedAngle)) * 0.017453292;
				euler.y = 0.0;
				euler.z = 0.0;
				UVar6 = UnityEngine_Quaternion.Internal_FromEulerRad(euler);
				if (pUVar3 == null) goto LAB_02cd5ee8;
				UnityEngine_Transform.set_localRotation(pUVar3,UVar6);
			}
		}
		pUVar3 = this.upperDoor;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Inequality(pUVar3,null);
		if (bVar2) {
			fVar4 = fVar4 * fVar4 * (3.0 - (fVar4 + fVar4));
			if (fVar4 < 0.0) {
				fVar4 = 0.0;
			}
			pUVar3 = this.upperDoor;
			euler_00.x = (fVar4 * this.doorOpenAngle + 0.0) * 0.017453292;
			euler_00.y = 0.0;
			euler_00.z = 0.0;
			UVar6 = UnityEngine_Quaternion.Internal_FromEulerRad(euler_00);
			if (pUVar3 == null) {
		LAB_02cd5ee8:
				ThrowNullReferenceException();
			}
			UnityEngine_Transform.set_localRotation(pUVar3,UVar6);
		}
		if ((Wardraft_CargoPlane_RampDoor_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		iVar1 = Wardraft_CargoPlane_RampDoor.RampOpenId;
		if (pcRam0000000005e1a388 == (code *)0x0) {
			pcRam0000000005e1a388 = (code *)func_0x026009d0(&UNK_0117ccb3 /* constant table: int[] {1953066581, 1735279993, 778399337, 1684105299} */);
		}
		(*pcRam0000000005e1a388)(CONCAT44(in_register_00005004,o),iVar1);
		return;
	}

	private double SmoothClockMs()
	{
		bool bVar1;
		int iVar2;
		double dVar3;
		double dVar4;
		double dVar5;

		dVar3 = UnityEngine_Time.get_timeAsDouble();
		dVar3 = dVar3 * 1000.0;
		bVar1 = UnityEngine_Time.get_inFixedTimeStep();
		if ((bVar1) || (iVar2 = UnityEngine_Time.get_frameCount(), iVar2 == this.smoothFrame)) {
			if (this.smoothInit != false) {
				dVar4 = this.smoothMs;
				goto LAB_02cd72f4;
			}
			iVar2 = Wardraft_CargoPlane_PlaneEvents.get_NowMs();
			dVar4 = (double)iVar2 - dVar3;
			this.smoothMs = dVar4;
		}
		else {
			iVar2 = UnityEngine_Time.get_frameCount();
			this.smoothFrame = iVar2;
			iVar2 = Wardraft_CargoPlane_PlaneEvents.get_NowMs();
			dVar4 = (double)iVar2 - dVar3;
			if (this.smoothInit != false) {
				dVar5 = this.smoothMs;
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if (ABS(dVar4 - dVar5) <= 250.0) {
					dVar4 = this.smoothMs + (dVar4 - this.smoothMs) * 0.08;
					this.smoothMs = dVar4;
					goto LAB_02cd72f4;
				}
			}
			this.smoothMs = dVar4;
		}
		this.smoothInit = true;
		LAB_02cd72f4:
		return dVar3 + dVar4;
	}

	private float OpennessAt(double ms)
	{
		long lVar1;
		float fVar2;
		float fVar3;

		if (this.startMs < -0x3fffffff) {
			return 0.0;
		}
		lVar1 = 0x4c;
		if (this.open != false) {
			lVar1 = 0x48;
		}
		fVar2 = (float)((ms - (double)this.startMs) / ((double)*(float *)((long)&this.klass + lVar1) * 1000.0));
		fVar3 = fVar2;
		if (1.0 < fVar2) {
			fVar3 = 1.0;
		}
		if (fVar2 < 0.0) {
			fVar3 = 0.0;
		}
		fVar2 = fVar3 * fVar3 * (3.0 - (fVar3 + fVar3));
		fVar3 = 1.0 - fVar2;
		if (this.open != false) {
			fVar3 = fVar2;
		}
		return fVar3;
	}

	public void SurfacePose(float secondsAhead, out Vector3 localPosition, out Quaternion localRotation)
	{
		float fVar1;
		MethodInfo *method_00;
		float fVar2;
		float fVar3;
		float fVar4;
		double dVar5;
		UnityEngine_Vector3_o euler;
		UnityEngine_Quaternion_o UVar6;

		dVar5 = Wardraft_CargoPlane_RampDoor.SmoothClockMs(this,localPosition);
		fVar2 = Wardraft_CargoPlane_RampDoor.OpennessAt(this,(double)secondsAhead * 1000.0 + dVar5,method_00);
		fVar1 = (this.rampLocalPos).y;
		fVar4 = (this.rampLocalPos).z;
		fVar3 = (fVar2 + -0.2) / 0.8;
		fVar2 = fVar3;
		if (1.0 < fVar3) {
			fVar2 = 1.0;
		}
		if (fVar3 < 0.0) {
			fVar2 = 0.0;
		}
		localPosition.x = (this.rampLocalPos).x;
		localPosition.y = fVar1;
		localPosition.z = fVar4;
		fVar4 = fVar2 * fVar2 * (3.0 - (fVar2 + fVar2));
		if (fVar4 < 0.0) {
			fVar4 = 0.0;
		}
		euler.x = (this.rampClosedAngle + (this.rampOpenAngle - this.rampClosedAngle) * fVar4) * 0.017453292;
		euler.y = 0.0;
		euler.z = 0.0;
		UVar6 = UnityEngine_Quaternion.Internal_FromEulerRad(euler);
		localRotation.x = UVar6.x;
		localRotation.y = UVar6.y;
		localRotation.z = UVar6.z;
		localRotation.w = UVar6.w;
		return;
	}

	public void .ctor()
	{
		this.rampClosedAngle = 35.0;
		this.rampOpenAngle = -12.0;
		this.openSeconds = 7.0;
		this.closeSeconds = 7.0;
		this.clunkVolume = 0.8;
		this.doorOpenAngle = -90.0;
		this.beaconDegreesPerSecond = 300.0;
		this.startMs = -0x40000000;
		this.lastApplied = -1.0;
		this.smoothFrame = -1;
		this.hydraulicVolume = 0.8;
		this.buzzerVolume = 0.35;
		this._LastIgnoredAt_k__BackingField = -1.0;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}

	private static void .cctor()
	{
		int iVar1;

		iVar1 = UnityEngine_Shader.PropertyToID("_PlaneRampOpen");
		Wardraft_CargoPlane_RampDoor.RampOpenId = iVar1;
		return;
	}
}

