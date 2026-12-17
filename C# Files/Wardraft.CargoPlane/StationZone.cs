// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.CargoPlane
public sealed class StationZone : MonoBehaviour // TypeDefIndex: 352
{
	// Fields
	public Vector2 size; // 0x20
	public Vector2 heightRange; // 0x28
	public float grace; // 0x30
	public Renderer surface; // 0x38
	[CompilerGenerated]
	private bool <On>k__BackingField; // 0x40
	public static Nullable<bool> TestOn; // 0x0
	private float offSince; // 0x44
	private float flashAt; // 0x48
	private float shownFlash; // 0x4C
	private MaterialPropertyBlock mpb; // 0x50
	private static readonly int FlashId; // 0x4
	private static readonly List<StationZone> zones; // 0x8

	// Properties
	public bool On { get; set; }

	// Methods

	[CompilerGenerated]
	public bool get_On()
	{
		return this._On_k__BackingField;
	}

	[CompilerGenerated]
	private void set_On(bool value)
	{
		this._On_k__BackingField = value;
		return;
	}

	public bool Contains(Vector3 world)
	{
		bool bVar1;
		UnityEngine_Transform_o *__this_00;
		UnityEngine_Vector3_o UVar2;

		__this_00 = UnityEngine_Component.get_transform(this);
		if (__this_00 != null) {
			UVar2 = UnityEngine_Transform.InverseTransformPoint(__this_00,world);
			if ((((this.size).x * 0.5 < ABS(UVar2.x)) || ((this.size).y * 0.5 < ABS(UVar2.z))) || (UVar2.y < (this.heightRange).x)) {
				bVar1 = false;
			}
			else {
				bVar1 = UVar2.y <= (this.heightRange).y;
			}
			return bVar1;
		}
		ThrowNullReferenceException();
	}

	public void Flash()
	{
		float fVar1;

		fVar1 = UnityEngine_Time.get_unscaledTime();
		this.flashAt = fVar1;
		return;
	}

	private void Start()
	{
		bool bVar1;
		UnityEngine_MaterialPropertyBlock_o *pUVar2;
		UnityEngine_Renderer_o *pUVar3;
		MethodInfo *extraout_x1;
		UnityEngine_Object_o *x;

		pUVar2 =  func_0x02600c80(UnityEngine_MaterialPropertyBlock_TypeInfo,method);
		UnityEngine_MaterialPropertyBlock.ctor(pUVar2);
		this.mpb = pUVar2;
		func_0x026009b8(&this.mpb,pUVar2);
		this.shownFlash = 0.0;
		x = this.surface;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(x,null);
		if ((!bVar1) && (this.mpb != null)) {
			UnityEngine_MaterialPropertyBlock.Clear(this.mpb);
			pUVar2 = this.mpb;
			if ((Wardraft_CargoPlane_StationZone_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (pUVar2 != null) {
				UnityEngine_MaterialPropertyBlock.SetFloat(pUVar2,Wardraft_CargoPlane_StationZone.FlashId,0.0);
				pUVar3 = this.surface;
				if (pUVar3 != null) {
					pUVar2 = this.mpb;
					if (pcRam0000000005e1a1c0 == (code *)0x0) {
						pcRam0000000005e1a1c0 = (code *)func_0x026009d0(&UNK_01165df3 /* constant table: int[] {1953066581, 1735279993, 778399337, 1684956498} */);
					}
					(*pcRam0000000005e1a1c0)(pUVar3,pUVar2);
					return;
				}
			}
			ThrowNullReferenceException();
		}
		return;
	}

	private static bool InAnyZone(Vector3 feet)
	{
		int iVar1;
		bool bVar2;
		UnityEngine_Object_o *x;
		Wardraft_CargoPlane_StationZone_o *this;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;
		System_Collections_Generic_List_object__o *pSVar3;
		UnityEngine_Vector3_StaticFields *pUVar4;
		int index;
		UnityEngine_Vector3_o world;

		index = 0;
		while( true ) {
			if ((Wardraft_CargoPlane_StationZone_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar3 =  Wardraft_CargoPlane_StationZone.zones;
			if (pSVar3 == null) goto LAB_026fabc4;
			iVar1 = pSVar3._size;
			if (iVar1 <= index) break;
			if ((Wardraft_CargoPlane_StationZone_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pSVar3 =  Wardraft_CargoPlane_StationZone.zones;
				if (pSVar3 == null) goto LAB_026fabc4;
			}
			x =  System_Collections_Generic_List<object>.get_Item(pSVar3,index,  Method_System_Collections_Generic_List<StationZone>_get_Item__);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar2 = UnityEngine_Object.op_Inequality(x,null);
			if (bVar2) {
				if ((Wardraft_CargoPlane_StationZone_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar3 =  Wardraft_CargoPlane_StationZone.zones;
				if (pSVar3 == null) {
		LAB_026fabc4:
					ThrowNullReferenceException();
				}
				this =  System_Collections_Generic_List<object>.get_Item(pSVar3,index,  Method_System_Collections_Generic_List<StationZone>_get_Item__);
				method_00 = extraout_x1;
				if (this == null) goto LAB_026fabc4;
				pUVar4 = UnityEngine_Vector3_TypeInfo.static_fields;
				world.z = feet.z + (pUVar4.upVector).z * 1.5;
				world.y = feet.y + (pUVar4.upVector).y * 1.5;
				world.x = feet.x + (pUVar4.upVector).x * 1.5;
				bVar2 = Wardraft_CargoPlane_StationZone.Contains(this,world,method_00);
				if (bVar2) break;
			}
			index = index + 1;
		}
		return index < iVar1;
	}

	private void OnEnable()
	{
		ulong *puVar1;
		uint uVar2;
		char cVar3;
		MethodInfo *pMVar4;
		bool bVar5;
		System_Func_Vector3__bool__o **ppSVar6;
		System_Collections_Generic_List_object__o *pSVar7;
		System_Func_Vector3__bool__o *__this_00;
		MethodInfo *extraout_x1;
		System_Object_array *pSVar8;

		if ((Wardraft_CargoPlane_StationZone_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_StationZone_TypeInfo,method);
		}
		pSVar7 =  Wardraft_CargoPlane_StationZone.zones;
		if (pSVar7 == null) goto LAB_026fad54;
		bVar5 = System_Collections_Generic_List<object>.Contains(pSVar7,this,  Method_System_Collections_Generic_List<StationZone>_Contains__);
		if (!bVar5) {
			if ((Wardraft_CargoPlane_StationZone_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pMVar4 = Method_System_Collections_Generic_List<StationZone>_Add__;
			pSVar7 =  Wardraft_CargoPlane_StationZone.zones;
			if (pSVar7 == null) {
		LAB_026fad54:
				ThrowNullReferenceException();
			}
			pSVar8 = pSVar7._items;
			pSVar7._version = pSVar7._version + 1;
			if (pSVar8 == null) goto LAB_026fad54;
			uVar2 = pSVar7._size;
			if (uVar2 < (uint)pSVar8.Length) {
				pSVar7._size = uVar2 + 1;
				ppSVar6 = (System_Func_Vector3__bool__o **)(pSVar8.m_Items + (int)uVar2);
				*ppSVar6 = this;
				goto code_r0x026009b8;
			}
			System_Collections_Generic_List<object>.AddWithResize(pSVar7,this, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar4 + 0x20) + 0xc0) + 0x70));
		}
		__this_00 = func_0x02600c80(System_Func<Vector3,_bool>_TypeInfo);
		System_Func<Vector3,_bool>.ctor(__this_00,0x0, (longlong)Method_Wardraft_CargoPlane_StationZone_InAnyZone__,null);
		if ((Wardraft_Combat_SpawnPoint_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		ppSVar6 = &Wardraft_Combat_SpawnPoint.Blocked;
		*ppSVar6 = __this_00;
		code_r0x026009b8:
		if (iRam0000000006032b30 != 0) {
			puVar1 = (ulong *)(((ulong)ppSVar6 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
			do {
				cVar3 = '\x01';
				bVar5 = (bool)ExclusiveMonitorPass(puVar1,0x10);
				if (bVar5) {
					*puVar1 = *puVar1 | 1L << ((ulong)ppSVar6 >> 0xc & 0x3f);
					cVar3 = ExclusiveMonitorsStatus();
				}
			} while (cVar3 != '\0');
		}
		return;
	}

	private void OnDisable()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		System_Collections_Generic_List_object__o *__this_00;
		System_Func_Vector3__bool__o *__this_01;
		System_Func_Vector3__bool__o **ppSVar4;
		MethodInfo *extraout_x1;
		System_Collections_Generic_List_StationZone__o *pSVar5;
		System_Func_Vector3__bool__o *d1;

		this._On_k__BackingField = false;
		this.offSince = -1.0;
		if ((Wardraft_CargoPlane_StationZone_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_StationZone_TypeInfo,method);
		}
		__this_00 =  Wardraft_CargoPlane_StationZone.zones;
		bVar3 = false;
		if (__this_00 != null) {
			bVar3 = System_Collections_Generic_List<object>.Remove(__this_00,this,  Method_System_Collections_Generic_List<StationZone>_Remove__);
			pSVar5 = Wardraft_CargoPlane_StationZone.zones;
			if (pSVar5 != null) {
				if (pSVar5._size == 0) {
					if ((Wardraft_Combat_SpawnPoint_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					d1 = Wardraft_Combat_SpawnPoint.Blocked;
					__this_01 =  func_0x02600c80(System_Func<Vector3,_bool>_TypeInfo);
					System_Func<Vector3,_bool>.ctor(__this_01,0x0, (longlong)Method_Wardraft_CargoPlane_StationZone_InAnyZone__, 0x0);
					bVar3 = System_Delegate.op_Equality(d1,__this_01);
					if (bVar3) {
						if ((Wardraft_Combat_SpawnPoint_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						ppSVar4 = &Wardraft_Combat_SpawnPoint.Blocked;
						*ppSVar4 = 0x0;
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
				return;
			}
		}
		ThrowNullReferenceException(bVar3);
	}

	private void Update()
	{
		System_Nullable_bool__o SVar1;
		bool bVar2;
		UnityEngine_Renderer_o *pUVar3;
		UnityEngine_Camera_o *x;
		UnityEngine_Transform_o *__this_00;
		MethodInfo *method_00;
		UnityEngine_Object_o *x_00;
		UnityEngine_MaterialPropertyBlock_o *pUVar4;
		float fVar5;
		float fVar6;
		UnityEngine_Vector3_o world;

		x = UnityEngine_Camera.get_main();
		if ((Wardraft_CargoPlane_StationZone_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_StationZone_TypeInfo);
		}
		SVar1 = Wardraft_CargoPlane_StationZone.TestOn;
		if (((ushort)SVar1 & 0xff) == 0) {
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(x,null);
			if (bVar2) {
				world = UnityEngine_Transform.get_position(__this_00);
				bVar2 = Wardraft_CargoPlane_StationZone.Contains(this,world,method_00);
				fVar5 = UnityEngine_Time.get_unscaledTime();
				if (bVar2) goto LAB_026fafc4;
			}
			else {
				fVar5 = UnityEngine_Time.get_unscaledTime();
			}
		}
		else {
			fVar5 = UnityEngine_Time.get_unscaledTime();
			if (0xff < (ushort)SVar1) {
		LAB_026fafc4:
				this.offSince = -1.0;
				this._On_k__BackingField = true;
				goto LAB_026fb018;
			}
		}
		if (this._On_k__BackingField != false) {
			if (0.0 <= this.offSince) {
				if (this.grace <= fVar5 - this.offSince) {
					this.offSince = -1.0;
					this._On_k__BackingField = false;
				}
			}
			else {
				this.offSince = fVar5;
			}
		}
		LAB_026fb018:
		fVar5 = fVar5 - this.flashAt;
		fVar6 = fVar5 / -0.35 + 1.0;
		if (fVar6 < 0.0) {
			fVar6 = 0.0;
		}
		fVar5 = (float)func_0x05699af0(fVar5 * 40.0);
		fVar6 = fVar6 * (ABS(fVar5) * 0.4 + 0.6);
		if (ABS(fVar6 - this.shownFlash) <= 0.003) {
			return;
		}
		this.shownFlash = fVar6;
		x_00 = this.surface;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Equality(x_00,null);
		if ((!bVar2) && (this.mpb != null)) {
			UnityEngine_MaterialPropertyBlock.Clear(this.mpb);
			pUVar4 = this.mpb;
			if ((Wardraft_CargoPlane_StationZone_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (pUVar4 != null) {
				UnityEngine_MaterialPropertyBlock.SetFloat(pUVar4,Wardraft_CargoPlane_StationZone.FlashId,fVar6);
				pUVar3 = this.surface;
				if (pUVar3 != null) {
					pUVar4 = this.mpb;
					if (pcRam0000000005e1a1c0 == (code *)0x0) {
						pcRam0000000005e1a1c0 = (code *)func_0x026009d0(&UNK_01165df3 /* constant table: int[] {1953066581, 1735279993, 778399337, 1684956498} */);
					}
					(*pcRam0000000005e1a1c0)(pUVar3,pUVar4);
					return;
				}
			}
			ThrowNullReferenceException();
		}
		return;
	}

	private void Apply(float f)
	{
		bool bVar1;
		UnityEngine_Renderer_o *pUVar2;
		MethodInfo *extraout_x1;
		UnityEngine_Object_o *x;
		UnityEngine_MaterialPropertyBlock_o *pUVar3;

		this.shownFlash = f;
		x = this.surface;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Equality(x,null);
		if ((!bVar1) && (this.mpb != null)) {
			UnityEngine_MaterialPropertyBlock.Clear(this.mpb);
			pUVar3 = this.mpb;
			if ((Wardraft_CargoPlane_StationZone_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (pUVar3 != null) {
				UnityEngine_MaterialPropertyBlock.SetFloat(pUVar3,Wardraft_CargoPlane_StationZone.FlashId,f);
				pUVar2 = this.surface;
				if (pUVar2 != null) {
					pUVar3 = this.mpb;
					if (pcRam0000000005e1a1c0 == (code *)0x0) {
						pcRam0000000005e1a1c0 = (code *)func_0x026009d0(&UNK_01165df3 /* constant table: int[] {1953066581, 1735279993, 778399337, 1684956498} */);
					}
					(*pcRam0000000005e1a1c0)(pUVar2,pUVar3);
					return;
				}
			}
			ThrowNullReferenceException();
		}
		return;
	}

	public void .ctor()
	{
		this.grace = 0.4;
		(this.heightRange).x = -0.5;
		(this.heightRange).y = 4.0;
		(this.size).x = 0.8;
		(this.size).y = 1.0;
		this.offSince = -1.0;
		this.flashAt = -10.0;
		this.shownFlash = -1.0;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}

	private static void .cctor()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		int iVar4;
		System_Collections_Generic_List_object__o *this;
		System_Collections_Generic_List_StationZone__o **ppSVar5;

		iVar4 = UnityEngine_Shader.PropertyToID("_Flash");
		Wardraft_CargoPlane_StationZone.FlashId = iVar4;
		this =  func_0x02600c80(System_Collections_Generic_List<StationZone>_TypeInfo);
		System_Collections_Generic_List<object>.ctor(this, Method_System_Collections_Generic_List<StationZone>__ctor__);
		ppSVar5 = &Wardraft_CargoPlane_StationZone.zones;
		*ppSVar5 = this;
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

