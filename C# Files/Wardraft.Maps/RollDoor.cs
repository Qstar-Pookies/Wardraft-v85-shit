// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Maps
public class RollDoor : MonoBehaviour, IImpactMarkCarrier // TypeDefIndex: 598
{
	// Fields
	public int id; // 0x20
	public DoorSize size; // 0x24
	[Tooltip("The doorway it closes (IsOpen = the indoor / outdoor sound hook: closed door = a wall).")]
	public MapOpening opening; // 0x28
	[Header("Geometry (door-local)")]
	public float width; // 0x30
	[Header("Geometry (door-local)")]
	public float height; // 0x34
	[Tooltip("Curtain bottom when closed / open (door-local y).")]
	public float closedBottom; // 0x38
	[Tooltip("Curtain bottom when closed / open (door-local y).")]
	public float openBottom; // 0x3C
	public RollDoorMesh.Shape shape; // 0x40
	[Header("Parts")]
	public MeshFilter curtain; // 0x98
	public BoxCollider curtainCollider; // 0xA0
	public Renderer[] beaconLenses; // 0xA8
	public DoorButton[] buttons; // 0xB0
	[Tooltip("Where the motor / beep play (the roll housing).")]
	public Transform soundPoint; // 0xB8
	[CompilerGenerated]
	private DoorRecord <Record>k__BackingField; // 0xC0
	[CompilerGenerated]
	private float <Openness>k__BackingField; // 0xCC
	[CompilerGenerated]
	private bool <Moving>k__BackingField; // 0xD0
	private Mesh mesh; // 0xD8
	private float shownBottom; // 0xE0
	private AudioSource motor; // 0xE8
	private AudioSource beep; // 0xF0
	private MaterialPropertyBlock mpb; // 0xF8
	private bool beaconLit; // 0x100
	private static readonly int EmissionId; // 0x0
	[CompilerGenerated]
	private int <LastPressMs>k__BackingField; // 0x104
	public const float CatchUpSpeed = 1.8;
	private float shownOpenness; // 0x108
	private bool smoothShown; // 0x10C

	// Properties
	private float Wardraft.Effects.IImpactMarkCarrier.MarkPhase { get; }
	public DoorRecord Record { get; set; }
	public float Openness { get; set; }
	public bool Moving { get; set; }
	public float Bottom { get; }
	public bool FullyClosed { get; }
	public float CurtainZ { get; }
	public float CurtainHalfThick { get; }
	public float CurtainHalfWidth { get; }
	public int LastPressMs { get; set; }

	// Methods

	private float Wardraft.Effects.IImpactMarkCarrier.get_MarkPhase()
	{
		float fVar1;

		fVar1 = this._Openness_k__BackingField;
		if (fVar1 < 0.0) {
			fVar1 = 0.0;
		}
		return this.closedBottom + (this.openBottom - this.closedBottom) * fVar1;
	}

	private bool Wardraft.Effects.IImpactMarkCarrier.MarkShift(Vector3 worldAtHit, float phaseAtHit, out Vector3 shift)
	{
		UnityEngine_Transform_o *pUVar1;
		float fVar2;
		float fVar3;
		float fVar4;
		UnityEngine_Vector3_o UVar5;

		fVar3 = this.closedBottom;
		fVar4 = this.openBottom;
		fVar2 = this._Openness_k__BackingField;
		if (this._Openness_k__BackingField < 0.0) {
			fVar2 = 0.0;
		}
		pUVar1 = UnityEngine_Component.get_transform(this);
		if (pUVar1 != null) {
			fVar2 = (fVar3 + (fVar4 - fVar3) * fVar2) - phaseAtHit;
			UVar5 = UnityEngine_Transform.TransformVector(pUVar1,0.0,fVar2,0.0);
			shift.x = UVar5.x;
			shift.y = UVar5.y;
			shift.z = UVar5.z;
			pUVar1 = UnityEngine_Component.get_transform(this);
			if (pUVar1 != null) {
				UVar5 = UnityEngine_Transform.InverseTransformPoint(pUVar1,worldAtHit);
				return fVar2 + UVar5.y < this.height;
			}
		}
		ThrowNullReferenceException();
	}

	[CompilerGenerated]
	public DoorRecord get_Record()
	{
		return this._Record_k__BackingField;
	}

	[CompilerGenerated]
	private void set_Record(DoorRecord value)
	{
		undefined8 uVar1;

		uVar1 = value._0_8_;
		(this._Record_k__BackingField).targetOpen = (bool)(char)uVar1;
		*(int3 *)&(this._Record_k__BackingField).field_0x1 = (int3)((ulong)uVar1 >> 8);
		(this._Record_k__BackingField).startMs = (int)((ulong)uVar1 >> 0x20);
		(this._Record_k__BackingField).presser = value.presser;
		return;
	}

	[CompilerGenerated]
	public float get_Openness()
	{
		return this._Openness_k__BackingField;
	}

	[CompilerGenerated]
	private void set_Openness(float value)
	{
		this._Openness_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public bool get_Moving()
	{
		return this._Moving_k__BackingField;
	}

	[CompilerGenerated]
	private void set_Moving(bool value)
	{
		this._Moving_k__BackingField = value;
		return;
	}

	public float get_Bottom()
	{
		float fVar1;

		fVar1 = this._Openness_k__BackingField;
		if (fVar1 < 0.0) {
			fVar1 = 0.0;
		}
		return this.closedBottom + (this.openBottom - this.closedBottom) * fVar1;
	}

	public bool get_FullyClosed()
	{
		if (this._Moving_k__BackingField != false) {
			return false;
		}
		return ((this._Record_k__BackingField).targetOpen & 1U) == 0;
	}

	public float get_CurtainZ()
	{
		bool bVar1;
		UnityEngine_Transform_o *__this_00;
		MethodInfo *extraout_x1;
		UnityEngine_Object_o *x;
		float fVar2;
		UnityEngine_Vector3_o UVar3;

		x = this.curtain;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar1) {
			UVar3 = UnityEngine_Transform.get_localPosition(__this_00);
			fVar2 = UVar3.z;
		}
		else {
			fVar2 = -0.2;
		}
		return fVar2;
	}

	public float get_CurtainHalfThick()
	{
		return (this.shape).halfThick + 0.008;
	}

	public float get_CurtainHalfWidth()
	{
		return (this.shape).halfWidth;
	}

	private void Awake()
	{
		undefined1 auVar1 [12];
		bool bVar2;
		System_String_o *pSVar3;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		UnityEngine_Object_o *pUVar4;
		UnityEngine_Mesh_o *mesh;
		UnityEngine_Mesh_o **ppUVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		UnityEngine_Vector3_o value;
		Wardraft_Maps_RollDoorMesh_Shape_o WStack_100;
		undefined1 auStack_a8 [88];

		pUVar4 = this.curtain;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar2 = UnityEngine_Object.op_Inequality(pUVar4,null);
		if (!bVar2) {
		LAB_0283876c:
			fVar6 = this._Openness_k__BackingField;
			if (fVar6 < 0.0) {
				fVar6 = 0.0;
			}
			fVar6 = this.closedBottom + (this.openBottom - this.closedBottom) * fVar6;
			if (0.0005 <= ABS(fVar6 - this.shownBottom)) {
				this.shownBottom = fVar6;
				pUVar4 = this.mesh;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Object.op_Inequality(pUVar4,null);
				if (bVar2) {
					mesh = this.mesh;
					func_0x05699ae0(auStack_a8,&this.shape,0x58);
					fVar8 = this.closedBottom;
					if ((Wardraft_Maps_RollDoorMesh_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					method_00 = 0x58;
					func_0x05699ae0(&WStack_100,auStack_a8);
					Wardraft_Maps_RollDoorMesh.Build(mesh,&WStack_100,fVar6,fVar8,method_00);
				}
				pUVar4 = this.curtainCollider;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Object.op_Inequality(pUVar4,null);
				if (bVar2) {
					fVar10 = (this.shape).halfWidth;
					fVar9 = (this.shape).halfThick;
					fVar8 = (this.shape).top;
					if ((Wardraft_Maps_RollDoorMesh_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if (fVar8 <= fVar6 + 0.01) {
						fVar8 = fVar6 + 0.01;
					}
					if (this.curtainCollider != null) {
						auVar1._4_8_ = 0;
						auVar1._0_4_ = (fVar8 + fVar6) * 0.5;
						UnityEngine_BoxCollider.set_center(this.curtainCollider,(UnityEngine_Vector3_o)(auVar1 << 0x20));
						if (this.curtainCollider != null) {
							fVar7 = fVar8 - fVar6;
							if (fVar8 - fVar6 <= 0.01) {
								fVar7 = 0.01;
							}
							value.x = fVar10 + fVar10;
							fVar9 = fVar9 + 0.008;
							value.z = fVar9 + fVar9;
							value.y = fVar7;
							UnityEngine_BoxCollider.set_size(this.curtainCollider,value);
							return;
						}
					}
					ThrowNullReferenceException();
				}
			}
			return;
		}
		pUVar4 = func_0x02600c80(UnityEngine_Mesh_TypeInfo);
		UnityEngine_Mesh.ctor(pUVar4);
		pSVar3 = System_Int32.ToString((int)this + 0x20);
		pSVar3 = System_String.Concat("RollDoorCurtain_",pSVar3);
		if (pUVar4 != null) {
			UnityEngine_Object.set_name(pUVar4,pSVar3);
			ppUVar5 = &this.mesh;
			*ppUVar5 = pUVar4;
			func_0x026009b8(ppUVar5,pUVar4);
			if (*ppUVar5 != null) {
				UnityEngine_Mesh.MarkDynamic(*ppUVar5);
				if (this.curtain != null) {
					UnityEngine_MeshFilter.set_sharedMesh(this.curtain,*ppUVar5);
					goto LAB_0283876c;
				}
			}
		}
		ThrowNullReferenceException();
	}

	private void Start() { /* the decompiler could not read this method */ }

	private AudioSource MakeLoop(string name, Vector3 at, AudioClip clip, float maxDistance)
	{
		UnityEngine_GameObject_o *__this_00;
		UnityEngine_Transform_o *pUVar1;
		UnityEngine_Transform_o *parent;
		UnityEngine_AudioSource_o *__this_01;

		__this_00 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
		UnityEngine_GameObject.ctor(__this_00,name);
		if (__this_00 != null) {
			pUVar1 = UnityEngine_GameObject.get_transform(__this_00);
			parent = UnityEngine_Component.get_transform(this);
			if (pUVar1 != null) {
				UnityEngine_Transform.SetParent(pUVar1,parent,false);
				pUVar1 = UnityEngine_GameObject.get_transform(__this_00);
				if (pUVar1 != null) {
					UnityEngine_Transform.set_position(pUVar1,at);
					__this_01 =  UnityEngine_GameObject.AddComponent<object>(__this_00,  Method_UnityEngine_GameObject_AddComponent<AudioSource>__);
					if (__this_01 != null) {
						UnityEngine_AudioSource.set_playOnAwake(__this_01,false);
						UnityEngine_AudioSource.set_loop(__this_01,true);
						UnityEngine_AudioSource.set_clip(__this_01,clip);
						UnityEngine_AudioSource.set_spatialBlend(__this_01,1.0);
						UnityEngine_AudioSource.set_dopplerLevel(__this_01,0.0);
						UnityEngine_AudioSource.set_spread(__this_01,30.0);
						UnityEngine_AudioSource.set_rolloffMode(__this_01,0);
						UnityEngine_AudioSource.set_minDistance(__this_01,2.0);
						UnityEngine_AudioSource.set_maxDistance(__this_01,maxDistance);
						if ((Wardraft_Audio_AudioMix_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						Wardraft_Audio_AudioMix.Route(__this_01,5);
						return __this_01;
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	public float DurationMs(bool opening)
	{
		Wardraft_Maps_DoorSettings_o *pWVar1;
		float *pfVar2;
		float fVar3;

		pWVar1 = Wardraft_Maps_DoorSettings.Get(this);
		if (pWVar1 != null) {
			if (this.size == 1) {
				if (opening) {
					pfVar2 = &pWVar1.smallOpenSeconds;
				}
				else {
					pfVar2 = &pWVar1.smallCloseSeconds;
				}
			}
			else if (opening) {
				pfVar2 = &pWVar1.bigOpenSeconds;
			}
			else {
				pfVar2 = &pWVar1.bigCloseSeconds;
			}
			fVar3 = *pfVar2;
			if (*pfVar2 <= 0.1) {
				fVar3 = 0.1;
			}
			return fVar3 * 1000.0;
		}
		ThrowNullReferenceException();
	}

	public float ProgressAt(int nowMs)
	{
		long lVar1;
		long lVar2;
		float fVar3;
		float fVar4;

		lVar1._0_1_ = (this._Record_k__BackingField).targetOpen;
		lVar1._1_3_ = *(undefined3 *)&(this._Record_k__BackingField).field_0x1;
		lVar1._4_4_ = (this._Record_k__BackingField).startMs;
		lVar2 = (long)nowMs - (lVar1 >> 0x20);
		fVar4 = 0.0;
		if (0 < lVar2) {
			fVar3 = Wardraft_Maps_RollDoor.DurationMs(this,(bool)((undefined1)lVar1 & 1),method);
			fVar3 = (float)lVar2 / fVar3;
			fVar4 = 0.0;
			if ((0.0 <= fVar3) && (fVar4 = fVar3, 1.0 < fVar3)) {
				fVar4 = 1.0;
			}
		}
		return fVar4;
	}

	public bool IdleAt(int nowMs)
	{
		float fVar1;

		fVar1 = Wardraft_Maps_RollDoor.ProgressAt(this,nowMs,method);
		return 1.0 <= fVar1;
	}

	private float OpennessAt(int nowMs)
	{
		Wardraft_Maps_RollDoor_c *method_00;
		float fVar1;
		float fVar2;

		fVar1 = Wardraft_Maps_RollDoor.ProgressAt(this,nowMs,method);
		method_00 = Wardraft_Maps_RollDoor_TypeInfo;
		if ((Wardraft_Maps_RollDoor_TypeInfo._2).cctor_finished == 0) {
			method_00 = func_0x02600b6c();
		}
		fVar2 = Wardraft_Maps_RollDoor.Ease(fVar1,method_00);
		fVar1 = 1.0 - fVar2;
		if (((this._Record_k__BackingField).targetOpen & 1U) != 0) {
			fVar1 = fVar2;
		}
		return fVar1;
	}

	private static float Ease(float p)
	{
		Wardraft_Maps_DoorSettings_o *pWVar1;
		float fVar2;
		float fVar3;

		pWVar1 = Wardraft_Maps_DoorSettings.Get(method);
		if (pWVar1 != null) {
			fVar2 = pWVar1.ease;
			fVar3 = fVar2;
			if (1.0 < fVar2) {
				fVar3 = 1.0;
			}
			if (fVar2 < 0.0) {
				fVar3 = 0.0;
			}
			return (p * p * (3.0 - (p + p)) - p) * fVar3 + p;
		}
		ThrowNullReferenceException();
	}

	public int ReverseStartMs(bool newTargetOpen, int pressMs)
	{
		float fVar1;
		Wardraft_Maps_RollDoor_c *method_00;
		MethodInfo *method_01;
		int iVar2;
		float fVar3;
		float fVar4;
		double dVar5;
		float p;
		double dVar6;
		float fVar7;
		float fVar8;
		double dStack_58;

		method_01 = (ulong)(uint)pressMs;
		fVar3 = Wardraft_Maps_RollDoor.OpennessAt(this,pressMs,method_01);
		fVar7 = 1.0;
		fVar8 = 0.0;
		iVar2 = 0x18;
		if (!newTargetOpen) {
			fVar3 = 1.0 - fVar3;
		}
		do {
			method_00 = Wardraft_Maps_RollDoor_TypeInfo;
			if ((Wardraft_Maps_RollDoor_TypeInfo._2).cctor_finished == 0) {
				method_00 = func_0x02600b6c();
			}
			p = (fVar7 + fVar8) * 0.5;
			fVar4 = Wardraft_Maps_RollDoor.Ease(p,method_00);
			fVar1 = p;
			if (fVar3 <= fVar4) {
				fVar1 = fVar8;
				fVar7 = p;
			}
			fVar8 = fVar1;
			iVar2 = iVar2 + -1;
		} while (iVar2 != 0);
		fVar3 = Wardraft_Maps_RollDoor.DurationMs(this,newTargetOpen,method_01);
		fVar3 = (fVar7 + fVar8) * 0.5 * fVar3;
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		dVar6 = (double)fVar3;
		dVar5 = (double)func_0x05699b50(dVar6,&dStack_58);
		if (0.0 <= fVar3) {
			if (dVar5 != 0.5) {
				dStack_58 = (double)(long)(dVar6 + 0.5);
				goto LAB_02835610;
			}
			dVar5 = 1.0;
		}
		else {
			if (dVar5 != -0.5) {
				dStack_58 = (double)(long)(dVar6 + -0.5);
				goto LAB_02835610;
			}
			dVar5 = -1.0;
		}
		if (((long)dStack_58 & 1U) != 0) {
			dStack_58 = dStack_58 + dVar5;
		}
		LAB_02835610:
		iVar2 = -0x80000000;
		if (dStack_58 != INFINITY) {
			iVar2 = (int)dStack_58;
		}
		return pressMs - iVar2;
	}

	[CompilerGenerated]
	public int get_LastPressMs()
	{
		return this._LastPressMs_k__BackingField;
	}

	[CompilerGenerated]
	public void set_LastPressMs(int value)
	{
		this._LastPressMs_k__BackingField = value;
		return;
	}

	public void Apply(DoorRecord rec, int nowMs, bool live, bool smooth = False)
	{
		uint uVar1;
		bool bVar2;
		bool bVar3;
		MethodInfo *pMVar4;
		Wardraft_Maps_DoorSettings_o *pWVar5;
		undefined8 uVar6;
		MethodInfo *method_00;
		MethodInfo *method_01;
		System_Action_MapOpening__o *pSVar7;
		Wardraft_Maps_MapOpening_o *pWVar8;
		Wardraft_Audio_SoundSet_o *set;
		float fVar9;
		UnityEngine_Vector3_o position;

		pMVar4 = CONCAT44((int)((ulong)register0x00004010 >> 0x20),rec.presser);
		uVar6 = rec._0_8_;
		method_01 = (ulong)(uint)nowMs;
		(this._Record_k__BackingField).targetOpen = (bool)(char)uVar6;
		*(int3 *)&(this._Record_k__BackingField).field_0x1 = (int3)((ulong)uVar6 >> 8);
		(this._Record_k__BackingField).startMs = (int)((ulong)uVar6 >> 0x20);
		(this._Record_k__BackingField).presser = rec.presser;
		if (smooth) {
			bVar2 = 0x7f800000 < (uint)ABS(this.shownOpenness);
			this.smoothShown = !bVar2;
			if (bVar2) goto LAB_02835148;
		}
		else {
			this.smoothShown = false;
		LAB_02835148:
			this.shownOpenness = NAN;
		}
		fVar9 = Wardraft_Maps_RollDoor.ProgressAt(this,nowMs,pMVar4);
		pWVar8 = this.opening;
		bVar2 = fVar9 < 1.0;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Inequality(pWVar8,null);
		pMVar4 = (ulong)bVar3;
		if ((bVar3) && ((rec._0_4_ & 1) != 0 || bVar2)) {
			pWVar8 = this.opening;
			if (pWVar8 == null) goto LAB_028352b0;
			if (pWVar8.isOpen != true) {
				pSVar7 = pWVar8.OpenChanged;
				pWVar8.isOpen = true;
				if (pSVar7 != null) {
					pMVar4 =  (*(code *)pSVar7.invoke_impl)(pSVar7.method_code,pWVar8,pSVar7.method);
				}
			}
		}
		if (bVar2 && live) {
			pWVar5 = Wardraft_Maps_DoorSettings.Get(pMVar4);
			if (pWVar5 == null) goto LAB_028352b0;
			set = pWVar5.motorStart;
			position = Wardraft_Maps_RollDoor.SoundAt(this,method_00);
			Wardraft_Audio_SfxPool.Play(set,position,1.0,5);
		}
		this._Moving_k__BackingField = bVar2;
		Wardraft_Maps_RollDoor.Tick(this,nowMs,live,method_01);
		if (1.0 <= fVar9) {
			pWVar8 = this.opening;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(pWVar8,null);
			if (bVar2) {
				pWVar8 = this.opening;
				if (pWVar8 == null) {
		LAB_028352b0:
					ThrowNullReferenceException();
				}
				uVar1 = rec._0_4_ & 1;
				if (pWVar8.isOpen != uVar1) {
					pSVar7 = pWVar8.OpenChanged;
					pWVar8.isOpen = SUB41(uVar1,0);
					if (pSVar7 != null) {
						(*(code *)pSVar7.invoke_impl)(pSVar7.method_code,pWVar8,pSVar7.method);
						return;
					}
				}
			}
		}
		return;
	}

	private Vector3 SoundAt()
	{
		UnityEngine_Vector3_o UVar1;
		UnityEngine_Vector3_o UVar2;
		bool bVar3;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		UnityEngine_Transform_o *pUVar4;
		float fVar5;
		undefined8 unaff_d8;
		undefined8 uStack_40;
		float fStack_38;
		undefined4 uStack_30;
		float fStack_2c;
		float fStack_28;

		uStack_30 = (undefined4)unaff_d8;
		fStack_2c = (float)((ulong)unaff_d8 >> 0x20);
		pUVar4 = this.soundPoint;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar3 = UnityEngine_Object.op_Inequality(pUVar4,null);
		if (bVar3) {
			pUVar4 = this.soundPoint;
			if (pUVar4 != null) {
				fStack_28 = 0.0;
				uStack_30 = 0;
				fStack_2c = 0.0;
				if (pcRam0000000005e1b320 == (code *)0x0) {
					pcRam0000000005e1b320 = (code *)func_0x026009d0(&UNK_0118be61 /* constant table: int[] {1953066581, 1735279993, 778399337, 1851880020} */,0);
				}
				(*pcRam0000000005e1b320)(pUVar4,&uStack_30);
				UVar2.y = fStack_2c;
				UVar2.x = (float)uStack_30;
				UVar2.z = fStack_28;
				return UVar2;
			}
		}
		else {
			pUVar4 = UnityEngine_Component.get_transform(this);
			fVar5 = this.height;
			fStack_28 = Wardraft_Maps_RollDoor.get_CurtainZ(this,method_00);
			if (pUVar4 != null) {
				uStack_30 = 0;
				fStack_38 = 0.0;
				uStack_40 = 0;
				fStack_2c = fVar5;
				if (pcRam0000000005e1b3c0 == (code *)0x0) {
					pcRam0000000005e1b3c0 = (code *)func_0x026009d0(&UNK_011769b7 /* constant table: int[] {1953066581, 1735279993, 778399337, 1851880020} */,0);
				}
				(*pcRam0000000005e1b3c0)(pUVar4,&uStack_30,&uStack_40);
				UVar1.z = fStack_38;
				UVar1.x = (float)(undefined4)uStack_40;
				UVar1.y = (float)uStack_40._4_4_;
				return UVar1;
			}
		}
		ThrowNullReferenceException();
	}

	public void Tick(int nowMs, bool sounds = True)
	{
		long lVar1;
		long lVar2;
		long lVar3;
		long lVar4;
		uint uVar5;
		bool bVar6;
		bool bVar7;
		Wardraft_Maps_RollDoor_o *pWVar8;
		Wardraft_Maps_DoorSettings_o *pWVar9;
		UnityEngine_Transform_o *__this_00;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		ulong uVar10;
		System_Action_MapOpening__o *pSVar11;
		UnityEngine_Object_o *x;
		Wardraft_Audio_SoundSet_o *set;
		Wardraft_Maps_MapOpening_o *pWVar12;
		UnityEngine_AudioSource_o *a;
		UnityEngine_MaterialPropertyBlock_o *__this_01;
		UnityEngine_Renderer_array *pUVar13;
		ulong uVar14;
		float fVar15;
		float fVar16;
		float fVar17;
		float fVar18;
		UnityEngine_Vector3_o position;
		UnityEngine_Color_o value;

		method_02 = (ulong)sounds;
		pWVar8 = this;
		pWVar9 = Wardraft_Maps_DoorSettings.Get(pWVar8);
		fVar15 = Wardraft_Maps_RollDoor.OpennessAt(this,nowMs,method_02);
		fVar17 = fVar15;
		if (((uint)ABS(this.shownOpenness) < 0x7f800001) && (this.smoothShown != false)) {
			fVar17 = UnityEngine_Time.get_deltaTime();
			if (fVar17 <= 0.001) {
				fVar17 = 0.001;
			}
			fVar16 = Wardraft_Maps_RollDoor.DurationMs(this,(bool)((byte)*(undefined4 *)&this._Record_k__BackingField & 1), method_02);
			fVar18 = this.shownOpenness;
			fVar16 = (fVar17 * 1.8 * 1000.0) / fVar16;
			fVar17 = fVar16;
			if (fVar15 - fVar18 < 0.0) {
				fVar17 = -fVar16;
			}
			fVar17 = fVar18 + fVar17;
			if (ABS(fVar15 - fVar18) <= fVar16) {
				fVar17 = fVar15;
			}
		}
		this.shownOpenness = fVar17;
		this._Openness_k__BackingField = fVar17;
		fVar17 = Wardraft_Maps_RollDoor.ProgressAt(this,nowMs,method_02);
		if (1.0 <= fVar17) {
			bVar6 = 0.0005 < ABS(this.shownOpenness - fVar15);
		}
		else {
			bVar6 = true;
		}
		fVar17 = this._Openness_k__BackingField;
		if (fVar17 < 0.0) {
			fVar17 = 0.0;
		}
		Wardraft_Maps_RollDoor.ShowBottom(this,this.closedBottom + (this.openBottom - this.closedBottom) * fVar17, method_00);
		if ((!bVar6) && (this._Moving_k__BackingField != false)) {
			if ((sounds) && (((this._Record_k__BackingField).targetOpen & 1U) == 0)) {
				if (pWVar9 == null) goto LAB_02835dac;
				set = pWVar9.slam;
				__this_00 = UnityEngine_Component.get_transform(this);
				fVar15 = this.closedBottom;
				fVar17 = Wardraft_Maps_RollDoor.get_CurtainZ(this,method_01);
				if (__this_00 == null) goto LAB_02835dac;
				position = UnityEngine_Transform.TransformPoint(__this_00,0.0,fVar15 + 0.1,fVar17);
				Wardraft_Audio_SfxPool.Play(set,position,1.0,5);
			}
			pWVar12 = this.opening;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			method_02 = 0x0;
			bVar7 = UnityEngine_Object.op_Inequality(pWVar12,null);
			if (bVar7) {
				pWVar12 = this.opening;
				if (pWVar12 == null) goto LAB_02835dac;
				bVar7 = (bool)((this._Record_k__BackingField).targetOpen & 1);
				if (pWVar12.isOpen != bVar7) {
					pSVar11 = pWVar12.OpenChanged;
					pWVar12.isOpen = bVar7;
					if (pSVar11 != null) {
						method_02 = pSVar11.method;
						(*(code *)pSVar11.invoke_impl)(pSVar11.method_code);
					}
				}
			}
		}
		this._Moving_k__BackingField = bVar6;
		if (pWVar9 != null) {
			a = this.motor;
			fVar17 = 1.0;
			if (this.size == 1) {
				fVar17 = pWVar9.smallMotorPitch;
			}
			fVar15 = pWVar9.motorLoopVolume;
			if ((Wardraft_Maps_RollDoor_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Maps_RollDoor.Loop(a,bVar6,fVar15,fVar17,method_02);
			Wardraft_Maps_RollDoor.Loop(this.beep,bVar6,pWVar9.beepVolume,1.0,method_02);
			if (bVar6) {
				fVar15 = UnityEngine_Time.get_time();
				fVar15 = fVar15 * pWVar9.beaconFlashHz;
				fVar15 = fVar15 - (float)(int)fVar15;
				fVar17 = fVar15;
				if (1.0 < fVar15) {
					fVar17 = 1.0;
				}
				if (fVar15 < 0.0) {
					fVar17 = 0.0;
				}
				bVar6 = fVar17 < pWVar9.beaconDuty;
			}
			else {
				bVar6 = false;
			}
			if (this.beaconLit == bVar6) {
				return;
			}
			pWVar8 = this;
			this.beaconLit = bVar6;
			if (this.mpb != null) {
				pWVar9 = Wardraft_Maps_DoorSettings.Get(pWVar8);
				pUVar13 = this.beaconLenses;
				if (pUVar13 == null) {
		LAB_02838cbc:
					ThrowNullReferenceException();
				}
				bVar6 = bVar6 == false;
				lVar1 = 0x5c;
				if (bVar6) {
					lVar1 = 0x6c;
				}
				lVar2 = 0x60;
				if (bVar6) {
					lVar2 = 0x70;
				}
				lVar3 = 100;
				if (bVar6) {
					lVar3 = 0x74;
				}
				lVar4 = 0x68;
				if (bVar6) {
					lVar4 = 0x78;
				}
				if (0 < (int)pUVar13.Length) {
					uVar14 = 0;
					uVar10 = pUVar13.Length & 0xffffffff;
					do {
						x = pUVar13[uVar14];
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar6 = UnityEngine_Object.op_Equality(x,null);
						if (!bVar6) {
							if (x == null) goto LAB_02838cbc;
							UnityEngine_Renderer.GetPropertyBlock(x,this.mpb);
							__this_01 = this.mpb;
							if ((Wardraft_Maps_RollDoor_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							if ((pWVar9 == null) || (__this_01 == null)) goto LAB_02838cbc;
							value.a = *(undefined4 *)((long)&pWVar9.klass + lVar4);
							value.b = *(undefined4 *)((long)&pWVar9.klass + lVar3);
							value.g = *(undefined4 *)((long)&pWVar9.klass + lVar2);
							value.r = *(undefined4 *)((long)&pWVar9.klass + lVar1);
							UnityEngine_MaterialPropertyBlock.SetColor(__this_01,Wardraft_Maps_RollDoor.EmissionId,value);
							UnityEngine_Renderer.SetPropertyBlock(x,this.mpb);
						}
						uVar5 = (uint)pUVar13.Length;
						uVar10 = (ulong)uVar5;
						uVar14 = uVar14 + 1;
					} while ((long)uVar14 < (long)(int)uVar5);
				}
			}
			return;
		}
		LAB_02835dac:
		ThrowNullReferenceException();
	}

	private static void Loop(AudioSource a, bool on, float volume, float pitch)
	{
		bool bVar1;
		UnityEngine_AudioClip_o *pUVar2;
		float fVar3;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(a,null);
		if (!bVar1) {
			if (a == null) {
		LAB_028392d0:
				ThrowNullReferenceException();
			}
			pUVar2 = UnityEngine_AudioSource.get_clip(a);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar1 = UnityEngine_Object.op_Equality(pUVar2,null);
			if (!bVar1) {
				if (on) {
					UnityEngine_AudioSource.set_volume(a,volume);
					UnityEngine_AudioSource.set_pitch(a,pitch);
					bVar1 = UnityEngine_AudioSource.get_isPlaying(a);
					if (!bVar1) {
						pUVar2 = UnityEngine_AudioSource.get_clip(a);
						if (pUVar2 != null) {
							fVar3 = UnityEngine_AudioClip.get_length(pUVar2);
							fVar3 = UnityEngine_Random.Range(0.0,fVar3 * 0.9);
							UnityEngine_AudioSource.set_time(a,fVar3);
							if (pcRam0000000005e19728 == (code *)0x0) {
								pcRam0000000005e19728 = (code *)func_0x026009d0(&UNK_01168f44 /* constant table: int[] {1953066581, 1735279993, 778399337, 1768191297} */,0);
							}
							(*pcRam0000000005e19728)(a,0);
							return;
						}
						goto LAB_028392d0;
					}
				}
				else {
					bVar1 = UnityEngine_AudioSource.get_isPlaying(a);
					if (bVar1) {
						if (pcRam0000000005e19738 == (code *)0x0) {
							pcRam0000000005e19738 = (code *)func_0x026009d0(&UNK_01182f9d /* constant table: int[] {1953066581, 1735279993, 778399337, 1768191297} */,0);
						}
						(*pcRam0000000005e19738)(a,1);
						return;
					}
				}
			}
		}
		return;
	}

	private void SetBeacon(bool lit)
	{
		long lVar1;
		long lVar2;
		long lVar3;
		long lVar4;
		uint uVar5;
		bool bVar6;
		Wardraft_Maps_RollDoor_o *method_00;
		Wardraft_Maps_DoorSettings_o *pWVar7;
		ulong uVar8;
		UnityEngine_Object_o *x;
		UnityEngine_MaterialPropertyBlock_o *__this_00;
		UnityEngine_Renderer_array *pUVar9;
		ulong uVar10;
		UnityEngine_Color_o value;

		method_00 = this;
		this.beaconLit = lit;
		if (this.mpb != null) {
			pWVar7 = Wardraft_Maps_DoorSettings.Get(method_00);
			pUVar9 = this.beaconLenses;
			if (pUVar9 == null) {
		LAB_02838cbc:
				ThrowNullReferenceException();
			}
			lVar1 = 0x5c;
			if (!lit) {
				lVar1 = 0x6c;
			}
			lVar2 = 0x60;
			if (!lit) {
				lVar2 = 0x70;
			}
			lVar3 = 100;
			if (!lit) {
				lVar3 = 0x74;
			}
			lVar4 = 0x68;
			if (!lit) {
				lVar4 = 0x78;
			}
			if (0 < (int)pUVar9.Length) {
				uVar10 = 0;
				uVar8 = pUVar9.Length & 0xffffffff;
				do {
					x = pUVar9[uVar10];
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar6 = UnityEngine_Object.op_Equality(x,null);
					if (!bVar6) {
						if (x == null) goto LAB_02838cbc;
						UnityEngine_Renderer.GetPropertyBlock(x,this.mpb);
						__this_00 = this.mpb;
						if ((Wardraft_Maps_RollDoor_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						if ((pWVar7 == null) || (__this_00 == null)) goto LAB_02838cbc;
						value.a = *(undefined4 *)((long)&pWVar7.klass + lVar4);
						value.b = *(undefined4 *)((long)&pWVar7.klass + lVar3);
						value.g = *(undefined4 *)((long)&pWVar7.klass + lVar2);
						value.r = *(undefined4 *)((long)&pWVar7.klass + lVar1);
						UnityEngine_MaterialPropertyBlock.SetColor(__this_00,Wardraft_Maps_RollDoor.EmissionId,value);
						UnityEngine_Renderer.SetPropertyBlock(x,this.mpb);
					}
					uVar5 = (uint)pUVar9.Length;
					uVar8 = (ulong)uVar5;
					uVar10 = uVar10 + 1;
				} while ((long)uVar10 < (long)(int)uVar5);
			}
		}
		return;
	}

	private void ShowBottom(float bottom)
	{
		undefined1 auVar1 [12];
		bool bVar2;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		UnityEngine_Object_o *pUVar3;
		UnityEngine_Mesh_o *mesh;
		float fVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		UnityEngine_Vector3_o value;
		Wardraft_Maps_RollDoorMesh_Shape_o WStack_100;
		undefined1 auStack_a8 [88];

		if (0.0005 <= ABS(bottom - this.shownBottom)) {
			this.shownBottom = bottom;
			pUVar3 = this.mesh;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
			}
			bVar2 = UnityEngine_Object.op_Inequality(pUVar3,null);
			if (bVar2) {
				mesh = this.mesh;
				func_0x05699ae0(auStack_a8,&this.shape,0x58);
				fVar5 = this.closedBottom;
				if ((Wardraft_Maps_RollDoorMesh_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				method_00 = 0x58;
				func_0x05699ae0(&WStack_100,auStack_a8);
				Wardraft_Maps_RollDoorMesh.Build(mesh,&WStack_100,bottom,fVar5,method_00);
			}
			pUVar3 = this.curtainCollider;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(pUVar3,null);
			if (bVar2) {
				fVar7 = (this.shape).halfWidth;
				fVar6 = (this.shape).halfThick;
				fVar5 = (this.shape).top;
				if ((Wardraft_Maps_RollDoorMesh_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if (fVar5 <= bottom + 0.01) {
					fVar5 = bottom + 0.01;
				}
				if (this.curtainCollider != null) {
					auVar1._4_8_ = 0;
					auVar1._0_4_ = (fVar5 + bottom) * 0.5;
					UnityEngine_BoxCollider.set_center(this.curtainCollider,(UnityEngine_Vector3_o)(auVar1 << 0x20));
					if (this.curtainCollider != null) {
						fVar4 = fVar5 - bottom;
						if (fVar5 - bottom <= 0.01) {
							fVar4 = 0.01;
						}
						value.x = fVar7 + fVar7;
						fVar6 = fVar6 + 0.008;
						value.z = fVar6 + fVar6;
						value.y = fVar4;
						UnityEngine_BoxCollider.set_size(this.curtainCollider,value);
						return;
					}
				}
				ThrowNullReferenceException();
			}
		}
		return;
	}

	public float TopUnderDoor(Vector3 worldCenter, float radius)
	{
		UnityEngine_Transform_o *__this_00;
		MethodInfo *method_00;
		float fVar1;
		float fVar2;
		UnityEngine_Vector3_o UVar3;

		__this_00 = UnityEngine_Component.get_transform(this);
		if (__this_00 != null) {
			UVar3 = UnityEngine_Transform.InverseTransformPoint(__this_00,worldCenter);
			fVar1 = (this.shape).halfThick;
			fVar2 = Wardraft_Maps_RollDoor.get_CurtainZ(this,method_00);
			fVar1 = ABS(UVar3.z - fVar2) - (fVar1 + 0.008);
			fVar2 = ABS(UVar3.x) - (this.shape).halfWidth;
			if (fVar1 <= 0.0) {
				fVar1 = 0.0;
			}
			if (fVar2 <= 0.0) {
				fVar2 = 0.0;
			}
			fVar1 = fVar2 * fVar2 + fVar1 * fVar1;
			fVar2 = UVar3.y + SQRT(radius * radius - fVar1);
			if (radius * radius <= fVar1) {
				fVar2 = NAN;
			}
			return fVar2;
		}
		ThrowNullReferenceException();
	}

	public bool CrushesSphere(Vector3 worldCenter, float radius, float depth, float groundY)
	{
		UnityEngine_Transform_o *pUVar1;
		MethodInfo *method_00;
		float fVar2;
		float fVar3;
		UnityEngine_Vector3_o UVar4;
		UnityEngine_Vector3_o UVar5;

		UVar5.z = worldCenter.z;
		UVar5.x = worldCenter.x;
		if (((this._Moving_k__BackingField == false) || (((this._Record_k__BackingField).targetOpen & 1U) != 0)) || (0x7f800000 < (uint)ABS(groundY))) {
			return false;
		}
		pUVar1 = UnityEngine_Component.get_transform(this);
		if (pUVar1 != null) {
			UVar4 = UnityEngine_Transform.InverseTransformPoint(pUVar1,worldCenter);
			fVar2 = this._Openness_k__BackingField;
			fVar3 = fVar2;
			if (1.0 < fVar2) {
				fVar3 = 1.0;
			}
			if (fVar2 < 0.0) {
				fVar3 = 0.0;
			}
			if ((this.shape).halfWidth < ABS(UVar4.x)) {
				return false;
			}
			fVar3 = this.closedBottom + (this.openBottom - this.closedBottom) * fVar3;
			if (fVar3 <= UVar4.y) {
				return false;
			}
			pUVar1 = UnityEngine_Component.get_transform(this);
			if (pUVar1 != null) {
				UVar5.y = groundY;
				UVar5 = UnityEngine_Transform.InverseTransformPoint(pUVar1,UVar5);
				if (fVar3 <= UVar5.y) {
					return false;
				}
				fVar2 = Wardraft_Maps_RollDoor.TopUnderDoor(this,worldCenter,radius,method_00);
				if (0x7f800000 < (uint)ABS(fVar2)) {
					return false;
				}
				return fVar3 <= fVar2 - depth;
			}
		}
		ThrowNullReferenceException();
	}

	public bool InColumn(Vector3 world, float margin)
	{
		bool bVar1;
		UnityEngine_Transform_o *__this_00;
		MethodInfo *method_00;
		float fVar2;
		UnityEngine_Vector3_o UVar3;

		__this_00 = UnityEngine_Component.get_transform(this);
		if (__this_00 != null) {
			UVar3 = UnityEngine_Transform.InverseTransformPoint(__this_00,world);
			if ((((this.shape).halfWidth + margin <= ABS(UVar3.x)) || (fVar2 = Wardraft_Maps_RollDoor.get_CurtainZ(this,method_00), (this.shape).halfThick + 0.008 + margin <= ABS(UVar3.z - fVar2))) || ((this.shape).top + margin <= UVar3.y)) {
				bVar1 = false;
			}
			else {
				bVar1 = this.closedBottom + -0.5 < UVar3.y;
			}
			return bVar1;
		}
		ThrowNullReferenceException();
	}

	public Vector3 LocalToWorld(Vector3 l)
	{
		UnityEngine_Vector3_o UVar1;
		UnityEngine_Transform_o *pUVar2;
		undefined8 uStack_40;
		float fStack_38;
		float fStack_30;
		float fStack_2c;
		float fStack_28;

		pUVar2 = UnityEngine_Component.get_transform(this);
		if (pUVar2 != null) {
			fStack_38 = 0.0;
			uStack_40 = 0;
			fStack_30 = l.x;
			fStack_2c = l.y;
			fStack_28 = l.z;
			if (pcRam0000000005e1b3c0 == (code *)0x0) {
				pcRam0000000005e1b3c0 = (code *)func_0x026009d0(&UNK_011769b7 /* constant table: int[] {1953066581, 1735279993, 778399337, 1851880020} */,0);
			}
			(*pcRam0000000005e1b3c0)(pUVar2,&fStack_30,&uStack_40);
			UVar1.z = fStack_38;
			UVar1.x = (float)(undefined4)uStack_40;
			UVar1.y = (float)uStack_40._4_4_;
			return UVar1;
		}
		ThrowNullReferenceException();
	}

	public Vector3 WorldToLocal(Vector3 w)
	{
		UnityEngine_Vector3_o UVar1;
		UnityEngine_Transform_o *pUVar2;
		undefined8 uStack_40;
		float fStack_38;
		float fStack_30;
		float fStack_2c;
		float fStack_28;

		pUVar2 = UnityEngine_Component.get_transform(this);
		if (pUVar2 != null) {
			fStack_38 = 0.0;
			uStack_40 = 0;
			fStack_30 = w.x;
			fStack_2c = w.y;
			fStack_28 = w.z;
			if (pcRam0000000005e1b3c8 == (code *)0x0) {
				pcRam0000000005e1b3c8 = (code *)func_0x026009d0(&UNK_0118a6cb /* constant table: int[] {1953066581, 1735279993, 778399337, 1851880020} */,0);
			}
			(*pcRam0000000005e1b3c8)(pUVar2,&fStack_30,&uStack_40);
			UVar1.z = fStack_38;
			UVar1.x = (float)(undefined4)uStack_40;
			UVar1.y = (float)uStack_40._4_4_;
			return UVar1;
		}
		ThrowNullReferenceException();
	}

	private void OnDestroy()
	{
		bool bVar1;
		MethodInfo *extraout_x1;
		UnityEngine_Mesh_o *pUVar2;
		UnityEngine_Object_o *x;

		x = this.mesh;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar1) {
			pUVar2 = this.mesh;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (pcRam0000000005e1af70 == (code *)0x0) {
				pcRam0000000005e1af70 = (code *)func_0x026009d0(&UNK_0117b31e /* constant table: int[] {1953066581, 1735279993, 778399337, 1701470799} */);
			}
			(*pcRam0000000005e1af70)(0,pUVar2);
			return;
		}
		return;
	}

	public void .ctor()
	{
		UnityEngine_Renderer_array *pUVar1;
		Wardraft_Maps_DoorButton_array *pWVar2;
		undefined8 uVar3;

		uVar3 = NEON_fmov(0x40800000,4);
		this.width = (float)(int)uVar3;
		this.height = (float)(int)((ulong)uVar3 >> 0x20);
		this.openBottom = 4.1;
		pUVar1 = func_0x02600adc(UnityEngine_Renderer___TypeInfo,0);
		this.beaconLenses = pUVar1;
		func_0x026009b8();
		pWVar2 = func_0x02600adc(Wardraft_Maps_DoorButton___TypeInfo,0);
		this.buttons = pWVar2;
		func_0x026009b8();
		(this._Record_k__BackingField).targetOpen = true;
		*(undefined3 *)&(this._Record_k__BackingField).field_0x1 = 0;
		(this._Record_k__BackingField).startMs = -0x40000000;
		*(undefined8 *)&(this._Record_k__BackingField).presser = 0x3f80000000000000;
		this.shownBottom = NAN;
		this._LastPressMs_k__BackingField = -0x40000000;
		this.shownOpenness = NAN;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}

	private static void .cctor()
	{
		int iVar1;

		iVar1 = UnityEngine_Shader.PropertyToID("_EmissionColor");
		Wardraft_Maps_RollDoor.EmissionId = iVar1;
		return;
	}
}

