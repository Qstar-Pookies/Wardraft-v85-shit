// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
public sealed class BundleTabletPreview.Spec // TypeDefIndex: 384
{
	// Fields
	public string key; // 0x10
	public BundleTablet.SlotKind kind; // 0x18
	public string[] ids; // 0x20

	// Methods

	public void .ctor()
	{
		return;
	}
}

// Namespace: 
private sealed class BundleTabletPreview.Copy // TypeDefIndex: 385
{
	// Fields
	public GameObject go; // 0x10
	public Renderer[] renderers; // 0x18
	public float scale; // 0x20
	public float radius; // 0x24
	public Vector3 centre; // 0x28
	public float halfHeight; // 0x34
	public float yOffset; // 0x38
	public Quaternion baseRot; // 0x3C
	public CosmeticWearer wearer; // 0x50
	public int mask; // 0x58
	public int outfit; // 0x5C
	public bool warm; // 0x60

	// Properties
	public bool Ready { get; }

	// Methods

	public bool get_Ready()
	{
		bool bVar1;
		byte bVar2;
		MethodInfo *extraout_x1;
		UnityEngine_Material_o *pUVar3;
		Wardraft_Cosmetics_CosmeticWearer_o *x;
		UnityEngine_Object_o *x_00;

		x = this.wearer;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Equality(x,null);
		if (!bVar1) {
			if (0 < this.mask) {
				if (this.wearer == null) goto LAB_0272ed78;
				x_00 = this.wearer.maskMat;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Inequality(x_00,null);
				if (!bVar1) {
					return false;
				}
			}
			if (0 < this.outfit) {
				if (this.wearer != null) {
					pUVar3 = this.wearer.outfitMat;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar2 = FUN_0546718c(pUVar3,0);
					return (bool)(~bVar2 & 1);
				}
		LAB_0272ed78:
				ThrowNullReferenceException();
			}
		}
		return true;
	}

	public void .ctor()
	{
		this.mask = -1;
		this.outfit = -1;
		return;
	}
}

// Namespace: Wardraft.CargoPlane.Shop
public sealed class BundleTabletPreview // TypeDefIndex: 386
{
	// Fields
	public const int StudioLayer = 25;
	public const int PreviewLayer = 25;
	private static readonly Vector3 StudioOrigin; // 0x0
	public static int TextureSize; // 0xC
	public static int Msaa; // 0x10
	private const float CameraDistance = 1.6;
	private static Transform studio; // 0x18
	private static Camera cam; // 0x20
	private static RenderTexture scratch; // 0x28
	private static int studioCount; // 0x30
	private readonly Transform pivot; // 0x10
	private readonly Vector2 heroSize; // 0x18
	private readonly Dictionary<string, BundleTabletPreview.Copy> copies; // 0x20
	private readonly List<BundleTabletPreview.Spec> queue; // 0x28
	private BundleTabletPreview.Copy shown; // 0x30
	private string wantedKey; // 0x38
	public const float AutoSpinDegPerSec = 21;
	public const float RestYaw = -30;
	private float userYaw; // 0x40
	private float vel; // 0x44
	private float lastTouch; // 0x48
	private float shownAt; // 0x4C
	private double lastClock; // 0x50
	[CompilerGenerated]
	private float <LastRenderYaw>k__BackingField; // 0x58
	private bool dragging; // 0x5C
	private bool cleared; // 0x5D
	private Light key; // 0x60
	private Light fill; // 0x68
	private Light rim; // 0x70
	private RenderTexture rt; // 0x78
	private RenderTexture rtFar; // 0x80
	private RenderTexture lastTarget; // 0x88
	private static Mesh bakeMesh; // 0x38
	[CompilerGenerated]
	private string <ShownKey>k__BackingField; // 0x90
	[CompilerGenerated]
	private bool <Awake>k__BackingField; // 0x98
	[CompilerGenerated]
	private bool <HasPicture>k__BackingField; // 0x99
	[CompilerGenerated]
	private int <Renders>k__BackingField; // 0x9C
	public static Nullable<float> FreezeYaw; // 0x40
	public static Quaternion KnifeUp; // 0x48

	// Properties
	public static float ClockYaw { get; }
	private float yaw { get; }
	public float LastRenderYaw { get; set; }
	public string ShownKey { get; set; }
	public float Yaw { get; }
	public int CopyCount { get; }
	public bool Awake { get; set; }
	public RenderTexture Texture { get; }
	public bool HasPicture { get; set; }
	public int Renders { get; set; }

	// Methods

	public static float get_ClockYaw()
	{
		double dVar1;

		dVar1 = UnityEngine_Time.get_unscaledTimeAsDouble();
		dVar1 = (double)FUN_05699bd0(dVar1 * 21.0,0x4076800000000000);
		return (float)dVar1;
	}

	private float get_yaw()
	{
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		float fVar1;
		float fVar2;
		double dVar3;

		if ((Wardraft_CargoPlane_Shop_BundleTabletPreview_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_Shop_BundleTabletPreview_TypeInfo,method);
			method = extraout_x1_00;
		}
		if ((Wardraft_CargoPlane_Shop_BundleTabletPreview.FreezeYaw).hasValue == false) {
			if ((Wardraft_CargoPlane_Shop_BundleTabletPreview_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_CargoPlane_Shop_BundleTabletPreview_TypeInfo,method);
			}
			dVar3 = UnityEngine_Time.get_unscaledTimeAsDouble();
			dVar3 = (double)FUN_05699bd0(dVar3 * 21.0,0x4076800000000000);
			fVar2 = this.userYaw + (float)dVar3 + -30.0;
			fVar2 = fVar2 - (float)(int)(fVar2 / 360.0) * 360.0;
			fVar1 = fVar2;
			if (360.0 < fVar2) {
				fVar1 = 360.0;
			}
			if (fVar2 < 0.0) {
				fVar1 = 0.0;
			}
		}
		else {
			fVar1 = (Wardraft_CargoPlane_Shop_BundleTabletPreview.FreezeYaw).value;
		}
		return fVar1;
	}

	[CompilerGenerated]
	public float get_LastRenderYaw()
	{
		return this._LastRenderYaw_k__BackingField;
	}

	[CompilerGenerated]
	private void set_LastRenderYaw(float value)
	{
		this._LastRenderYaw_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public string get_ShownKey()
	{
		return this._ShownKey_k__BackingField;
	}

	[CompilerGenerated]
	private void set_ShownKey(string value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		System_String_o **ppSVar4;

		ppSVar4 = &this._ShownKey_k__BackingField;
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

	public float get_Yaw()
	{
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		float fVar1;
		float fVar2;
		double dVar3;

		if ((Wardraft_CargoPlane_Shop_BundleTabletPreview_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_Shop_BundleTabletPreview_TypeInfo,method);
			method = extraout_x1_00;
		}
		if ((Wardraft_CargoPlane_Shop_BundleTabletPreview.FreezeYaw).hasValue == false) {
			if ((Wardraft_CargoPlane_Shop_BundleTabletPreview_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_CargoPlane_Shop_BundleTabletPreview_TypeInfo,method);
			}
			dVar3 = UnityEngine_Time.get_unscaledTimeAsDouble();
			dVar3 = (double)FUN_05699bd0(dVar3 * 21.0,0x4076800000000000);
			fVar2 = this.userYaw + (float)dVar3 + -30.0;
			fVar2 = fVar2 - (float)(int)(fVar2 / 360.0) * 360.0;
			fVar1 = fVar2;
			if (360.0 < fVar2) {
				fVar1 = 360.0;
			}
			if (fVar2 < 0.0) {
				fVar1 = 0.0;
			}
		}
		else {
			fVar1 = (Wardraft_CargoPlane_Shop_BundleTabletPreview.FreezeYaw).value;
		}
		return fVar1;
	}

	public int get_CopyCount()
	{
		System_Collections_Generic_Dictionary_string__BundleTabletPreview_Copy__o *pSVar1;
		MethodInfo *extraout_x1;

		pSVar1 = this.copies;
		if (pSVar1 != null) {
			return pSVar1._count - pSVar1._freeCount;
		}
		ThrowNullReferenceException(0,method);
	}

	[CompilerGenerated]
	public bool get_Awake()
	{
		return this._Awake_k__BackingField;
	}

	[CompilerGenerated]
	private void set_Awake(bool value)
	{
		this._Awake_k__BackingField = value;
		return;
	}

	public RenderTexture get_Texture()
	{
		long lVar1;
		bool bVar2;
		MethodInfo *extraout_x1;
		UnityEngine_RenderTexture_o *x;

		x = this.lastTarget;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar2 = UnityEngine_Object.op_Inequality(x,null);
		lVar1 = 0x88;
		if (!bVar2) {
			lVar1 = 0x78;
		}
		return *(UnityEngine_RenderTexture_o **)((long)&this.klass + lVar1);
	}

	[CompilerGenerated]
	public bool get_HasPicture()
	{
		return this._HasPicture_k__BackingField;
	}

	[CompilerGenerated]
	private void set_HasPicture(bool value)
	{
		this._HasPicture_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public int get_Renders()
	{
		return this._Renders_k__BackingField;
	}

	[CompilerGenerated]
	private void set_Renders(int value)
	{
		this._Renders_k__BackingField = value;
		return;
	}

	public void .ctor(Vector2 heroSize)
	{
		System_Collections_Generic_Dictionary_string__BundleTabletPreview_Copy__o *__this_00;
		System_Collections_Generic_List_BundleTabletPreview_Spec__o *__this_01;
		Wardraft_CargoPlane_Shop_BundleTabletPreview_c *method_00;
		System_String_o *pSVar1;
		UnityEngine_GameObject_o *__this_02;
		UnityEngine_Transform_o *pUVar2;
		MethodInfo *extraout_x1;
		UnityEngine_Transform_o **ppUVar3;
		float fVar4;
		UnityEngine_Vector3_o value;

		__this_00 =  func_0x02600c80(System_Collections_Generic_Dictionary<string,_BundleTabletPreview_Copy>_TypeInfo,method);
		System_Collections_Generic_Dictionary<object,_object>.ctor(__this_00,  Method_System_Collections_Generic_Dictionary<string,_BundleTabletPreview_Copy>__ctor__);
		this.copies = __this_00;
		func_0x026009b8(&this.copies,__this_00);
		__this_01 =  func_0x02600c80(System_Collections_Generic_List<BundleTabletPreview_Spec>_TypeInfo);
		System_Collections_Generic_List<object>.ctor(__this_01,  Method_System_Collections_Generic_List<BundleTabletPreview_Spec>__ctor__);
		this.queue = __this_01;
		func_0x026009b8(&this.queue,__this_01);
		this.lastTouch = -10.0;
		this.lastClock = NAN;
		System_Object.ctor(this);
		fVar4 = heroSize.x;
		if (heroSize.x <= 0.05) {
			fVar4 = 0.05;
		}
		(this.heroSize).x = fVar4;
		(this.heroSize).y = heroSize.y;
		method_00 = Wardraft_CargoPlane_Shop_BundleTabletPreview_TypeInfo;
		if ((Wardraft_CargoPlane_Shop_BundleTabletPreview_TypeInfo._2).cctor_finished == 0) {
			method_00 = func_0x02600b6c();
		}
		Wardraft_CargoPlane_Shop_BundleTabletPreview.EnsureStudio(method_00);
		pSVar1 = System_Int32.ToString((int)Wardraft_CargoPlane_Shop_BundleTabletPreview_TypeInfo.static_fields + 0x30);
		pSVar1 = System_String.Concat("TabletStudio_",pSVar1);
		__this_02 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
		UnityEngine_GameObject.ctor(__this_02,pSVar1);
		if (__this_02 != null) {
			pUVar2 = UnityEngine_GameObject.get_transform(__this_02);
			ppUVar3 = &this.pivot;
			*ppUVar3 = pUVar2;
			func_0x026009b8(ppUVar3,pUVar2);
			if (*ppUVar3 != null) {
				UnityEngine_Transform.SetParent(*ppUVar3,Wardraft_CargoPlane_Shop_BundleTabletPreview. studio,false);
				if (*ppUVar3 != null) {
					value.x = (float)Wardraft_CargoPlane_Shop_BundleTabletPreview. studioCount * 12.0;
					value.y = 0.0;
					value.z = 0.0;
					UnityEngine_Transform.set_localPosition(*ppUVar3,value);
					Wardraft_CargoPlane_Shop_BundleTabletPreview.studioCount = Wardraft_CargoPlane_Shop_BundleTabletPreview.studioCount + 1;
					return;
				}
			}
		}
		ThrowNullReferenceException();
	}

	private static void EnsureStudio() { /* the decompiler could not read this method */ }

	public void Preload(IEnumerable<BundleTabletPreview.Spec> specs)
	{
		ushort uVar1;
		uint uVar2;
		MethodInfo *pMVar3;
		bool bVar4;
		bool bVar5;
		VirtualInvokeData *pVVar6;
		long *plVar7;
		undefined8 *puVar8;
		Wardraft_CargoPlane_Shop_BundleTabletPreview_Spec_o *item;
		System_Collections_Generic_List_BundleTabletPreview_Spec__o *__this_00;
		System_Collections_Generic_IEnumerable_BundleTabletPreview_Spec__c *pSVar9;
		long lVar10;
		Wardraft_CargoPlane_Shop_BundleTabletPreview_Spec_array *pWVar11;
		ulong uVar12;
		int *piVar13;
		System_Collections_Generic_List_Enumerator_T__o SStack_98;
		System_Collections_Generic_List_Enumerator_T__o SStack_80;

		SStack_80._list = 0x0;
		SStack_80._index = 0;
		SStack_80._version = 0;
		SStack_80._current = 0x0;
		pSVar9 = specs.klass;
		uVar1._0_1_ = (pSVar9._2).rank;
		uVar1._1_1_ = (pSVar9._2).minimumAlignment;
		uVar12 = (ulong)uVar1;
		if (uVar12 != 0) {
			piVar13 = &((pSVar9._1).interfaceOffsets).offset;
			do {
				if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar13 + -2)).interfaceType == System_Collections_Generic_IEnumerable<BundleTabletPreview_Spec>_TypeInfo)
				{
					pVVar6 = pSVar9.vtable + *piVar13;
					goto LAB_0272d280;
				}
				uVar12 = uVar12 - 1;
				piVar13 = piVar13 + 4;
			} while (uVar12 != 0);
		}
		pVVar6 = (VirtualInvokeData *) func_0x025e35b8(specs, System_Collections_Generic_IEnumerable<BundleTabletPreview_Spec>_TypeInfo,0);
		LAB_0272d280:
		plVar7 = (long *)(*pVVar6.methodPtr)(specs,pVVar6.method);
		do {
			lVar10 = *plVar7;
			uVar12 = (ulong)*(ushort *)(lVar10 + 0x12e);
			if (uVar12 != 0) {
				piVar13 = (int *)(*(long *)(lVar10 + 0xb0) + 8);
				do {
					if (*(System_Collections_IEnumerator_c **)(piVar13 + -2) == System_Collections_IEnumerator_TypeInfo) {
						puVar8 = (undefined8 *)(lVar10 + (long)*piVar13 * 0x10 + 0x138);
						goto LAB_0272d308;
					}
					uVar12 = uVar12 - 1;
					piVar13 = piVar13 + 4;
				} while (uVar12 != 0);
			}
			puVar8 = (undefined8 *)func_0x025e35b8(plVar7,System_Collections_IEnumerator_TypeInfo,0);
		LAB_0272d308:
			uVar12 = (*(code *)*puVar8)(plVar7,puVar8[1]);
			if ((uVar12 & 1) == 0) {
				if (plVar7 == (long *)0x0) {
					return;
				}
				lVar10 = *plVar7;
				uVar12 = (ulong)*(ushort *)(lVar10 + 0x12e);
				if (uVar12 == 0) goto LAB_0272d504;
				piVar13 = (int *)(*(long *)(lVar10 + 0xb0) + 8);
				break;
			}
			lVar10 = *plVar7;
			uVar12 = (ulong)*(ushort *)(lVar10 + 0x12e);
			if (uVar12 != 0) {
				piVar13 = (int *)(*(long *)(lVar10 + 0xb0) + 8);
				do {
					if (*(System_Collections_Generic_IEnumerator_BundleTabletPreview_Spec__c **)(piVar13 + -2) == System_Collections_Generic_IEnumerator<BundleTabletPreview_Spec>_TypeInfo) {
						puVar8 = (undefined8 *)(lVar10 + (long)*piVar13 * 0x10 + 0x138);
						goto LAB_0272d364;
					}
					uVar12 = uVar12 - 1;
					piVar13 = piVar13 + 4;
				} while (uVar12 != 0);
			}
			puVar8 = (undefined8 *) func_0x025e35b8(plVar7, System_Collections_Generic_IEnumerator<BundleTabletPreview_Spec>_TypeInfo,0);
		LAB_0272d364:
			item =  (*(code *)*puVar8)(plVar7,puVar8[1]);
			if ((item != null) && (bVar4 = System_String.IsNullOrEmpty(item.key), !bVar4)) {
				bVar4 = System_Collections_Generic_Dictionary<object,_object>.ContainsKey(this.copies, item.key,  Method_System_Collections_Generic_Dictionary<string,_BundleTabletPreview_Copy>_ContainsKey__);
				if (!bVar4) {
					System_Collections_Generic_List<object>.GetEnumerator(&SStack_98,this.queue,  Method_System_Collections_Generic_List<BundleTabletPreview_Spec>_GetEnumerator__);
					SStack_80._index = SStack_98._index;
					SStack_80._version = SStack_98._version;
					SStack_80._list = SStack_98._list;
					SStack_80._current = SStack_98._current;
					do {
						bVar4 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_80,  Method_System_Collections_Generic_List_Enumerator<BundleTabletPreview_Spec>_MoveNext__);
						if (!bVar4) break;
						bVar5 = System_String.op_Equality(SStack_80._current[1].klass,item.key);
					} while (!bVar5);
					System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_80,  Method_System_Collections_Generic_List_Enumerator<BundleTabletPreview_Spec>_Dispose__);
					pMVar3 = Method_System_Collections_Generic_List<BundleTabletPreview_Spec>_Add__;
					if (!bVar4) {
						__this_00 = this.queue;
						pWVar11 = __this_00._items;
						__this_00._version = __this_00._version + 1;
						uVar2 = __this_00._size;
						if (uVar2 < (uint)pWVar11.Length) {
							__this_00._size = uVar2 + 1;
							pWVar11[(int)uVar2] = item;
							func_0x026009b8(pWVar11.m_Items + (int)uVar2,item);
						}
						else {
							System_Collections_Generic_List<object>.AddWithResize(__this_00,item, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x70));
						}
					}
				}
			}
		} while( true );
		while( true ) {
			uVar12 = uVar12 - 1;
			piVar13 = piVar13 + 4;
			if (uVar12 == 0) break;
			if (*(System_IDisposable_c **)(piVar13 + -2) == System_IDisposable_TypeInfo) {
				puVar8 = (undefined8 *)(lVar10 + (long)*piVar13 * 0x10 + 0x138);
				goto LAB_0272d520;
			}
		}
		LAB_0272d504:
		puVar8 = (undefined8 *)func_0x025e35b8(plVar7,System_IDisposable_TypeInfo,0);
		LAB_0272d520:
		(*(code *)*puVar8)(plVar7,puVar8[1]);
		return;
	}

	public void Select(BundleTabletPreview.Spec s)
	{
		bool bVar1;
		System_Collections_Generic_List_BundleTabletPreview_Spec__o *__this_00;
		Il2CppObject *pIVar2;
		int index;

		if (s == null) {
			return;
		}
		this.wantedKey = s.key;
		func_0x026009b8(&this.wantedKey);
		if (this.copies != null) {
			bVar1 = System_Collections_Generic_Dictionary<object,_object>.ContainsKey(this.copies, s.key,  Method_System_Collections_Generic_Dictionary<string,_BundleTabletPreview_Copy>_ContainsKey__);
			if (bVar1) {
		LAB_0272d7b4:
				this.userYaw = 0.0;
				this.vel = 0.0;
				return;
			}
			__this_00 = this.queue;
			if (__this_00 != null) {
				index = 0;
				do {
					if (__this_00._size <= index) {
		LAB_0272d79c:
						System_Collections_Generic_List<object>.Insert(__this_00,0,s,  Method_System_Collections_Generic_List<BundleTabletPreview_Spec>_Insert__);
						goto LAB_0272d7b4;
					}
					pIVar2 = System_Collections_Generic_List<object>.get_Item(__this_00,index,  Method_System_Collections_Generic_List<BundleTabletPreview_Spec>_get_Item__);
					if (pIVar2 == null) break;
					bVar1 = System_String.op_Equality(pIVar2[1].klass,s.key);
					if (bVar1) {
						if (this.queue != null) {
							System_Collections_Generic_List<object>.RemoveAt(this.queue,index,  Method_System_Collections_Generic_List<BundleTabletPreview_Spec>_RemoveAt__);
							__this_00 = this.queue;
							if (__this_00 != null) goto LAB_0272d79c;
						}
						break;
					}
					__this_00 = this.queue;
					index = index + 1;
				} while (__this_00 != null);
			}
		}
		ThrowNullReferenceException();
	}

	public void SetAwake(bool on)
	{
		bool bVar1;
		UnityEngine_Texture_o *__this_00;
		int height;
		UnityEngine_RenderTexture_o **ppUVar2;
		UnityEngine_RenderTexture_o *x;
		int iVar3;
		double dVar4;
		double dVar5;
		float fVar6;
		float fVar7;
		double dStack_58;

		this._Awake_k__BackingField = on;
		Wardraft_CargoPlane_Shop_BundleTabletPreview.EnsureLights(this,(ulong)on);
		if (!on) {
			this.dragging = false;
			this.vel = 0.0;
			return;
		}
		ppUVar2 = &this.rt;
		x = *ppUVar2;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar1) {
			return;
		}
		fVar6 = (this.heroSize).x / (this.heroSize).y;
		if ((Wardraft_CargoPlane_Shop_BundleTabletPreview_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		iVar3 = Wardraft_CargoPlane_Shop_BundleTabletPreview.TextureSize;
		if (fVar6 < 1.0) {
			fVar7 = fVar6 * (float)iVar3;
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			dVar5 = (double)fVar7;
			dVar4 = (double)func_0x05699b50(dVar5,&dStack_58);
			if (0.0 <= fVar7) {
				if (dVar4 == 0.5) {
					dVar4 = 1.0;
					goto LAB_0272db70;
				}
				dVar5 = (double)(long)(dVar5 + 0.5);
			}
			else if (dVar4 == -0.5) {
				dVar4 = -1.0;
		LAB_0272db70:
				dVar5 = dStack_58;
				if (((long)dStack_58 & 1U) != 0) {
					dVar5 = dStack_58 + dVar4;
				}
			}
			else {
				dVar5 = (double)(long)(dVar5 + -0.5);
			}
			iVar3 = -0x80000000;
			if (dVar5 != INFINITY) {
				iVar3 = (int)dVar5;
			}
		}
		if ((Wardraft_CargoPlane_Shop_BundleTabletPreview_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		height = Wardraft_CargoPlane_Shop_BundleTabletPreview.TextureSize;
		if (fVar6 < 1.0) goto LAB_0272dc98;
		fVar6 = (float)height / fVar6;
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		dVar5 = (double)fVar6;
		dVar4 = (double)func_0x05699b50(dVar5,&dStack_58);
		if (0.0 <= fVar6) {
			if (dVar4 == 0.5) {
				dVar4 = 1.0;
				goto LAB_0272dc58;
			}
			dStack_58 = (double)(long)(dVar5 + 0.5);
		}
		else if (dVar4 == -0.5) {
			dVar4 = -1.0;
		LAB_0272dc58:
			if (((long)dStack_58 & 1U) != 0) {
				dStack_58 = dStack_58 + dVar4;
			}
		}
		else {
			dStack_58 = (double)(long)(dVar5 + -0.5);
		}
		height = -0x80000000;
		if (dStack_58 != INFINITY) {
			height = (int)dStack_58;
		}
		LAB_0272dc98:
		if (iVar3 < 0x11) {
			iVar3 = 0x10;
		}
		if (height < 0x11) {
			height = 0x10;
		}
		__this_00 = func_0x02600c80(UnityEngine_RenderTexture_TypeInfo);
		UnityEngine_RenderTexture.ctor(__this_00,iVar3,height,0x10,0);
		if (__this_00 != null) {
			UnityEngine_Object.set_name(__this_00,"TabletPreview");
			if ((Wardraft_CargoPlane_Shop_BundleTabletPreview_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iVar3 = Wardraft_CargoPlane_Shop_BundleTabletPreview.Msaa;
			if (iVar3 < 2) {
				iVar3 = 1;
			}
			UnityEngine_RenderTexture.set_antiAliasing(__this_00,iVar3);
			UnityEngine_RenderTexture.set_useMipMap(__this_00,false);
			UnityEngine_RenderTexture.set_autoGenerateMips(__this_00,false);
			UnityEngine_Texture.set_filterMode(__this_00,1);
			UnityEngine_Texture.set_wrapMode(__this_00,1);
			*ppUVar2 = __this_00;
			func_0x026009b8(ppUVar2,__this_00);
			if (*ppUVar2 != null) {
				UnityEngine_RenderTexture.Create(*ppUVar2);
				this.cleared = false;
				return;
			}
		}
		ThrowNullReferenceException();
	}

	public void Clear(bool keepShown)
	{
		int length;
		uint uVar1;
		MethodInfo *pMVar2;
		Il2CppObject *item;
		Il2CppObject *pIVar3;
		bool bVar4;
		System_Collections_Generic_List_object__o *__this_00;
		System_Object_array *pSVar5;
		System_Collections_Generic_List_BundleTabletPreview_Spec__o *pSVar6;
		System_String_o *b;
		Il2CppClass *pIVar7;
		System_Collections_Generic_Dictionary_Enumerator_TKey__TValue__o SStack_d0;
		System_Collections_Generic_List_Enumerator_T__o SStack_a8;
		System_Collections_Generic_Dictionary_Enumerator_object__object__o SStack_90;

		b = 0x0;
		SStack_90._getEnumeratorRetType = 0;
		SStack_90._36_4_ = 0;
		SStack_a8._list = 0x0;
		SStack_a8._index = 0;
		SStack_a8._version = 0;
		SStack_90._version = 0;
		SStack_90._index = 0;
		SStack_90._dictionary = 0x0;
		SStack_90._current.value = 0x0;
		SStack_90._current.key = 0x0;
		SStack_a8._current = 0x0;
		if (keepShown) {
			if (this.shown == null) {
				b = 0x0;
			}
			else {
				b = this._ShownKey_k__BackingField;
			}
		}
		__this_00 =  func_0x02600c80(System_Collections_Generic_List<string>_TypeInfo);
		System_Collections_Generic_List<object>.ctor(__this_00,Method_System_Collections_Generic_List<string>__ctor__);
		if (this.copies != null) {
			System_Collections_Generic_Dictionary<object,_object>.GetEnumerator(&SStack_d0,this.copies,  Method_System_Collections_Generic_Dictionary<string,_BundleTabletPreview_Copy>_GetEnumerator__);
			SStack_90._version = SStack_d0._version;
			SStack_90._index = SStack_d0._index;
			SStack_90._dictionary = SStack_d0._dictionary;
			SStack_90._current.value = SStack_d0._current.value;
			SStack_90._current.key = SStack_d0._current.key;
			SStack_90._getEnumeratorRetType = SStack_d0._getEnumeratorRetType;
			SStack_90._36_4_ = SStack_d0._36_4_;
			while (bVar4 = System_Collections_Generic_Dictionary_Enumerator<object,_object>.MoveNext(&SStack_90,  Method_System_Collections_Generic_Dictionary_Enumerator<string,_BundleTabletPreview_Copy>_MoveNext__), pIVar3 = SStack_90._current.value, item = SStack_90._current.key, bVar4) {
				bVar4 = System_String.op_Inequality(SStack_90._current.key,b);
				if (bVar4) {
					pIVar7 = pIVar3[1].klass;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar4 = UnityEngine_Object.op_Inequality(pIVar7,null);
					if (bVar4) {
						pIVar7 = pIVar3[1].klass;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						UnityEngine_Object.Destroy(pIVar7);
					}
					pMVar2 = Method_System_Collections_Generic_List<string>_Add__;
					pSVar5 = __this_00._items;
					__this_00._version = __this_00._version + 1;
					uVar1 = __this_00._size;
					if (uVar1 < (uint)pSVar5.Length) {
						__this_00._size = uVar1 + 1;
						pSVar5[(int)uVar1] = item;
						func_0x026009b8(pSVar5.m_Items + (int)uVar1,item);
					}
					else {
						System_Collections_Generic_List<object>.AddWithResize(__this_00,item, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
					}
				}
			}
			System_Collections_Generic_Dictionary_Enumerator<object,_object>.Dispose(&SStack_90,  Method_System_Collections_Generic_Dictionary_Enumerator<string,_BundleTabletPreview_Copy>_Dispose__);
			if (__this_00 != null) {
				System_Collections_Generic_List<object>.GetEnumerator(&SStack_a8,__this_00,  Method_System_Collections_Generic_List<string>_GetEnumerator__);
				while (bVar4 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_a8,  Method_System_Collections_Generic_List_Enumerator<string>_MoveNext__), bVar4) {
					System_Collections_Generic_Dictionary<object,_object>.Remove(this.copies, SStack_a8._current,  Method_System_Collections_Generic_Dictionary<string,_BundleTabletPreview_Copy>_Remove__);
				}
				System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_a8,  Method_System_Collections_Generic_List_Enumerator<string>_Dispose__);
				pSVar6 = this.queue;
				if (pSVar6 != null) {
					length = pSVar6._size;
					pSVar6._size = 0;
					pSVar6._version = pSVar6._version + 1;
					if (0 < length) {
						System_Array.Clear(pSVar6._items,0,length);
					}
					if (b == null) {
						this.shown = 0x0;
						func_0x026009b8(&this.shown,0);
						this._ShownKey_k__BackingField = 0x0;
						func_0x026009b8(&this._ShownKey_k__BackingField,0);
						this._HasPicture_k__BackingField = false;
					}
					return;
				}
			}
		}
		ThrowNullReferenceException();
	}

	public void Dispose()
	{
		bool bVar1;
		UnityEngine_GameObject_o *pUVar2;
		MethodInfo *in_x2;
		UnityEngine_RenderTexture_o **ppUVar3;
		UnityEngine_Transform_o *x;
		UnityEngine_RenderTexture_o *pUVar4;

		Wardraft_CargoPlane_Shop_BundleTabletPreview.Clear(this,false,in_x2);
		ppUVar3 = &this.rt;
		pUVar4 = *ppUVar3;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pUVar4,null);
		if (bVar1) {
			if (*ppUVar3 == null) goto LAB_0272e3ac;
			UnityEngine_RenderTexture.Release(*ppUVar3);
			pUVar4 = *ppUVar3;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UnityEngine_Object.Destroy(pUVar4);
			*ppUVar3 = 0x0;
			func_0x026009b8(ppUVar3,0);
		}
		ppUVar3 = &this.rtFar;
		pUVar4 = *ppUVar3;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pUVar4,null);
		if (bVar1) {
			if (*ppUVar3 == null) goto LAB_0272e3ac;
			UnityEngine_RenderTexture.Release(*ppUVar3);
			pUVar4 = *ppUVar3;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UnityEngine_Object.Destroy(pUVar4);
			*ppUVar3 = 0x0;
			func_0x026009b8(ppUVar3,0);
		}
		this.lastTarget = 0x0;
		func_0x026009b8(&this.lastTarget,0);
		x = this.pivot;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if (!bVar1) {
			return;
		}
		if (this.pivot != null) {
			pUVar2 = UnityEngine_Component.get_gameObject(this.pivot);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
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
		LAB_0272e3ac:
		ThrowNullReferenceException();
	}

	public void BeginDrag()
	{
		float fVar1;

		this.dragging = true;
		this.vel = 0.0;
		fVar1 = UnityEngine_Time.get_unscaledTime();
		this.lastTouch = fVar1;
		return;
	}

	public void Drag(float deg, float dt)
	{
		float fVar1;

		fVar1 = deg / dt;
		if (dt <= 0.0001) {
			fVar1 = 0.0;
		}
		this.userYaw = this.userYaw + deg;
		this.vel = this.vel + (fVar1 - this.vel) * 0.5;
		fVar1 = UnityEngine_Time.get_unscaledTime();
		this.lastTouch = fVar1;
		return;
	}

	public void EndDrag()
	{
		float fVar1;
		float fVar2;

		this.dragging = false;
		fVar1 = UnityEngine_Time.get_unscaledTime();
		fVar2 = this.vel;
		if (fVar2 < -720.0) {
			fVar2 = -720.0;
		}
		this.vel = fVar2;
		this.lastTouch = fVar1;
		return;
	}

	public void Tick(float dt)
	{
		Il2CppObject *c;
		bool bVar1;
		System_Collections_Generic_List_BundleTabletPreview_Spec__o *__this_00;
		Wardraft_CargoPlane_Shop_BundleTabletPreview_Spec_o *s;
		System_Collections_Generic_Dictionary_ValueCollection_TKey__TValue__o *__this_01;
		UnityEngine_GameObject_o *pUVar2;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_02;
		Wardraft_CargoPlane_Shop_BundleTabletPreview_Copy_o *in_x2;
		Wardraft_CargoPlane_Shop_BundleTabletPreview_Copy_o **ppWVar3;
		UnityEngine_Object_o *pUVar4;
		float fVar5;
		float now;
		float fVar6;
		double dVar7;
		double dVar8;
		float fVar9;
		System_Collections_Generic_Dictionary_ValueCollection_Enumerator_TKey__TValue__o SStack_98;
		System_Collections_Generic_Dictionary_ValueCollection_Enumerator_TKey__TValue__o SStack_80;
		Wardraft_CargoPlane_Shop_BundleTabletPreview_Copy_o *pWStack_38;

		pWStack_38 = 0x0;
		SStack_80._dictionary = 0x0;
		SStack_80._index = 0;
		SStack_80._version = 0;
		SStack_80._currentValue = 0x0;
		__this_00 = this.queue;
		if (__this_00 != null) {
			if (0 < __this_00._size) {
				s =  System_Collections_Generic_List<object>.get_Item(__this_00,0,  Method_System_Collections_Generic_List<BundleTabletPreview_Spec>_get_Item__);
				if (((this.queue == null) || (System_Collections_Generic_List<object>.RemoveAt(this.queue,0,  Method_System_Collections_Generic_List<BundleTabletPreview_Spec>_RemoveAt__), s == null)) || (this.copies == null)) goto LAB_0272e8f0;
				in_x2 =  Method_System_Collections_Generic_Dictionary<string,_BundleTabletPreview_Copy>_ContainsKey__;
				bVar1 = System_Collections_Generic_Dictionary<object,_object>.ContainsKey(this.copies, s.key,  Method_System_Collections_Generic_Dictionary<string,_BundleTabletPreview_Copy>_ContainsKey__);
				if ((!bVar1) && (in_x2 = Wardraft_CargoPlane_Shop_BundleTabletPreview.Make(this,s,in_x2), in_x2 != null)) {
					if (this.copies == null) goto LAB_0272e8f0;
					System_Collections_Generic_Dictionary<object,_object>.set_Item(this.copies, s.key,in_x2,  Method_System_Collections_Generic_Dictionary<string,_BundleTabletPreview_Copy>_set_Item__);
				}
			}
			if ((this.copies != null) && (__this_01 = System_Collections_Generic_Dictionary<object,_object>.get_Values( this.copies,  Method_System_Collections_Generic_Dictionary<string,_BundleTabletPreview_Copy>_get_Values__), __this_01 != null)) {
				System_Collections_Generic_Dictionary_ValueCollection<object,_object>.GetEnumerator(&SStack_98,__this_01,  Method_System_Collections_Generic_Dictionary_ValueCollection<string,_BundleTabletPreview_Copy>_GetEnumerator__);
				SStack_80._index = SStack_98._index;
				SStack_80._version = SStack_98._version;
				SStack_80._dictionary = SStack_98._dictionary;
				SStack_80._currentValue = SStack_98._currentValue;
				do {
					bVar1 = System_Collections_Generic_Dictionary_ValueCollection_Enumerator<object,_object>.MoveNext(&SStack_80,  Method_System_Collections_Generic_Dictionary_ValueCollection_Enumerator<string,_BundleTabletPreview_Copy>_MoveNext__);
					c = SStack_80._currentValue;
					if (!bVar1) goto LAB_0272e68c;
				} while ((*(bool *)((long)SStack_80._currentValue + 0x60) != false) || (bVar1 = Wardraft_CargoPlane_Shop_BundleTabletPreview_Copy.get_Ready( SStack_80._currentValue,method_00), !bVar1));
				Wardraft_CargoPlane_Shop_BundleTabletPreview.Warm(this,c,in_x2);
		LAB_0272e68c:
				System_Collections_Generic_Dictionary_ValueCollection_Enumerator<object,_object>.Dispose(&SStack_80,  Method_System_Collections_Generic_Dictionary_ValueCollection_Enumerator<string,_BundleTabletPreview_Copy>_Dispose__);
				if (this.wantedKey != null) {
					if (this.copies == null) goto LAB_0272e8f0;
					bVar1 = System_Collections_Generic_Dictionary<object,_object>.TryGetValue(this.copies,this.wantedKey,(Il2CppObject **)&pWStack_38,  Method_System_Collections_Generic_Dictionary<string,_BundleTabletPreview_Copy>_TryGetValue__);
					if ((bVar1) && (ppWVar3 = &this.shown, pWStack_38 != *ppWVar3)) {
						if (pWStack_38 == null) goto LAB_0272e8f0;
						bVar1 = Wardraft_CargoPlane_Shop_BundleTabletPreview_Copy.get_Ready(pWStack_38,method_01);
						if (bVar1) {
							if (pWStack_38 == null) goto LAB_0272e8f0;
							if (pWStack_38.warm != false) {
								if (*ppWVar3 != null) {
									pUVar4 = (*ppWVar3).go;
									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									bVar1 = UnityEngine_Object.op_Inequality(pUVar4,null);
									if (bVar1) {
										if ((*ppWVar3 == null) || (pUVar2 = (*ppWVar3).go, pUVar2 == null)) goto LAB_0272e8f0;
										UnityEngine_GameObject.SetActive(pUVar2,false);
									}
								}
								this.shown = pWStack_38;
								func_0x026009b8(ppWVar3);
								this._ShownKey_k__BackingField = this.wantedKey;
								func_0x026009b8(&this._ShownKey_k__BackingField);
								fVar5 = UnityEngine_Time.get_unscaledTime();
								this.shownAt = fVar5;
								if ((this.shown == null) || (pUVar2 = this.shown.go, pUVar2 == null)) goto LAB_0272e8f0;
								UnityEngine_GameObject.SetActive(pUVar2,true);
							}
						}
					}
				}
				if (this.shown != null) {
					pUVar4 = this.shown.go;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar1 = UnityEngine_Object.op_Equality(pUVar4,null);
					if (!bVar1) {
						now = UnityEngine_Time.get_unscaledTime();
						dVar7 = UnityEngine_Time.get_unscaledTimeAsDouble();
						dVar8 = this.lastClock;
						this.lastClock = dVar7;
						fVar5 = 0.0;
						if ((ulong)ABS(dVar8) < 0x7ff0000000000001) {
							fVar5 = (float)((dVar7 - dVar8) * 21.0);
						}
						method_02 = extraout_x1;
						if ((Wardraft_CargoPlane_Shop_BundleTabletPreview_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
							method_02 = extraout_x1_00;
						}
						if ((Wardraft_CargoPlane_Shop_BundleTabletPreview.FreezeYaw). hasValue == false) {
							if (this.dragging == false) {
								fVar9 = this.vel;
								fVar6 = this.userYaw;
								if ((now - this.lastTouch <= 2.5) || (3.0 <= ABS(fVar9))) {
									fVar6 = fVar6 - fVar5;
									this.userYaw = fVar6;
								}
								fVar5 = fVar6 + fVar9 * dt;
								this.userYaw = fVar5;
								fVar6 = (float)func_0x05699b80(dt * -4.3);
								this.vel = fVar6 * fVar9;
								method_02 = extraout_x1_01;
							}
							else {
								fVar5 = this.userYaw - fVar5;
								this.userYaw = fVar5;
							}
							fVar5 = fVar5 - (float)(int)(fVar5 / 360.0) * 360.0;
							if (fVar5 < 0.0) {
								fVar5 = 0.0;
							}
							this.userYaw = fVar5;
						}
						else {
							this.vel = 0.0;
						}
						Wardraft_CargoPlane_Shop_BundleTabletPreview.Place(this,now,method_02);
					}
				}
				return;
			}
		}
		LAB_0272e8f0:
		ThrowNullReferenceException();
	}

	private void Place(float now)
	{
		undefined1 auVar1 [12];
		UnityEngine_Transform_o *__this_00;
		MethodInfo *method_00;
		UnityEngine_Vector3_StaticFields *pUVar2;
		Wardraft_CargoPlane_Shop_BundleTabletPreview_Copy_o *pWVar3;
		float fVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		float fVar13;
		float fVar14;
		float fVar15;
		float fVar16;
		float fVar17;
		float fVar18;
		float fVar19;
		float fVar20;
		UnityEngine_Vector3_o value;
		UnityEngine_Quaternion_o UVar21;
		UnityEngine_Quaternion_o rotation;
		UnityEngine_Vector3_o point;

		pWVar3 = this.shown;
		fVar6 = (now - this.shownAt) / 0.15;
		fVar16 = fVar6;
		if (1.0 < fVar6) {
			fVar16 = 1.0;
		}
		if (fVar6 < 0.0) {
			fVar16 = 0.0;
		}
		if (pWVar3 != null) {
			if (fVar16 <= 0.0) {
				fVar16 = 0.0;
			}
			fVar6 = fVar16 * fVar16 * 3.0 - fVar16 * fVar16 * (fVar16 + fVar16);
			fVar6 = fVar6 + (1.0 - fVar6) * 0.0;
			fVar16 = fVar6;
			if (1.0 < fVar6) {
				fVar16 = 1.0;
			}
			fVar16 = fVar16 * 0.060000002 + 0.94;
			if (fVar6 < 0.0) {
				fVar16 = 0.94;
			}
			if (pWVar3.go != null) {
				fVar6 = pWVar3.scale;
				__this_00 = UnityEngine_GameObject.get_transform(pWVar3.go);
				UVar21 = UnityEngine_Quaternion.Internal_FromEulerRad((UnityEngine_Vector3_o)ZEXT412(0xbdcbbe25));
				fVar15 = UVar21.w;
				fVar13 = UVar21.z;
				fVar10 = UVar21.y;
				fVar5 = UVar21.x;
				fVar4 = Wardraft_CargoPlane_Shop_BundleTabletPreview.get_yaw(this,method_00);
				auVar1._4_8_ = 0;
				auVar1._0_4_ = fVar4 * 0.017453292;
				UVar21 = UnityEngine_Quaternion.Internal_FromEulerRad((UnityEngine_Vector3_o)(auVar1 << 0x20));
				fVar9 = UVar21.w;
				fVar14 = UVar21.z;
				fVar12 = UVar21.y;
				fVar4 = UVar21.x;
				fVar18 = (pWVar3.baseRot).x;
				fVar19 = (pWVar3.baseRot).y;
				fVar17 = (pWVar3.baseRot).z;
				fVar20 = (pWVar3.baseRot).w;
				if (__this_00 != null) {
					fVar8 = (fVar10 * fVar14 + fVar15 * fVar4 + fVar5 * fVar9) - fVar13 * fVar12;
					fVar11 = (fVar5 * fVar12 + fVar15 * fVar14 + fVar13 * fVar9) - fVar10 * fVar4;
					fVar7 = ((fVar15 * fVar9 - fVar5 * fVar4) - fVar10 * fVar12) - fVar13 * fVar14;
					fVar5 = (fVar13 * fVar4 + fVar15 * fVar12 + fVar10 * fVar9) - fVar5 * fVar14;
					pUVar2 = UnityEngine_Vector3_TypeInfo.static_fields;
					fVar13 = ((fVar20 * fVar7 - fVar18 * fVar8) - fVar19 * fVar5) - fVar17 * fVar11;
					fVar14 = (fVar18 * fVar11 + fVar19 * fVar7 + fVar20 * fVar5) - fVar17 * fVar8;
					fVar10 = (pUVar2.oneVector).y;
					fVar4 = (pUVar2.oneVector).z;
					fVar12 = (pUVar2.oneVector).x;
					fVar16 = fVar16 * fVar6;
					fVar15 = (fVar17 * fVar5 + fVar18 * fVar7 + fVar20 * fVar8) - fVar19 * fVar11;
					fVar6 = (fVar19 * fVar8 + fVar17 * fVar7 + fVar20 * fVar11) - fVar18 * fVar5;
					func_0x05699af0((now * 3.1415927 + now * 3.1415927) / 5.0);
					value.y = fVar16 * fVar10;
					value.x = fVar16 * fVar12;
					value.z = fVar16 * fVar4;
					UnityEngine_Transform.set_localScale(__this_00,value);
					UVar21.y = fVar14;
					UVar21.x = fVar15;
					UVar21.w = fVar13;
					UVar21.z = fVar6;
					UnityEngine_Transform.set_localRotation(__this_00,UVar21);
					point.y = fVar16 * (pWVar3.centre).y;
					point.z = fVar16 * (pWVar3.centre).z;
					point.x = fVar16 * (pWVar3.centre).x;
					rotation.y = fVar14;
					rotation.x = fVar15;
					rotation.w = fVar13;
					rotation.z = fVar6;
					UnityEngine_Quaternion.op_Multiply(rotation,point);
					if (pcRam0000000005e1b338 == (code *)0x0) {
						pcRam0000000005e1b338 = (code *)func_0x026009d0(&UNK_011700f0 /* constant table: int[] {1953066581, 1735279993, 778399337, 1851880020} */,0);
					}
					(*pcRam0000000005e1b338)(__this_00,&stack0xffffffffffffffd0);
					return;
				}
			}
		}
		ThrowNullReferenceException();
	}

	private void EnsureTexture()
	{
		bool bVar1;
		UnityEngine_Texture_o *__this_00;
		MethodInfo *extraout_x1;
		int height;
		UnityEngine_RenderTexture_o **ppUVar2;
		UnityEngine_RenderTexture_o *x;
		int iVar3;
		double dVar4;
		double dVar5;
		float fVar6;
		float fVar7;
		double dStack_58;

		ppUVar2 = &this.rt;
		x = *ppUVar2;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar1) {
			return;
		}
		fVar6 = (this.heroSize).x / (this.heroSize).y;
		if ((Wardraft_CargoPlane_Shop_BundleTabletPreview_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		iVar3 = Wardraft_CargoPlane_Shop_BundleTabletPreview.TextureSize;
		if (fVar6 < 1.0) {
			fVar7 = fVar6 * (float)iVar3;
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			dVar5 = (double)fVar7;
			dVar4 = (double)func_0x05699b50(dVar5,&dStack_58);
			if (0.0 <= fVar7) {
				if (dVar4 == 0.5) {
					dVar4 = 1.0;
					goto LAB_0272db70;
				}
				dVar5 = (double)(long)(dVar5 + 0.5);
			}
			else if (dVar4 == -0.5) {
				dVar4 = -1.0;
		LAB_0272db70:
				dVar5 = dStack_58;
				if (((long)dStack_58 & 1U) != 0) {
					dVar5 = dStack_58 + dVar4;
				}
			}
			else {
				dVar5 = (double)(long)(dVar5 + -0.5);
			}
			iVar3 = -0x80000000;
			if (dVar5 != INFINITY) {
				iVar3 = (int)dVar5;
			}
		}
		if ((Wardraft_CargoPlane_Shop_BundleTabletPreview_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		height = Wardraft_CargoPlane_Shop_BundleTabletPreview.TextureSize;
		if (fVar6 < 1.0) goto LAB_0272dc98;
		fVar6 = (float)height / fVar6;
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		dVar5 = (double)fVar6;
		dVar4 = (double)func_0x05699b50(dVar5,&dStack_58);
		if (0.0 <= fVar6) {
			if (dVar4 == 0.5) {
				dVar4 = 1.0;
				goto LAB_0272dc58;
			}
			dStack_58 = (double)(long)(dVar5 + 0.5);
		}
		else if (dVar4 == -0.5) {
			dVar4 = -1.0;
		LAB_0272dc58:
			if (((long)dStack_58 & 1U) != 0) {
				dStack_58 = dStack_58 + dVar4;
			}
		}
		else {
			dStack_58 = (double)(long)(dVar5 + -0.5);
		}
		height = -0x80000000;
		if (dStack_58 != INFINITY) {
			height = (int)dStack_58;
		}
		LAB_0272dc98:
		if (iVar3 < 0x11) {
			iVar3 = 0x10;
		}
		if (height < 0x11) {
			height = 0x10;
		}
		__this_00 = func_0x02600c80(UnityEngine_RenderTexture_TypeInfo);
		UnityEngine_RenderTexture.ctor(__this_00,iVar3,height,0x10,0);
		if (__this_00 != null) {
			UnityEngine_Object.set_name(__this_00,"TabletPreview");
			if ((Wardraft_CargoPlane_Shop_BundleTabletPreview_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iVar3 = Wardraft_CargoPlane_Shop_BundleTabletPreview.Msaa;
			if (iVar3 < 2) {
				iVar3 = 1;
			}
			UnityEngine_RenderTexture.set_antiAliasing(__this_00,iVar3);
			UnityEngine_RenderTexture.set_useMipMap(__this_00,false);
			UnityEngine_RenderTexture.set_autoGenerateMips(__this_00,false);
			UnityEngine_Texture.set_filterMode(__this_00,1);
			UnityEngine_Texture.set_wrapMode(__this_00,1);
			*ppUVar2 = __this_00;
			func_0x026009b8(ppUVar2,__this_00);
			if (*ppUVar2 != null) {
				UnityEngine_RenderTexture.Create(*ppUVar2);
				this.cleared = false;
				return;
			}
		}
		ThrowNullReferenceException();
	}

	private void Aim(RenderTexture target)
	{
		UnityEngine_Camera_o *pUVar1;
		UnityEngine_Transform_o *pUVar2;
		float fVar3;
		UnityEngine_Vector3_o value;
		UnityEngine_Quaternion_o value_00;

		if ((Wardraft_CargoPlane_Shop_BundleTabletPreview_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pUVar1 = Wardraft_CargoPlane_Shop_BundleTabletPreview.cam;
		if (pUVar1 != null) {
			pUVar2 = UnityEngine_Component.get_transform(pUVar1);
			if ((this.pivot != null) && (value = UnityEngine_Transform.TransformPoint(this.pivot,0.0,0.0,-1.6), pUVar2 != null)) {
				UnityEngine_Transform.set_position(pUVar2,value);
				pUVar1 = Wardraft_CargoPlane_Shop_BundleTabletPreview.cam;
				if (pUVar1 != null) {
					pUVar2 = UnityEngine_Component.get_transform(pUVar1);
					if ((this.pivot != null) && (value_00 = UnityEngine_Transform.get_rotation(this.pivot), pUVar2 != null)) {
						UnityEngine_Transform.set_rotation(pUVar2,value_00);
						pUVar1 = Wardraft_CargoPlane_Shop_BundleTabletPreview.cam;
						if (pUVar1 != null) {
							fVar3 = (float)func_0x05699be0(((this.heroSize).y * 0.5) / 1.6);
							UnityEngine_Camera.set_fieldOfView(pUVar1,(fVar3 + fVar3) * 57.29578);
							pUVar1 = Wardraft_CargoPlane_Shop_BundleTabletPreview.cam;
							if (pUVar1 != null) {
								UnityEngine_Camera.set_aspect(pUVar1,(this.heroSize).x / (this.heroSize).y);
								pUVar1 = Wardraft_CargoPlane_Shop_BundleTabletPreview.cam;
								if (pUVar1 != null) {
									UnityEngine_Camera.set_nearClipPlane(pUVar1,0.8);
									pUVar1 = Wardraft_CargoPlane_Shop_BundleTabletPreview.cam;
									if (pUVar1 != null) {
										UnityEngine_Camera.set_farClipPlane(pUVar1,2.4);
										pUVar1 = Wardraft_CargoPlane_Shop_BundleTabletPreview.cam;
										if (pUVar1 != null) {
											if (pcRam0000000005e19c60 == (code *)0x0) {
												pcRam0000000005e19c60 = (code *)func_0x026009d0(&UNK_01162c7c /* constant table: int[] {1953066581, 1735279993, 778399337, 1701667139} */);
											}
											(*pcRam0000000005e19c60)(pUVar1,target);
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
		ThrowNullReferenceException();
	}

	private static void Show(BundleTabletPreview.Copy c, bool on)
	{
		uint uVar1;
		bool bVar2;
		ulong uVar3;
		UnityEngine_Object_o *x;
		UnityEngine_Renderer_array *pUVar4;
		ulong uVar5;

		if (((c != null) && (pUVar4 = c.renderers, pUVar4 != null)) && (0 < (int)pUVar4.Length)) {
			uVar5 = 0;
			uVar3 = pUVar4.Length & 0xffffffff;
			do {
				x = pUVar4[uVar5];
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Object.op_Inequality(x,null);
				if (bVar2) {
					UnityEngine_Renderer.set_forceRenderingOff(x,!on);
				}
				uVar1 = (uint)pUVar4.Length;
				uVar3 = (ulong)uVar1;
				uVar5 = uVar5 + 1;
			} while ((long)uVar5 < (long)(int)uVar1);
		}
		return;
	}

	private void Lights(bool on)
	{
		bool bVar1;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		UnityEngine_Light_o *pUVar2;

		method_00 = (ulong)on;
		Wardraft_CargoPlane_Shop_BundleTabletPreview.EnsureLights(this,method_00);
		pUVar2 = this.key;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pUVar2,null);
		if (bVar1) {
			if (this.key == null) goto LAB_0272f93c;
			UnityEngine_Behaviour.set_enabled(this.key,on);
		}
		pUVar2 = this.fill;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pUVar2,null);
		if (bVar1) {
			if (this.fill == null) goto LAB_0272f93c;
			UnityEngine_Behaviour.set_enabled(this.fill,on);
		}
		pUVar2 = this.rim;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pUVar2,null);
		if (!bVar1) {
			return;
		}
		pUVar2 = this.rim;
		if (pUVar2 != null) {
			if (pcRam0000000005e1ad28 == (code *)0x0) {
				pcRam0000000005e1ad28 = (code *)func_0x026009d0(&UNK_01171856 /* constant table: int[] {1953066581, 1735279993, 778399337, 1634231618} */);
			}
			(*pcRam0000000005e1ad28)(pUVar2,(ulong)on);
			return;
		}
		LAB_0272f93c:
		ThrowNullReferenceException();
	}

	private void Warm(BundleTabletPreview.Copy c)
	{
		uint uVar1;
		bool bVar2;
		bool bVar3;
		UnityEngine_Renderer_array *pUVar4;
		UnityEngine_GameObject_o *pUVar5;
		UnityEngine_Transform_o *__this_00;
		MethodInfo *pMVar6;
		UnityEngine_Vector3_StaticFields *pUVar7;
		Wardraft_CargoPlane_Shop_BundleTabletPreview_Copy_o *pWVar8;
		UnityEngine_Camera_o *pUVar9;
		UnityEngine_Object_o *pUVar10;
		UnityEngine_Renderer_array **ppUVar11;
		UnityEngine_Renderer_o *__this_01;
		uint uVar12;
		float fVar13;
		UnityEngine_Vector3_o value;

		if (c == null) goto LAB_0272f1b4;
		c.warm = true;
		if ((Wardraft_CargoPlane_Shop_BundleTabletPreview_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pUVar9 = Wardraft_CargoPlane_Shop_BundleTabletPreview.cam;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar2 = UnityEngine_Object.op_Equality(pUVar9,null);
		if (bVar2) {
			return;
		}
		pUVar10 = c.go;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Equality(pUVar10,null);
		if (bVar2) {
			return;
		}
		if (c.go == null) goto LAB_0272f1b4;
		pUVar4 =  UnityEngine_GameObject.GetComponentsInChildren<object>(c.go,true,  Method_UnityEngine_GameObject_GetComponentsInChildren<Renderer>__);
		ppUVar11 = &c.renderers;
		*ppUVar11 = pUVar4;
		func_0x026009b8(ppUVar11,pUVar4);
		pUVar4 = *ppUVar11;
		if (pUVar4 == null) goto LAB_0272f1b4;
		uVar1 = (uint)pUVar4.Length;
		if (0 < (int)uVar1) {
			uVar12 = 0;
			do {
				__this_01 = pUVar4[(int)uVar12];
				if (__this_01 == null) goto LAB_0272f1b4;
				UnityEngine_Renderer.set_lightProbeUsage(__this_01,0);
				UnityEngine_Renderer.set_reflectionProbeUsage(__this_01,0);
				UnityEngine_Renderer.set_shadowCastingMode(__this_01,0);
				UnityEngine_Renderer.set_receiveShadows(__this_01,false);
				pUVar5 = UnityEngine_Component.get_gameObject(__this_01);
				if (pUVar5 == null) goto LAB_0272f1b4;
				UnityEngine_GameObject.set_layer(pUVar5,0x19);
				UnityEngine_Renderer.set_forceRenderingOff(__this_01,true);
				uVar1 = (uint)pUVar4.Length;
				uVar12 = uVar12 + 1;
			} while ((int)uVar12 < (int)uVar1);
		}
		if (c.go == null) goto LAB_0272f1b4;
		bVar2 = UnityEngine_GameObject.get_activeSelf(c.go);
		if (c.go == null) goto LAB_0272f1b4;
		pMVar6 = 0x0;
		UnityEngine_GameObject.SetActive(c.go,true);
		if (c.go == null) goto LAB_0272f1b4;
		__this_00 = UnityEngine_GameObject.get_transform(c.go);
		if (__this_00 == null) goto LAB_0272f1b4;
		UnityEngine_Transform.set_localPosition(__this_00,UnityEngine_Vector3.zeroVector);
		UnityEngine_Transform.set_localRotation(__this_00,c.baseRot);
		fVar13 = c.scale;
		pUVar7 = UnityEngine_Vector3_TypeInfo.static_fields;
		value.x = (pUVar7.oneVector).x * fVar13;
		value.y = (pUVar7.oneVector).y * fVar13;
		value.z = (pUVar7.oneVector).z * fVar13;
		UnityEngine_Transform.set_localScale(__this_00,value);
		pWVar8 = this.shown;
		bVar3 = true;
		if ((pWVar8 != null) && (pWVar8 != c)) {
			pUVar10 = pWVar8.go;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pMVar6 = 0x0;
			bVar3 = UnityEngine_Object.op_Inequality(pUVar10,null);
			if (bVar3) {
				if ((this.shown == null) || (pUVar5 = this.shown.go, pUVar5 == null)) goto LAB_0272f1b4;
				bVar3 = UnityEngine_GameObject.get_activeSelf(pUVar5);
				if (bVar3) {
					if ((this.shown == null) || (pUVar5 = this.shown.go, pUVar5 == null)) goto LAB_0272f1b4;
					pMVar6 = 0x0;
					UnityEngine_GameObject.SetActive(pUVar5,false);
					bVar3 = false;
					goto LAB_0272f0b0;
				}
			}
			bVar3 = true;
		}
		LAB_0272f0b0:
		if ((Wardraft_CargoPlane_Shop_BundleTabletPreview_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_CargoPlane_Shop_BundleTabletPreview.Show(c,true,pMVar6);
		Wardraft_CargoPlane_Shop_BundleTabletPreview.Lights(this,true,pMVar6);
		Wardraft_CargoPlane_Shop_BundleTabletPreview.Aim(this,Wardraft_CargoPlane_Shop_BundleTabletPreview.scratch, pMVar6);
		if ((Wardraft_CargoPlane_Shop_BundleTabletPreview_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pUVar9 = Wardraft_CargoPlane_Shop_BundleTabletPreview.cam;
		UnityEngine_Camera.Render(pUVar9);
		if ((Wardraft_CargoPlane_Shop_BundleTabletPreview_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pUVar9 = Wardraft_CargoPlane_Shop_BundleTabletPreview.cam;
		if (pUVar9 != null) {
			pMVar6 = 0x0;
			UnityEngine_Camera.set_targetTexture(pUVar9,null);
			Wardraft_CargoPlane_Shop_BundleTabletPreview.Show(c,false,pMVar6);
			Wardraft_CargoPlane_Shop_BundleTabletPreview.Lights(this,false,pMVar6);
			if (!bVar3) {
				if ((this.shown == null) || (pUVar5 = this.shown.go, pUVar5 == null)) goto LAB_0272f1b4;
				UnityEngine_GameObject.SetActive(pUVar5,true);
			}
			if ((c == this.shown) || (bVar2)) {
				return;
			}
			pUVar5 = c.go;
			if (pUVar5 != null) {
				if (pcRam0000000005e1ae08 == (code *)0x0) {
					pcRam0000000005e1ae08 = (code *)func_0x026009d0(&UNK_01187218 /* constant table: int[] {1953066581, 1735279993, 778399337, 1701667143} */);
				}
				(*pcRam0000000005e1ae08)(pUVar5,0);
				return;
			}
		}
		LAB_0272f1b4:
		ThrowNullReferenceException();
	}

	private void EnsureFarTexture()
	{
		bool bVar1;
		int iVar2;
		int iVar3;
		UnityEngine_Texture_o *__this_00;
		MethodInfo *extraout_x1;
		UnityEngine_RenderTexture_o **ppUVar4;
		UnityEngine_RenderTexture_o *pUVar5;

		ppUVar4 = &this.rtFar;
		pUVar5 = *ppUVar4;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pUVar5,null);
		if (!bVar1) {
			pUVar5 = this.rt;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Equality(pUVar5,null);
			if (!bVar1) {
				pUVar5 = this.rt;
				if (pUVar5 != null) {
					iVar2 = (*(pUVar5.klass.vtable)._4_get_width.methodPtr) (pUVar5,(pUVar5.klass.vtable)._4_get_width.method);
					pUVar5 = this.rt;
					if (iVar2 < 0) {
						iVar2 = iVar2 + 1;
					}
					if (pUVar5 != null) {
						iVar2 = iVar2 >> 1;
						if (iVar2 < 0x11) {
							iVar2 = 0x10;
						}
						iVar3 = (*(pUVar5.klass.vtable)._6_get_height.methodPtr) (pUVar5,(pUVar5.klass.vtable)._6_get_height.method);
						if (iVar3 < 0) {
							iVar3 = iVar3 + 1;
						}
						iVar3 = iVar3 >> 1;
						if (iVar3 < 0x11) {
							iVar3 = 0x10;
						}
						__this_00 = func_0x02600c80(UnityEngine_RenderTexture_TypeInfo);
						UnityEngine_RenderTexture.ctor(__this_00,iVar2,iVar3,0x10,0);
						if (__this_00 != null) {
							UnityEngine_Object.set_name(__this_00,"TabletPreviewFar");
							if ((Wardraft_CargoPlane_Shop_BundleTabletPreview_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							iVar2 = Wardraft_CargoPlane_Shop_BundleTabletPreview.Msaa;
							if (iVar2 < 2) {
								iVar2 = 1;
							}
							UnityEngine_RenderTexture.set_antiAliasing(__this_00,iVar2);
							UnityEngine_RenderTexture.set_useMipMap(__this_00,false);
							UnityEngine_RenderTexture.set_autoGenerateMips(__this_00,false);
							UnityEngine_Texture.set_filterMode(__this_00,1);
							UnityEngine_Texture.set_wrapMode(__this_00,1);
							*ppUVar4 = __this_00;
							func_0x026009b8(ppUVar4,__this_00);
							pUVar5 = *ppUVar4;
							if (pUVar5 != null) {
								if (pcRam0000000005e1a948 == (code *)0x0) {
									pcRam0000000005e1a948 = (code *)func_0x026009d0(&UNK_01167cba /* constant table: int[] {1953066581, 1735279993, 778399337, 1684956498} */);
								}
								(*pcRam0000000005e1a948)(pUVar5);
								return;
							}
						}
					}
				}
				ThrowNullReferenceException();
			}
		}
		return;
	}

	public void Render()
	{
		bool bVar1;
		int pxHeight;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *pMVar2;
		UnityEngine_Camera_o *pUVar3;
		UnityEngine_RenderTexture_o *value;
		UnityEngine_Object_o *x;
		Wardraft_CargoPlane_Shop_BundleTabletPreview_Copy_o *c;
		UnityEngine_RenderTexture_o *pUVar4;
		float fVar5;

		if (this._Awake_k__BackingField == false) {
			return;
		}
		if ((Wardraft_CargoPlane_Shop_BundleTabletPreview_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pUVar3 = Wardraft_CargoPlane_Shop_BundleTabletPreview.cam;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Equality(pUVar3,null);
		if (bVar1) {
			return;
		}
		Wardraft_CargoPlane_Shop_BundleTabletPreview.EnsureTexture(this,method_00);
		value = this.rt;
		if (this.shown != null) {
			x = this.shown.go;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pMVar2 = 0x0;
			bVar1 = UnityEngine_Object.op_Equality(x,null);
			if (!bVar1) {
				if (this.shown == null) {
		LAB_0272fe28:
					ThrowNullReferenceException();
				}
				if (this.shown.warm != false) {
					this.lastTarget = value;
					func_0x026009b8(&this.lastTarget,value);
					fVar5 = Wardraft_CargoPlane_Shop_BundleTabletPreview.get_yaw(this,method_01);
					this._LastRenderYaw_k__BackingField = fVar5;
					c = this.shown;
					if ((Wardraft_CargoPlane_Shop_BundleTabletPreview_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_CargoPlane_Shop_BundleTabletPreview.Show(c,true,pMVar2);
					Wardraft_CargoPlane_Shop_BundleTabletPreview.Lights(this,true,pMVar2);
					Wardraft_CargoPlane_Shop_BundleTabletPreview.Aim(this,value,pMVar2);
					if (value != null) {
						pUVar3 = Wardraft_CargoPlane_Shop_BundleTabletPreview.cam;
						pxHeight = (*(value.klass.vtable)._6_get_height.methodPtr) (value,(value.klass.vtable)._6_get_height.method);
						if ((Wardraft_Cosmetics_FaultlineClock_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(Wardraft_Cosmetics_FaultlineClock_TypeInfo);
						}
						Wardraft_Cosmetics_FaultlineClock.PictureZoom(pUVar3,pxHeight,1.0);
						if ((Wardraft_CargoPlane_Shop_BundleTabletPreview_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pUVar3 = Wardraft_CargoPlane_Shop_BundleTabletPreview.cam;
						UnityEngine_Camera.Render(pUVar3);
						this._Renders_k__BackingField = this._Renders_k__BackingField + 1;
						if ((Wardraft_Cosmetics_FaultlineClock_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						Wardraft_Cosmetics_FaultlineClock.ResetZoom();
						if ((Wardraft_CargoPlane_Shop_BundleTabletPreview_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pUVar3 = Wardraft_CargoPlane_Shop_BundleTabletPreview.cam;
						if (pUVar3 != null) {
							pMVar2 = 0x0;
							UnityEngine_Camera.set_targetTexture(pUVar3,null);
							Wardraft_CargoPlane_Shop_BundleTabletPreview.Show(this.shown,false,pMVar2);
							Wardraft_CargoPlane_Shop_BundleTabletPreview.Lights(this,false,pMVar2);
							this._HasPicture_k__BackingField = true;
							this.cleared = false;
							return;
						}
					}
					goto LAB_0272fe28;
				}
			}
		}
		if (this.cleared != false) {
			pUVar4 = this.lastTarget;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(value,pUVar4);
			if (!bVar1) goto LAB_0272fe04;
		}
		pUVar4 = UnityEngine_RenderTexture.get_active();
		UnityEngine_RenderTexture.set_active(value);
		UnityEngine_GL.Clear(true,true,(UnityEngine_Color_o)ZEXT816(0));
		UnityEngine_RenderTexture.set_active(pUVar4);
		this.cleared = true;
		LAB_0272fe04:
		this.lastTarget = value;
		func_0x026009b8(&this.lastTarget,value);
		this._HasPicture_k__BackingField = false;
		return;
	}

	public void Render(bool full)
	{
		bool bVar1;
		int pxHeight;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *pMVar2;
		UnityEngine_Camera_o *pUVar3;
		UnityEngine_RenderTexture_o *value;
		UnityEngine_Object_o *x;
		Wardraft_CargoPlane_Shop_BundleTabletPreview_Copy_o *c;
		UnityEngine_RenderTexture_o *pUVar4;
		float fVar5;

		if (this._Awake_k__BackingField == false) {
			return;
		}
		if ((Wardraft_CargoPlane_Shop_BundleTabletPreview_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pUVar3 = Wardraft_CargoPlane_Shop_BundleTabletPreview.cam;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Equality(pUVar3,null);
		if (bVar1) {
			return;
		}
		Wardraft_CargoPlane_Shop_BundleTabletPreview.EnsureTexture(this,method_00);
		value = this.rt;
		if (this.shown != null) {
			x = this.shown.go;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pMVar2 = 0x0;
			bVar1 = UnityEngine_Object.op_Equality(x,null);
			if (!bVar1) {
				if (this.shown == null) {
		LAB_0272fe28:
					ThrowNullReferenceException();
				}
				if (this.shown.warm != false) {
					this.lastTarget = value;
					func_0x026009b8(&this.lastTarget,value);
					fVar5 = Wardraft_CargoPlane_Shop_BundleTabletPreview.get_yaw(this,method_01);
					this._LastRenderYaw_k__BackingField = fVar5;
					c = this.shown;
					if ((Wardraft_CargoPlane_Shop_BundleTabletPreview_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_CargoPlane_Shop_BundleTabletPreview.Show(c,true,pMVar2);
					Wardraft_CargoPlane_Shop_BundleTabletPreview.Lights(this,true,pMVar2);
					Wardraft_CargoPlane_Shop_BundleTabletPreview.Aim(this,value,pMVar2);
					if (value != null) {
						pUVar3 = Wardraft_CargoPlane_Shop_BundleTabletPreview.cam;
						pxHeight = (*(value.klass.vtable)._6_get_height.methodPtr) (value,(value.klass.vtable)._6_get_height.method);
						if ((Wardraft_Cosmetics_FaultlineClock_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(Wardraft_Cosmetics_FaultlineClock_TypeInfo);
						}
						Wardraft_Cosmetics_FaultlineClock.PictureZoom(pUVar3,pxHeight,1.0);
						if ((Wardraft_CargoPlane_Shop_BundleTabletPreview_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pUVar3 = Wardraft_CargoPlane_Shop_BundleTabletPreview.cam;
						UnityEngine_Camera.Render(pUVar3);
						this._Renders_k__BackingField = this._Renders_k__BackingField + 1;
						if ((Wardraft_Cosmetics_FaultlineClock_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						Wardraft_Cosmetics_FaultlineClock.ResetZoom();
						if ((Wardraft_CargoPlane_Shop_BundleTabletPreview_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pUVar3 = Wardraft_CargoPlane_Shop_BundleTabletPreview.cam;
						if (pUVar3 != null) {
							pMVar2 = 0x0;
							UnityEngine_Camera.set_targetTexture(pUVar3,null);
							Wardraft_CargoPlane_Shop_BundleTabletPreview.Show(this.shown,false,pMVar2);
							Wardraft_CargoPlane_Shop_BundleTabletPreview.Lights(this,false,pMVar2);
							this._HasPicture_k__BackingField = true;
							this.cleared = false;
							return;
						}
					}
					goto LAB_0272fe28;
				}
			}
		}
		if (this.cleared != false) {
			pUVar4 = this.lastTarget;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(value,pUVar4);
			if (!bVar1) goto LAB_0272fe04;
		}
		pUVar4 = UnityEngine_RenderTexture.get_active();
		UnityEngine_RenderTexture.set_active(value);
		UnityEngine_GL.Clear(true,true,(UnityEngine_Color_o)ZEXT816(0));
		UnityEngine_RenderTexture.set_active(pUVar4);
		this.cleared = true;
		LAB_0272fe04:
		this.lastTarget = value;
		func_0x026009b8(&this.lastTarget,value);
		this._HasPicture_k__BackingField = false;
		return;
	}

	private void EnsureLights()
	{
		bool bVar1;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		MethodInfo *extraout_x1_00;
		MethodInfo *in_x4;
		UnityEngine_Light_o *pUVar2;
		UnityEngine_Transform_o *x;
		UnityEngine_Vector3_o local;
		UnityEngine_Vector3_o local_00;
		UnityEngine_Vector3_o local_01;
		UnityEngine_Color_o colour;
		UnityEngine_Color_o colour_00;
		UnityEngine_Color_o colour_01;

		pUVar2 = this.key;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pUVar2,null);
		if (bVar1) {
			return;
		}
		x = this.pivot;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(x,null);
		if (bVar1) {
			return;
		}
		local.z = -0.45;
		local.x = -0.3;
		local.y = 0.38;
		colour.b = 0.88;
		colour.a = 1.0;
		colour.r = 1.0;
		colour.g = 0.95;
		pUVar2 = Wardraft_CargoPlane_Shop_BundleTabletPreview.MakeLight(this,"TabletPreviewKey",1,local,1.05,colour,1,in_x4);
		this.key = pUVar2;
		func_0x026009b8(&this.key,pUVar2);
		local_00.z = -0.35;
		local_00.x = 0.45;
		local_00.y = 0.05;
		colour_00.b = 1.0;
		colour_00.a = 1.0;
		colour_00.r = 0.72;
		colour_00.g = 0.84;
		pUVar2 = Wardraft_CargoPlane_Shop_BundleTabletPreview.MakeLight(this,"TabletPreviewFill",1,local_00,0.55,colour_00,1,in_x4);
		this.fill = pUVar2;
		func_0x026009b8();
		local_01.z = 0.55;
		local_01.x = 0.1;
		local_01.y = 0.45;
		colour_01.b = 1.0;
		colour_01.a = 1.0;
		colour_01.r = 0.85;
		colour_01.g = 0.92;
		pUVar2 = Wardraft_CargoPlane_Shop_BundleTabletPreview.MakeLight(this,"TabletPreviewRim",1,local_01,0.6,colour_01,1,in_x4);
		this.rim = pUVar2;
		func_0x026009b8();
		method_00 = 0x0;
		Wardraft_CargoPlane_Shop_BundleTabletPreview.EnsureLights(this,method_00);
		pUVar2 = this.key;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pUVar2,null);
		if (bVar1) {
			if (this.key == null) goto LAB_0272f93c;
			UnityEngine_Behaviour.set_enabled(this.key,false);
		}
		pUVar2 = this.fill;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pUVar2,null);
		if (bVar1) {
			if (this.fill == null) goto LAB_0272f93c;
			UnityEngine_Behaviour.set_enabled(this.fill,false);
		}
		pUVar2 = this.rim;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pUVar2,null);
		if (!bVar1) {
			return;
		}
		pUVar2 = this.rim;
		if (pUVar2 != null) {
			if (pcRam0000000005e1ad28 == (code *)0x0) {
				pcRam0000000005e1ad28 = (code *)func_0x026009d0(&UNK_01171856 /* constant table: int[] {1953066581, 1735279993, 778399337, 1634231618} */);
			}
			(*pcRam0000000005e1ad28)(pUVar2,0);
			return;
		}
		LAB_0272f93c:
		ThrowNullReferenceException();
	}

	private Light MakeLight(string name, LightType type, Vector3 local, float intensity, Color colour, LightRenderMode mode)
	{
		UnityEngine_GameObject_o *__this_00;
		UnityEngine_Transform_o *pUVar1;
		UnityEngine_Light_o *__this_01;
		UnityEngine_Vector3_StaticFields *pUVar2;
		float fVar3;
		float fVar4;
		float fVar5;
		float fVar6;
		UnityEngine_Vector3_o forward;
		UnityEngine_Quaternion_o value;

		fVar6 = local.z;
		fVar4 = local.y;
		fVar3 = local.x;
		__this_00 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
		UnityEngine_GameObject.ctor(__this_00,name);
		if ((__this_00 != null) && (pUVar1 = UnityEngine_GameObject.get_transform(__this_00), pUVar1 != null)) {
			UnityEngine_Transform.SetParent(pUVar1,this.pivot,false);
			pUVar1 = UnityEngine_GameObject.get_transform(__this_00);
			if (pUVar1 != null) {
				UnityEngine_Transform.set_localPosition(pUVar1,local);
				pUVar1 = UnityEngine_GameObject.get_transform(__this_00);
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar5 = SQRT(fVar6 * fVar6 + fVar3 * fVar3 + fVar4 * fVar4);
				if (fVar5 <= 1e-05) {
					pUVar2 = UnityEngine_Vector3_TypeInfo.static_fields;
					fVar3 = (pUVar2.zeroVector).x;
					fVar4 = (pUVar2.zeroVector).y;
					fVar6 = (pUVar2.zeroVector).z;
				}
				else {
					fVar3 = fVar3 / fVar5;
					fVar4 = fVar4 / fVar5;
					fVar6 = fVar6 / fVar5;
				}
				forward.y = -fVar4;
				forward.x = -fVar3;
				forward.z = -fVar6;
				value = UnityEngine_Quaternion.LookRotation(forward,UnityEngine_Vector3.upVector);
				if (pUVar1 != null) {
					UnityEngine_Transform.set_localRotation(pUVar1,value);
					__this_01 =  UnityEngine_GameObject.AddComponent<object>(__this_00,  Method_UnityEngine_GameObject_AddComponent<Light>__);
					if (__this_01 != null) {
						UnityEngine_Light.set_type(__this_01,type);
						UnityEngine_Light.set_range(__this_01,3.0);
						UnityEngine_Light.set_intensity(__this_01,intensity);
						UnityEngine_Light.set_color(__this_01,colour);
						UnityEngine_Light.set_shadows(__this_01,0);
						UnityEngine_Light.set_renderMode(__this_01,mode);
						UnityEngine_Light.set_cullingMask(__this_01,0x2000000);
						return __this_01;
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	private BundleTabletPreview.Copy Make(BundleTabletPreview.Spec s)
	{
		uint uVar1;
		bool bVar2;
		Wardraft_Arsenal_ArsenalCatalog_o *cat;
		Wardraft_CargoPlane_Shop_BundleTabletPreview_Copy_o *pWVar3;
		System_String_o *message;
		UnityEngine_Renderer_array *pUVar4;
		MethodInfo *in_x3;
		System_String_array *pSVar5;
		System_String_o **ppSVar6;
		UnityEngine_Renderer_array **ppUVar7;
		UnityEngine_Renderer_o *__this_00;
		uint uVar8;
		Wardraft_Arsenal_ArsenalItemDefinition_o *it;

		cat = Wardraft_Arsenal_ArsenalCatalog.Get();
		if (s != null) {
			if (s.kind == 0) {
				pWVar3 = Wardraft_CargoPlane_Shop_BundleTabletPreview.MakePlayer(this,s,cat,in_x3);
			}
			else {
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Object.op_Inequality(cat,null);
				it = 0x0;
				if (bVar2) {
					pSVar5 = s.ids;
					if ((pSVar5 == null) || (pSVar5.Length == 0)) {
						it = 0x0;
					}
					else {
						if ((int)pSVar5.Length == 0) goto LAB_0272ec84;
						if (cat == null) goto LAB_0272ec80;
						it = Wardraft_Arsenal_ArsenalCatalog.Find(cat,pSVar5[0]);
					}
				}
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Object.op_Equality(it,null);
				if (bVar2) {
					pSVar5 = s.ids;
					if ((pSVar5 == null) || (pSVar5.Length == 0)) {
						ppSVar6 = &"?";
		LAB_0272eb64:
						message = System_String.Concat("[BundleTablet] preview: unknown item ",*ppSVar6);
						if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Debug_TypeInfo);
						}
						UnityEngine_Debug.LogWarning(message);
						return 0x0;
					}
					if ((int)pSVar5.Length != 0) {
						ppSVar6 = pSVar5.m_Items;
						goto LAB_0272eb64;
					}
					goto LAB_0272ec84;
				}
				if (it == null) goto LAB_0272ec80;
				if (it.category == 8) {
					pWVar3 = Wardraft_CargoPlane_Shop_BundleTabletPreview.MakeBadge(this,s,it,in_x3);
				}
				else {
					pWVar3 = Wardraft_CargoPlane_Shop_BundleTabletPreview.MakeItem(this,s,it,in_x3);
				}
			}
			if (pWVar3 == null) {
				return 0x0;
			}
			if (pWVar3.go != null) {
				pUVar4 =  UnityEngine_GameObject.GetComponentsInChildren<object>(pWVar3.go,true,  Method_UnityEngine_GameObject_GetComponentsInChildren<Renderer>__);
				ppUVar7 = &pWVar3.renderers;
				*ppUVar7 = pUVar4;
				func_0x026009b8(ppUVar7,pUVar4);
				pUVar4 = *ppUVar7;
				if (pUVar4 != null) {
					uVar1 = (uint)pUVar4.Length;
					if ((int)uVar1 < 1) {
						return pWVar3;
					}
					uVar8 = 0;
					while (uVar8 < uVar1) {
						__this_00 = pUVar4[(int)uVar8];
						if (__this_00 == null) goto LAB_0272ec80;
						UnityEngine_Renderer.set_lightProbeUsage(__this_00,0);
						UnityEngine_Renderer.set_reflectionProbeUsage(__this_00,0);
						UnityEngine_Renderer.set_shadowCastingMode(__this_00,0);
						UnityEngine_Renderer.set_receiveShadows(__this_00,false);
						UnityEngine_Renderer.set_forceRenderingOff(__this_00,true);
						uVar1 = (uint)pUVar4.Length;
						uVar8 = uVar8 + 1;
						if ((int)uVar1 <= (int)uVar8) {
							return pWVar3;
						}
					}
		LAB_0272ec84:
					ThrowIndexOutOfRangeException();
				}
			}
		}
		LAB_0272ec80:
		ThrowNullReferenceException();
	}

	private GameObject NewRoot(string name)
	{
		System_String_o *name_00;
		UnityEngine_GameObject_o *__this_00;
		UnityEngine_Transform_o *__this_01;

		name_00 = System_String.Concat("TabletPreview_",name);
		__this_00 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
		UnityEngine_GameObject.ctor(__this_00,name_00);
		if (__this_00 != null) {
			UnityEngine_GameObject.set_layer(__this_00,0x19);
			__this_01 = UnityEngine_GameObject.get_transform(__this_00);
			if (__this_01 != null) {
				UnityEngine_Transform.SetParent(__this_01,this.pivot,false);
				UnityEngine_GameObject.SetActive(__this_00,false);
				return __this_00;
			}
		}
		ThrowNullReferenceException();
	}

	private BundleTabletPreview.Copy MakeItem(BundleTabletPreview.Spec s, ArsenalItemDefinition it)
	{
		int iVar1;
		uint uVar2;
		bool bVar3;
		Wardraft_Network_Items_ItemPrefabLibrary_o *x;
		Wardraft_Weapons_Gun_o *__this_00;
		Wardraft_Weapons_GunData_o *pWVar4;
		System_String_o *pSVar5;
		UnityEngine_GameObject_o *pUVar6;
		UnityEngine_Transform_o *pUVar7;
		UnityEngine_Transform_o *dst;
		Wardraft_Cosmetics_ItemSkin_o *__this_01;
		Wardraft_CargoPlane_Shop_BundleTabletPreview_Copy_o *pWVar8;
		MethodInfo *method_00;
		MethodInfo *pMVar9;
		ulong uVar10;
		Wardraft_CargoPlane_Shop_BundleTabletPreview_StaticFields *pWVar11;
		Wardraft_Network_Items_ItemPrefabLibrary_Entry_o *pWVar12;
		System_String_o *pSVar13;
		UnityEngine_Object_o *pUVar14;
		Wardraft_Network_Items_ItemPrefabLibrary_Entry_array *pWVar15;
		ulong uVar16;
		float fVar17;
		float fVar18;
		float fVar19;
		float fVar20;
		float fVar21;
		UnityEngine_Quaternion_o UVar22;
		UnityEngine_Bounds_o UStack_a8;

		if (it != null) {
			iVar1 = it.category;
			pSVar13 = it.gunKey;
			x = Wardraft_Network_Items_ItemPrefabLibrary.Get();
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar3 = UnityEngine_Object.op_Inequality(x,null);
			pUVar14 = 0x0;
			if (bVar3) {
				if (x == null) goto LAB_027313c8;
				pWVar15 = x.items;
				if ((pWVar15 == null) || ((int)pWVar15.Length < 1)) {
					pUVar14 = 0x0;
				}
				else {
					uVar16 = 0;
					uVar10 = pWVar15.Length & 0xffffffff;
					do {
						pWVar12 = pWVar15[uVar16];
						if (pWVar12 != null) {
							pUVar14 = pWVar12.prefab;
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar3 = UnityEngine_Object.op_Equality(pUVar14,null);
							if (!bVar3) {
								pUVar6 = pWVar12.prefab;
								if (pUVar6 == null) goto LAB_027313c8;
								if (iVar1 == 7) {
									pUVar14 =  UnityEngine_GameObject.GetComponent<object>(pUVar6, Method_UnityEngine_GameObject_GetComponent<Knife>__);
									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c(UnityEngine_Object_TypeInfo);
									}
									bVar3 = UnityEngine_Object.op_Inequality(pUVar14,null);
									if (bVar3) {
										if (pWVar12.prefab == null) goto LAB_027313c8;
										pUVar14 =  UnityEngine_GameObject.GetComponent<object>(pWVar12.prefab,  Method_UnityEngine_GameObject_GetComponent<Gun>__);
										if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c(UnityEngine_Object_TypeInfo);
										}
										bVar3 = UnityEngine_Object.op_Equality(pUVar14,null);
										if (bVar3) {
		LAB_0273100c:
											pUVar14 = pWVar12.prefab;
											goto LAB_02731028;
										}
									}
								}
								else {
									__this_00 =  UnityEngine_GameObject.GetComponent<object>(pUVar6, Method_UnityEngine_GameObject_GetComponent<Gun>__);
									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c(UnityEngine_Object_TypeInfo);
									}
									bVar3 = UnityEngine_Object.op_Inequality(__this_00,null);
									if (bVar3) {
										if (__this_00 == null) goto LAB_027313c8;
										pWVar4 = Wardraft_Weapons_Gun.get_BaseData(__this_00);
										if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c(UnityEngine_Object_TypeInfo);
										}
										bVar3 = UnityEngine_Object.op_Inequality(pWVar4,null);
										if (bVar3) {
											pWVar4 = Wardraft_Weapons_Gun.get_BaseData(__this_00);
											if (pWVar4 == null) goto LAB_027313c8;
											pSVar5 = UnityEngine_Object.get_name(pWVar4);
											bVar3 = System_String.op_Equality(pSVar5,pSVar13);
											if (bVar3) goto LAB_0273100c;
										}
									}
								}
							}
						}
						uVar2 = (uint)pWVar15.Length;
						uVar10 = (ulong)uVar2;
						uVar16 = uVar16 + 1;
					} while ((long)uVar16 < (long)(int)uVar2);
					pUVar14 = 0x0;
				}
			}
		LAB_02731028:
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pMVar9 = 0x0;
			bVar3 = UnityEngine_Object.op_Equality(pUVar14,null);
			if (bVar3) {
				pSVar5 = "Knife";
				if (iVar1 != 7) {
					pSVar5 = pSVar13;
				}
				pSVar13 = System_String.Concat("[BundleTablet] preview: no prefab for ",pSVar5);
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Debug_TypeInfo);
				}
				UnityEngine_Debug.LogWarning(pSVar13);
				return 0x0;
			}
			if (((s != null) && (pUVar6 = Wardraft_CargoPlane_Shop_BundleTabletPreview.NewRoot(this,s.key,pMVar9), pUVar14 != null)) && (pUVar7 = UnityEngine_GameObject.get_transform(pUVar14), pUVar6 != null)) {
				dst = UnityEngine_GameObject.get_transform(pUVar6);
				if ((Wardraft_CargoPlane_Shop_BundleTabletPreview_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_CargoPlane_Shop_BundleTabletPreview_TypeInfo);
				}
				Wardraft_CargoPlane_Shop_BundleTabletPreview.CopyVisual(pUVar7,dst,pMVar9);
				__this_01 =  UnityEngine_GameObject.AddComponent<object>(pUVar6, Method_UnityEngine_GameObject_AddComponent<ItemSkin>__);
				if (__this_01 != null) {
					__this_01.isKnife = iVar1 == 7;
					pSVar5 = "Knife";
					if (iVar1 != 7) {
						pSVar5 = pSVar13;
					}
					__this_01.key = pSVar5;
					func_0x026009b8();
					if (iVar1 != 7) {
						if ((Wardraft_Cosmetics_MagSkin_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						Wardraft_Cosmetics_MagSkin.AddPreviewMag(pUVar6,pSVar13);
					}
					pMVar9 = 0x0;
					Wardraft_Cosmetics_ItemSkin.SetSkin(__this_01,it.id);
					pUVar7 = UnityEngine_GameObject.get_transform(pUVar6);
					if ((Wardraft_CargoPlane_Shop_BundleTabletPreview_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_CargoPlane_Shop_BundleTabletPreview_TypeInfo);
					}
					Wardraft_CargoPlane_Shop_BundleTabletPreview.SetLayer(pUVar7,0x19,pMVar9);
					pUVar7 = UnityEngine_GameObject.get_transform(pUVar6);
					Wardraft_CargoPlane_Shop_BundleTabletPreview.MeshBounds(&UStack_a8,pUVar7,method_00);
					fVar17 = UStack_a8.m_Extents.x + UStack_a8.m_Extents.x;
					fVar18 = UStack_a8.m_Extents.y + UStack_a8.m_Extents.y;
					fVar19 = UStack_a8.m_Extents.z + UStack_a8.m_Extents.z;
					if (iVar1 == 7) {
						if (fVar19 <= 0.01) {
							fVar19 = 0.01;
						}
						fVar21 = fVar17;
						if (fVar17 <= fVar18) {
							fVar21 = fVar18;
						}
						fVar19 = ((this.heroSize).y * 0.8) / fVar19;
						fVar20 = (this.heroSize).x * 0.8;
						if (fVar20 < fVar21 * fVar19) {
							fVar19 = fVar20 / fVar21;
						}
						pWVar8 =  func_0x02600c80(Wardraft_CargoPlane_Shop_BundleTabletPreview_Copy_TypeInfo);
						pWVar8.mask = -1;
						pWVar8.outfit = -1;
						System_Object.ctor(pWVar8);
						pWVar8.go = pUVar6;
						func_0x026009b8(&pWVar8.go,pUVar6);
						pWVar8.scale = fVar19;
						pWVar8.radius = SQRT(fVar17 * fVar17 + fVar18 * fVar18) * 0.5;
						(pWVar8.centre).x = UStack_a8.m_Center.x;
						(pWVar8.centre).y = UStack_a8.m_Center.y;
						(pWVar8.centre).z = UStack_a8.m_Center.z;
						pWVar8.halfHeight = UStack_a8.m_Extents.z;
						if ((Wardraft_CargoPlane_Shop_BundleTabletPreview_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pWVar11 = Wardraft_CargoPlane_Shop_BundleTabletPreview_TypeInfo.static_fields;
						fVar18 = (pWVar11.KnifeUp).z;
						fVar19 = (pWVar11.KnifeUp).w;
						fVar17 = (pWVar11.KnifeUp).x;
						fVar21 = (pWVar11.KnifeUp).y;
						pWVar8.yOffset = 0.0;
						(pWVar8.baseRot).z = fVar18;
						(pWVar8.baseRot).w = fVar19;
						(pWVar8.baseRot).x = fVar17;
						(pWVar8.baseRot).y = fVar21;
						return pWVar8;
					}
					fVar21 = fVar18;
					if (fVar18 <= fVar19) {
						fVar21 = fVar19;
					}
					fVar20 = fVar17;
					if (fVar17 <= fVar21) {
						fVar20 = fVar21;
					}
					if (fVar20 <= 0.01) {
						fVar20 = 0.01;
					}
					fVar20 = ((this.heroSize).x * 0.86) / fVar20;
					fVar21 = (this.heroSize).y * 0.9;
					if (fVar21 < fVar18 * fVar20) {
						if (fVar18 <= 0.01) {
							fVar18 = 0.01;
						}
						fVar20 = fVar21 / fVar18;
					}
					pWVar8 =  func_0x02600c80(Wardraft_CargoPlane_Shop_BundleTabletPreview_Copy_TypeInfo);
					pWVar8.mask = -1;
					pWVar8.outfit = -1;
					System_Object.ctor(pWVar8);
					pWVar8.go = pUVar6;
					func_0x026009b8(&pWVar8.go,pUVar6);
					pWVar8.scale = fVar20;
					pWVar8.radius = SQRT(fVar17 * fVar17 + fVar19 * fVar19) * 0.5;
					(pWVar8.centre).x = UStack_a8.m_Center.x;
					(pWVar8.centre).y = UStack_a8.m_Center.y;
					(pWVar8.centre).z = UStack_a8.m_Center.z;
					pWVar8.halfHeight = UStack_a8.m_Extents.y;
					UVar22 = UnityEngine_Quaternion.Internal_FromEulerRad((UnityEngine_Vector3_o)(ZEXT412(0x3fc90fdb) << 0x20));
					(pWVar8.baseRot).x = UVar22.x;
					(pWVar8.baseRot).y = UVar22.y;
					(pWVar8.baseRot).z = UVar22.z;
					(pWVar8.baseRot).w = UVar22.w;
					fVar18 = UStack_a8.m_Extents.y * fVar20 + (this.heroSize).y * -0.4;
					if (0.0 < fVar18) {
						fVar18 = 0.0;
					}
					pWVar8.yOffset = fVar18;
					return pWVar8;
				}
			}
		}
		LAB_027313c8:
		ThrowNullReferenceException();
	}

	private float StandOnPedestal(float halfHeightScaled)
	{
		float fVar1;

		fVar1 = halfHeightScaled + (this.heroSize).y * -0.4;
		if (0.0 < fVar1) {
			fVar1 = 0.0;
		}
		return fVar1;
	}

	private BundleTabletPreview.Copy MakeBadge(BundleTabletPreview.Spec s, ArsenalItemDefinition it)
	{
		uint uVar1;
		bool bVar2;
		UnityEngine_GameObject_o *__this_00;
		UnityEngine_GameObject_o *original;
		UnityEngine_Transform_o *pUVar3;
		System_String_o *pSVar4;
		System_Object_array *pSVar5;
		Wardraft_CargoPlane_Shop_BundleTabletPreview_Copy_o *__this_01;
		MethodInfo *method_00;
		MethodInfo *method_01;
		ulong uVar6;
		ulong uVar7;
		UnityEngine_Quaternion_StaticFields *pUVar8;
		UnityEngine_Object_o *pUVar9;
		void *pvVar10;
		ulong uVar11;
		long lVar12;
		float fVar13;
		float fVar14;
		float fVar15;
		float fVar16;
		float fVar17;
		float fVar18;
		float fVar19;
		float fVar20;
		float fVar21;
		UnityEngine_Vector3_o UVar22;
		UnityEngine_Quaternion_o UVar23;
		UnityEngine_Bounds_o UStack_b8;

		if (it != null) {
			pUVar9 = it.wearPrefab;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(pUVar9,null);
			pUVar9 = 0x0;
			if (bVar2) {
				if (it.wearPrefab == null) goto LAB_02731948;
				pUVar9 =  UnityEngine_GameObject.GetComponent<object>(it.wearPrefab,  Method_UnityEngine_GameObject_GetComponent<CosmeticPiece>__);
			}
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			method_01 = 0x0;
			bVar2 = UnityEngine_Object.op_Equality(pUVar9,null);
			if (bVar2) {
		LAB_027317c4:
				pSVar4 = System_String.Concat("[BundleTablet] preview: badge has no pieces: ",it.id);
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Debug_TypeInfo);
				}
				UnityEngine_Debug.LogWarning(pSVar4);
				return 0x0;
			}
			if (pUVar9 != null) {
				if ((pUVar9[1].monitor == (void *)0x0) || (*(long *)((long)pUVar9[1].monitor + 0x18) == 0)) goto LAB_027317c4;
				if (s != null) {
					__this_00 = Wardraft_CargoPlane_Shop_BundleTabletPreview.NewRoot(this,s.key,method_01);
					pvVar10 = pUVar9[1].monitor;
					if (pvVar10 != (void *)0x0) {
						if (0 < (int)*(ulong *)((long)pvVar10 + 0x18)) {
							uVar11 = 0;
							uVar6 = *(ulong *)((long)pvVar10 + 0x18) & 0xffffffff;
							do {
								if (uVar6 <= uVar11) {
		LAB_02731944:
									ThrowIndexOutOfRangeException();
								}
								lVar12 = *(long *)((long)pvVar10 + uVar11 * 8 + 0x20);
								if (lVar12 != 0) {
									pUVar9 = *(UnityEngine_Object_o **)(lVar12 + 0x10);
									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									method_01 = 0x0;
									bVar2 = UnityEngine_Object.op_Equality(pUVar9,null);
									if (!bVar2) {
										if ((*(UnityEngine_Component_o **)(lVar12 + 0x10) == null) || (original = UnityEngine_Component.get_gameObject(*(UnityEngine_Component_o **)(lVar12 + 0x10)), __this_00 == null)) goto LAB_02731948;
										pUVar3 = UnityEngine_GameObject.get_transform(__this_00);
										if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c(UnityEngine_Object_TypeInfo);
										}
										pUVar9 =  UnityEngine_Object.Instantiate<object>(original,pUVar3,false,  Method_UnityEngine_Object_Instantiate<GameObject>__);
										if ((*(UnityEngine_Object_o **)(lVar12 + 0x10) == null) || (pSVar4 = UnityEngine_Object.get_name(*(UnityEngine_Object_o **)(lVar12 + 0x10)), pUVar9 == null)) goto LAB_02731948;
										UnityEngine_Object.set_name(pUVar9,pSVar4);
										pUVar3 = UnityEngine_GameObject.get_transform(pUVar9);
										if ((*(UnityEngine_Transform_o **)(lVar12 + 0x10) == null) || (UVar22 = UnityEngine_Transform.get_localPosition(*(UnityEngine_Transform_o **)(lVar12 + 0x10)), pUVar3 == null)) goto LAB_02731948;
										UnityEngine_Transform.set_localPosition(pUVar3,UVar22);
										pUVar3 = UnityEngine_GameObject.get_transform(pUVar9);
										if ((*(UnityEngine_Transform_o **)(lVar12 + 0x10) == null) || (UVar23 = UnityEngine_Transform.get_localRotation(*(UnityEngine_Transform_o **)(lVar12 + 0x10)), pUVar3 == null)) goto LAB_02731948;
										UnityEngine_Transform.set_localRotation(pUVar3,UVar23);
										pUVar3 = UnityEngine_GameObject.get_transform(pUVar9);
										if ((*(UnityEngine_Transform_o **)(lVar12 + 0x10) == null) || (UVar22 = UnityEngine_Transform.get_localScale(*(UnityEngine_Transform_o **)(lVar12 + 0x10)), pUVar3 == null)) goto LAB_02731948;
										UnityEngine_Transform.set_localScale(pUVar3,UVar22);
										Wardraft_Cosmetics_CosmeticPiece.Strip(pUVar9);
										method_01 = Method_UnityEngine_GameObject_GetComponentsInChildren<CosmeticVisibility>__;
										pSVar5 = UnityEngine_GameObject.GetComponentsInChildren<object>(pUVar9,true,  Method_UnityEngine_GameObject_GetComponentsInChildren<CosmeticVisibility>__);
										if (pSVar5 == null) goto LAB_02731948;
										if (0 < (int)pSVar5.Length) {
											uVar6 = 0;
											uVar7 = pSVar5.Length & 0xffffffff;
											do {
												if (uVar7 <= uVar6) goto LAB_02731944;
												pUVar9 = pSVar5[uVar6];
												if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
												}
												UnityEngine_Object.Destroy(pUVar9);
												uVar1 = (uint)pSVar5.Length;
												uVar7 = (ulong)uVar1;
												uVar6 = uVar6 + 1;
											} while ((long)uVar6 < (long)(int)uVar1);
										}
									}
								}
								uVar6 = (ulong)*(uint *)((long)pvVar10 + 0x18);
								uVar11 = uVar11 + 1;
							} while ((long)uVar11 < (long)(int)*(uint *)((long)pvVar10 + 0x18));
						}
						if (__this_00 != null) {
							pUVar3 = UnityEngine_GameObject.get_transform(__this_00);
							if ((Wardraft_CargoPlane_Shop_BundleTabletPreview_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(Wardraft_CargoPlane_Shop_BundleTabletPreview_TypeInfo);
							}
							Wardraft_CargoPlane_Shop_BundleTabletPreview.SetLayer(pUVar3,0x19,method_01);
							pUVar3 = UnityEngine_GameObject.get_transform(__this_00);
							Wardraft_CargoPlane_Shop_BundleTabletPreview.MeshBounds(&UStack_b8,pUVar3,method_00);
							fVar21 = UStack_b8.m_Extents.x + UStack_b8.m_Extents.x;
							fVar20 = UStack_b8.m_Extents.z + UStack_b8.m_Extents.z;
							if (fVar20 <= fVar21) {
								pUVar8 = UnityEngine_Quaternion_TypeInfo.static_fields;
								fVar16 = (pUVar8.identityQuaternion).x;
								fVar17 = (pUVar8.identityQuaternion).y;
								fVar18 = (pUVar8.identityQuaternion).z;
								fVar19 = (pUVar8.identityQuaternion).w;
							}
							else {
								UVar23 = UnityEngine_Quaternion.Internal_FromEulerRad((UnityEngine_Vector3_o)(ZEXT412(0x3fc90fdb) << 0x20));
								fVar19 = UVar23.w;
								fVar18 = UVar23.z;
								fVar17 = UVar23.y;
								fVar16 = UVar23.x;
							}
							fVar13 = UStack_b8.m_Extents.y + UStack_b8.m_Extents.y;
							if (UStack_b8.m_Extents.y + UStack_b8.m_Extents.y <= fVar20) {
								fVar13 = fVar20;
							}
							fVar15 = fVar21;
							if (fVar21 <= fVar13) {
								fVar15 = fVar13;
							}
							if (fVar15 <= 0.005) {
								fVar15 = 0.005;
							}
							fVar13 = (this.heroSize).y * 0.62;
							fVar14 = (this.heroSize).x * 0.62;
							if (fVar14 <= fVar13) {
								fVar13 = fVar14;
							}
							__this_01 =  func_0x02600c80(Wardraft_CargoPlane_Shop_BundleTabletPreview_Copy_TypeInfo);
							__this_01.mask = -1;
							__this_01.outfit = -1;
							System_Object.ctor(__this_01);
							__this_01.go = __this_00;
							func_0x026009b8(&__this_01.go,__this_00);
							__this_01.scale = fVar13 / fVar15;
							__this_01.radius = SQRT(fVar21 * fVar21 + fVar20 * fVar20) * 0.5;
							(__this_01.baseRot).x = fVar16;
							(__this_01.baseRot).y = fVar17;
							(__this_01.baseRot).z = fVar18;
							(__this_01.baseRot).w = fVar19;
							(__this_01.centre).x = UStack_b8.m_Center.x;
							(__this_01.centre).y = UStack_b8.m_Center.y;
							(__this_01.centre).z = UStack_b8.m_Center.z;
							__this_01.halfHeight = UStack_b8.m_Extents.y;
							fVar20 = UStack_b8.m_Extents.y * (fVar13 / fVar15) + (this.heroSize).y * -0.4;
							if (0.0 < fVar20) {
								fVar20 = 0.0;
							}
							__this_01.yOffset = fVar20;
							return __this_01;
						}
					}
				}
			}
		}
		LAB_02731948:
		ThrowNullReferenceException();
	}

	private BundleTabletPreview.Copy MakePlayer(BundleTabletPreview.Spec s, ArsenalCatalog cat)
	{
		uint uVar1;
		byte bVar2;
		byte bVar3;
		System_String_o **ppSVar4;
		bool bVar5;
		bool bVar6;
		int iVar7;
		int iVar8;
		UnityEngine_Object_o *pUVar9;
		UnityEngine_GameObject_o *pUVar10;
		UnityEngine_Object_o *__this_00;
		System_Object_array *pSVar11;
		System_String_o *pSVar12;
		UnityEngine_Transform_o *parent;
		Wardraft_Cosmetics_CosmeticCode_o *__this_01;
		Wardraft_Cosmetics_CosmeticWearer_o *__this_02;
		Wardraft_CargoPlane_Shop_BundleTabletPreview_Copy_o *__this_03;
		MethodInfo *method_00;
		MethodInfo *pMVar13;
		ulong uVar14;
		UnityEngine_Object_c *pUVar15;
		Wardraft_Arsenal_ArsenalItemDefinition_o *x;
		int iVar16;
		UnityEngine_Transform_o *pUVar17;
		System_String_array *pSVar18;
		ulong uVar19;
		UnityEngine_Object_o *pUVar20;
		UnityEngine_Object_o *__this_04;
		float fVar21;
		float fVar22;
		float fVar23;
		float fVar24;
		UnityEngine_Vector3_o forward;
		UnityEngine_Quaternion_o UVar25;
		int iStack_b0;
		UnityEngine_Bounds_o UStack_a8;
		undefined8 uStack_88;

		uStack_88 = 0;
		pUVar9 =  UnityEngine_Resources.Load<object>("PhotonVR/Player", Method_UnityEngine_Resources_Load<GameObject>__);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar5 = UnityEngine_Object.op_Inequality(pUVar9,null);
		pUVar17 = 0x0;
		if (bVar5) {
			if ((pUVar9 == null) || (pUVar17 = UnityEngine_GameObject.get_transform(pUVar9), pUVar17 == null)) goto LAB_02730d00;
			pUVar17 = UnityEngine_Transform.Find(pUVar17,"PlayerModel");
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar5 = UnityEngine_Object.op_Equality(pUVar17,null);
		if (bVar5) {
			if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UnityEngine_Debug.LogWarning("[BundleTablet] preview: PhotonVR/Player PlayerModel not found");
			return 0x0;
		}
		pUVar9 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
		UnityEngine_GameObject.ctor(pUVar9,"TabletPreviewHolder");
		if ((pUVar9 != null) && (UnityEngine_GameObject.SetActive(pUVar9,false), pUVar17 != null)) {
			pUVar10 = UnityEngine_Component.get_gameObject(pUVar17);
			pUVar17 = UnityEngine_GameObject.get_transform(pUVar9);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			__this_00 =  UnityEngine_Object.Instantiate<object>(pUVar10,pUVar17, Method_UnityEngine_Object_Instantiate<GameObject>__);
			iVar16 = 0;
			do {
				if ((__this_00 == null) || (pSVar11 = UnityEngine_GameObject.GetComponentsInChildren<object>(__this_00,true,  Method_UnityEngine_GameObject_GetComponentsInChildren<Component>__), pSVar11 == null)) goto LAB_02730d00;
				if ((int)pSVar11.Length < 1) {
					bVar5 = false;
				}
				else {
					bVar5 = false;
					uVar19 = 0;
					uVar14 = pSVar11.Length & 0xffffffff;
					do {
						if (uVar14 <= uVar19) goto LAB_02730cfc;
						pUVar20 = pSVar11[uVar19];
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar6 = UnityEngine_Object.op_Equality(pUVar20,null);
						if (!bVar6) {
							if (pUVar20 != null) {
								pUVar15 = pUVar20.klass;
								bVar2 = (pUVar15._2).naturalAligment;
								bVar3 = (UnityEngine_Transform_TypeInfo._2).naturalAligment;
								if ((((bVar3 <= bVar2) && ((pUVar15._2).typeHierarchy[(ulong)bVar3 - 1] == UnityEngine_Transform_TypeInfo)) || ((bVar3 = (UnityEngine_Renderer_TypeInfo._2).naturalAligment, bVar3 <= bVar2 && ((pUVar15._2).typeHierarchy[(ulong)bVar3 - 1] == UnityEngine_Renderer_TypeInfo)))) || (pUVar15 == UnityEngine_MeshFilter_TypeInfo)) goto LAB_0273055c;
							}
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							UnityEngine_Object.DestroyImmediate(pUVar20);
							bVar5 = true;
						}
		LAB_0273055c:
						uVar1 = (uint)pSVar11.Length;
						uVar14 = (ulong)uVar1;
						uVar19 = uVar19 + 1;
					} while ((long)uVar19 < (long)(int)uVar1);
				}
				iVar16 = iVar16 + 1;
			} while ((iVar16 != 8) && (bVar5));
			pMVar13 = Method_UnityEngine_GameObject_GetComponentsInChildren<Renderer>__;
			pSVar11 = UnityEngine_GameObject.GetComponentsInChildren<object>(__this_00,true,  Method_UnityEngine_GameObject_GetComponentsInChildren<Renderer>__);
			if (pSVar11 != null) {
				if ((int)pSVar11.Length < 1) {
					pUVar20 = 0x0;
				}
				else {
					pUVar20 = 0x0;
					uVar19 = 0;
					uVar14 = pSVar11.Length & 0xffffffff;
					do {
						if (uVar14 <= uVar19) goto LAB_02730cfc;
						__this_04 = pSVar11[uVar19];
						if (__this_04 == null) {
		LAB_027306f8:
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							UnityEngine_Object.DestroyImmediate(__this_04);
						}
						else {
							bVar2 = (UnityEngine_SkinnedMeshRenderer_TypeInfo._2).naturalAligment;
							if (((__this_04.klass._2).naturalAligment < bVar2) || ((__this_04.klass._2).typeHierarchy[(ulong)bVar2 - 1] != UnityEngine_SkinnedMeshRenderer_TypeInfo)) goto LAB_027306f8;
							pSVar12 = UnityEngine_Object.get_name(__this_04);
							pMVar13 = 0x0;
							bVar5 = System_String.op_Equality(pSVar12,"WardraftPlayer");
							if (!bVar5) goto LAB_027306f8;
							bVar2 = (UnityEngine_SkinnedMeshRenderer_TypeInfo._2).naturalAligment;
							if (((__this_04.klass._2).naturalAligment < bVar2) || ((__this_04.klass._2).typeHierarchy[(ulong)bVar2 - 1] != UnityEngine_SkinnedMeshRenderer_TypeInfo)) {
								ThrowInvalidCastException(__this_04);
							}
							UnityEngine_SkinnedMeshRenderer.set_updateWhenOffscreen(__this_04,true);
							UnityEngine_SkinnedMeshRenderer.set_skinnedMotionVectors(__this_04,false);
							UnityEngine_Renderer.set_shadowCastingMode(__this_04,0);
							UnityEngine_Renderer.set_receiveShadows(__this_04,false);
							UnityEngine_Renderer.set_enabled(__this_04,true);
							pMVar13 = 0x0;
							UnityEngine_Renderer.set_forceRenderingOff(__this_04,false);
							pUVar20 = __this_04;
						}
						uVar1 = (uint)pSVar11.Length;
						uVar14 = (ulong)uVar1;
						uVar19 = uVar19 + 1;
					} while ((long)uVar19 < (long)(int)uVar1);
				}
				if (s != null) {
					pUVar10 = Wardraft_CargoPlane_Shop_BundleTabletPreview.NewRoot(this,s.key,pMVar13);
					pUVar17 = UnityEngine_GameObject.get_transform(__this_00);
					if ((pUVar10 != null) && (parent = UnityEngine_GameObject.get_transform(pUVar10), pUVar17 != null)) {
						UnityEngine_Transform.SetParent(pUVar17,parent,false);
						pUVar17 = UnityEngine_GameObject.get_transform(__this_00);
						if (pUVar17 != null) {
							UnityEngine_Transform.set_localPosition(pUVar17,UnityEngine_Vector3.zeroVector);
							pUVar17 = UnityEngine_GameObject.get_transform(__this_00);
							if (pUVar17 != null) {
								UnityEngine_Transform.set_localRotation(pUVar17,UnityEngine_Quaternion.identityQuaternion);
								pUVar17 = UnityEngine_GameObject.get_transform(__this_00);
								if (pUVar17 != null) {
									UnityEngine_Transform.set_localScale(pUVar17,UnityEngine_Vector3.oneVector);
									pMVar13 = 0x0;
									UnityEngine_Object.set_name(__this_00,"PlayerPreview");
									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									UnityEngine_Object.Destroy(pUVar9);
									pUVar17 = UnityEngine_GameObject.get_transform(pUVar10);
									if ((Wardraft_CargoPlane_Shop_BundleTabletPreview_TypeInfo._2).cctor_finished == 0)
									{
										func_0x02600b6c(Wardraft_CargoPlane_Shop_BundleTabletPreview_TypeInfo);
									}
									Wardraft_CargoPlane_Shop_BundleTabletPreview.SetLayer(pUVar17,0x19,pMVar13);
									bVar5 = UnityEngine_Object.op_Inequality(pUVar20,null);
									if (bVar5) {
										pUVar17 = UnityEngine_GameObject.get_transform(pUVar10);
										if (pUVar17 == null) goto LAB_02730d00;
										forward = UnityEngine_Transform.get_forward(pUVar17);
										Wardraft_Cosmetics_PlayerPreviewPose.ArmsDown(pUVar20,forward);
									}
									__this_01 =  func_0x02600c80(Wardraft_Cosmetics_CosmeticCode_TypeInfo);
									Wardraft_Cosmetics_CosmeticCode.ctor(__this_01);
									pSVar18 = s.ids;
									if ((pSVar18 != null) || (pSVar18 = func_0x02600adc(string___TypeInfo,0), pSVar18 != null)) {
										if ((int)pSVar18.Length < 1) {
											iVar16 = -1;
											iStack_b0 = -1;
										}
										else {
											uVar19 = 0;
											uVar14 = pSVar18.Length & 0xffffffff;
											iVar16 = -1;
											iStack_b0 = -1;
											do {
												if (uVar14 <= uVar19) {
		LAB_02730cfc:
													ThrowIndexOutOfRangeException();
												}
												pSVar12 = pSVar18[uVar19];
												if ((Wardraft_Cosmetics_PlayerColors_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
												}
												iVar7 = Wardraft_Cosmetics_PlayerColors.MaskIndex(pSVar12);
												uStack_88._4_4_ = iVar7;
												iVar8 = Wardraft_Cosmetics_PlayerColors.OutfitIndex(pSVar12);
												iVar7 = uStack_88._4_4_;
												uStack_88 = CONCAT44(uStack_88._4_4_,iVar8);
												if (uStack_88._4_4_ < 0) {
													if (iVar8 < 0) {
														if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
															func_0x02600b6c();
														}
														bVar5 = UnityEngine_Object.op_Inequality(cat,null);
														x = 0x0;
														if (bVar5) {
															if (cat == null) goto LAB_02730d00;
															x = Wardraft_Arsenal_ArsenalCatalog.Find(cat,pSVar12);
														}
														if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
															func_0x02600b6c();
														}
														bVar5 = UnityEngine_Object.op_Equality(x,null);
														if (!bVar5) {
															if (x == null) goto LAB_02730d00;
															ppSVar4 = &__this_01.badge;
															if ((x.category == 8) || (ppSVar4 = &__this_01.helmet, x.category == 0)) {
																if (__this_01 == null) goto LAB_02730d00;
																*ppSVar4 = pSVar12;
																func_0x026009b8(ppSVar4,pSVar12);
															}
														}
													}
													else {
														if (iVar8 == 0) {
															pSVar12 = 0x0;
														}
														else {
															pSVar12 = System_Int32.ToString((int)&uStack_88);
														}
														if (__this_01 == null) goto LAB_02730d00;
														__this_01.outfit = pSVar12;
														func_0x026009b8();
														iStack_b0 = iVar8;
													}
												}
												else {
													if (uStack_88._4_4_ == 0) {
														pSVar12 = 0x0;
													}
													else {
														pSVar12 = System_Int32.ToString((int)&uStack_88 + 4);
													}
													if (__this_01 == null) goto LAB_02730d00;
													__this_01.mask = pSVar12;
													func_0x026009b8(&__this_01.mask);
													iVar16 = iVar7;
												}
												uVar1 = (uint)pSVar18.Length;
												uVar14 = (ulong)uVar1;
												uVar19 = uVar19 + 1;
											} while ((long)uVar19 < (long)(int)uVar1);
										}
										UnityEngine_GameObject.SetActive(pUVar10,true);
										__this_02 = Wardraft_Cosmetics_CosmeticWearer.On(__this_00,false,false);
										if ((__this_01 != null) && (pSVar12 = Wardraft_Cosmetics_CosmeticCode.Encode(__this_01), __this_02 != null)) {
											pMVar13 = 0x0;
											Wardraft_Cosmetics_CosmeticWearer.Apply(__this_02,pSVar12);
											pUVar17 = UnityEngine_GameObject.get_transform(pUVar10);
											if ((Wardraft_CargoPlane_Shop_BundleTabletPreview_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c(Wardraft_CargoPlane_Shop_BundleTabletPreview_TypeInfo);
											}
											Wardraft_CargoPlane_Shop_BundleTabletPreview.SetLayer(pUVar17,0x19,pMVar13);
											pUVar17 = UnityEngine_GameObject.get_transform(pUVar10);
											Wardraft_CargoPlane_Shop_BundleTabletPreview.SkinnedBounds(&UStack_a8,pUVar17,method_00);
											UnityEngine_GameObject.SetActive(pUVar10,false);
											fVar23 = SQRT((UStack_a8.m_Extents.x + UStack_a8.m_Extents.x) * (UStack_a8.m_Extents.x + UStack_a8.m_Extents.x) + (UStack_a8.m_Extents.z + UStack_a8.m_Extents.z) * (UStack_a8.m_Extents.z + UStack_a8.m_Extents.z)) * 0.5;
											fVar21 = UStack_a8.m_Extents.y + UStack_a8.m_Extents.y;
											if (UStack_a8.m_Extents.y + UStack_a8.m_Extents.y <= 0.05) {
												fVar21 = 0.05;
											}
											fVar21 = ((this.heroSize).y * 0.84) / fVar21;
											fVar22 = (this.heroSize).x * 0.95;
											fVar24 = fVar22 / (fVar23 + fVar23);
											if (fVar21 * (fVar23 + fVar23) <= fVar22) {
												fVar24 = fVar21;
											}
											__this_03 =  func_0x02600c80(Wardraft_CargoPlane_Shop_BundleTabletPreview_Copy_TypeInfo);
											__this_03.mask = -1;
											__this_03.outfit = -1;
											System_Object.ctor(__this_03);
											__this_03.go = pUVar10;
											func_0x026009b8(&__this_03.go,pUVar10);
											__this_03.scale = fVar24;
											__this_03.radius = fVar23;
											(__this_03.centre).x = UStack_a8.m_Center.x;
											(__this_03.centre).y = UStack_a8.m_Center.y;
											(__this_03.centre).z = UStack_a8.m_Center.z;
											__this_03.halfHeight = UStack_a8.m_Extents.y;
											UVar25 = UnityEngine_Quaternion.Internal_FromEulerRad((UnityEngine_Vector3_o)(ZEXT412(0x40490fdb) << 0x20));
											(__this_03.baseRot).x = UVar25.x;
											(__this_03.baseRot).y = UVar25.y;
											(__this_03.baseRot).z = UVar25.z;
											(__this_03.baseRot).w = UVar25.w;
											__this_03.wearer = __this_02;
											func_0x026009b8(&__this_03.wearer,__this_02);
											__this_03.mask = iVar16;
											__this_03.outfit = iStack_b0;
											__this_03.yOffset = (this.heroSize).y * -0.06;
											return __this_03;
										}
									}
								}
							}
						}
					}
				}
			}
		}
		LAB_02730d00:
		ThrowNullReferenceException();
	}

	private static void CopyVisual(Transform src, Transform dst)
	{
		byte bVar1;
		ushort uVar2;
		ushort uVar3;
		bool bVar4;
		int iVar5;
		uint uVar6;
		UnityEngine_Object_o *x;
		UnityEngine_Object_o *x_00;
		UnityEngine_Object_o *pUVar7;
		UnityEngine_Material_o *pUVar8;
		System_String_o *pSVar9;
		System_String_o *this;
		UnityEngine_GameObject_o *pUVar10;
		UnityEngine_MeshFilter_o *__this_00;
		UnityEngine_Mesh_o *value;
		UnityEngine_Renderer_o *__this_01;
		UnityEngine_Material_array *value_00;
		System_Collections_IEnumerator_o *pSVar11;
		VirtualInvokeData *pVVar12;
		UnityEngine_Transform_o *__this_02;
		UnityEngine_Transform_o *pUVar13;
		long *plVar14;
		undefined8 *puVar15;
		MethodInfo *method_00;
		System_Collections_IEnumerator_c *pSVar16;
		long lVar17;
		ulong uVar18;
		int *piVar19;
		UnityEngine_Quaternion_o value_01;
		UnityEngine_Vector3_o UVar20;

		if (src == null) goto LAB_027320d0;
		x =  UnityEngine_Component.GetComponent<object>(src, Method_UnityEngine_Component_GetComponent<MeshFilter>__);
		x_00 =  UnityEngine_Component.GetComponent<object>(src, Method_UnityEngine_Component_GetComponent<MeshRenderer>__);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar4 = UnityEngine_Object.op_Inequality(x_00,null);
		pSVar9 = "";
		if (bVar4) {
			if (x_00 == null) goto LAB_027320d0;
			pUVar7 =  UnityEngine_Renderer.get_sharedMaterial(x_00);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar4 = UnityEngine_Object.op_Inequality(pUVar7,null);
			pSVar9 = "";
			if (bVar4) {
				pUVar8 = UnityEngine_Renderer.get_sharedMaterial(x_00);
				if (pUVar8 == null) goto LAB_027320d0;
				pUVar7 = UnityEngine_Material.get_shader(pUVar8);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar4 = UnityEngine_Object.op_Inequality(pUVar7,null);
				pSVar9 = "";
				if (bVar4) {
					pUVar8 = UnityEngine_Renderer.get_sharedMaterial(x_00);
					if ((pUVar8 == null) || (pUVar7 =  UnityEngine_Material.get_shader(pUVar8), pUVar7 == null)) goto LAB_027320d0;
					pSVar9 = UnityEngine_Object.get_name(pUVar7);
				}
			}
		}
		this = UnityEngine_Object.get_name(src);
		if (this == null) goto LAB_027320d0;
		iVar5 = System_String.IndexOf(this,"Flash",5);
		if (iVar5 < 0) {
			if (pSVar9 == null) goto LAB_027320d0;
			iVar5 = System_String.IndexOf(pSVar9,"Particle",5);
			if (-1 < iVar5) goto LAB_02731c70;
			uVar6 = System_String.IndexOf(pSVar9,"Additive",5);
			uVar6 = ~uVar6 >> 0x1f;
		}
		else {
		LAB_02731c70:
			uVar6 = 1;
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar4 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar4) {
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar4 = UnityEngine_Object.op_Inequality(x_00,null);
			if (bVar4) {
				if (x_00 != null) {
					bVar4 = UnityEngine_Renderer.get_enabled(x_00);
					if (!bVar4) goto LAB_02731da0;
					pUVar10 = UnityEngine_Component.get_gameObject(src);
					if (pUVar10 != null) {
						bVar4 = UnityEngine_GameObject.get_activeSelf(pUVar10);
						if ((uVar6 != 0) || (!bVar4)) goto LAB_02731da0;
						if ((dst != null) && (((pUVar10 = UnityEngine_Component.get_gameObject(dst), pUVar10 != 0x0 && (__this_00 =  UnityEngine_GameObject.AddComponent<object>(pUVar10, Method_UnityEngine_GameObject_AddComponent<MeshFilter>__), x != null)) && (value = UnityEngine_MeshFilter.get_sharedMesh(x), __this_00 != null)))) {
							UnityEngine_MeshFilter.set_sharedMesh(__this_00,value);
							pUVar10 = UnityEngine_Component.get_gameObject(dst);
							if (pUVar10 != null) {
								__this_01 =  UnityEngine_GameObject.AddComponent<object>(pUVar10, Method_UnityEngine_GameObject_AddComponent<MeshRenderer>__);
								value_00 = UnityEngine_Renderer.get_sharedMaterials(x_00);
								if (__this_01 != null) {
									UnityEngine_Renderer.set_sharedMaterials(__this_01,value_00);
									UnityEngine_Renderer.set_shadowCastingMode(__this_01,0);
									UnityEngine_Renderer.set_receiveShadows(__this_01,false);
									goto LAB_02731da0;
								}
							}
						}
					}
				}
		LAB_027320d0:
				ThrowNullReferenceException();
			}
		}
		LAB_02731da0:
		pSVar11 = UnityEngine_Transform.GetEnumerator(src);
		do {
			pSVar16 = pSVar11.klass;
			uVar2._0_1_ = (pSVar16._2).rank;
			uVar2._1_1_ = (pSVar16._2).minimumAlignment;
			uVar18 = (ulong)uVar2;
			if (uVar18 != 0) {
				piVar19 = &((pSVar16._1).interfaceOffsets).offset;
				do {
					if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar19 + -2)).interfaceType == System_Collections_IEnumerator_TypeInfo) {
						pVVar12 = pSVar16.vtable + *piVar19;
						goto LAB_02731e28;
					}
					uVar18 = uVar18 - 1;
					piVar19 = piVar19 + 4;
				} while (uVar18 != 0);
			}
			pVVar12 = (VirtualInvokeData *) func_0x025e35b8(pSVar11,System_Collections_IEnumerator_TypeInfo,0);
		LAB_02731e28:
			uVar18 = (*pVVar12.methodPtr)(pSVar11,pVVar12.method);
			if ((uVar18 & 1) == 0) {
				plVar14 = (long *)func_0x02600b70(pSVar11,System_IDisposable_TypeInfo);
				if (plVar14 == (long *)0x0) {
					return;
				}
				lVar17 = *plVar14;
				uVar18 = (ulong)*(ushort *)(lVar17 + 0x12e);
				if (uVar18 == 0) goto LAB_0273203c;
				piVar19 = (int *)(*(long *)(lVar17 + 0xb0) + 8);
				break;
			}
			pSVar16 = pSVar11.klass;
			uVar3._0_1_ = (pSVar16._2).rank;
			uVar3._1_1_ = (pSVar16._2).minimumAlignment;
			uVar18 = (ulong)uVar3;
			if (uVar18 != 0) {
				piVar19 = &((pSVar16._1).interfaceOffsets).offset;
				do {
					if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar19 + -2)).interfaceType == System_Collections_IEnumerator_TypeInfo) {
						pVVar12 = pSVar16.vtable + (*piVar19 + 1);
						goto LAB_02731e88;
					}
					uVar18 = uVar18 - 1;
					piVar19 = piVar19 + 4;
				} while (uVar18 != 0);
			}
			pVVar12 = (VirtualInvokeData *) func_0x025e35b8(pSVar11,System_Collections_IEnumerator_TypeInfo,1);
		LAB_02731e88:
			__this_02 = (*pVVar12.methodPtr)(pSVar11,pVVar12.method);
			bVar1 = (UnityEngine_Transform_TypeInfo._2).naturalAligment;
			if (((__this_02.klass._2).naturalAligment < bVar1) || ((__this_02.klass._2).typeHierarchy[(ulong)bVar1 - 1] != UnityEngine_Transform_TypeInfo)) {
				ThrowInvalidCastException(__this_02);
			}
			pUVar10 = UnityEngine_Component.get_gameObject(__this_02);
			bVar4 = UnityEngine_GameObject.get_activeSelf(pUVar10);
			if (bVar4) {
				pSVar9 = UnityEngine_Object.get_name(__this_02);
				pUVar10 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
				UnityEngine_GameObject.ctor(pUVar10,pSVar9);
				UnityEngine_GameObject.set_layer(pUVar10,0x19);
				pUVar13 = UnityEngine_GameObject.get_transform(pUVar10);
				method_00 = 0x0;
				UnityEngine_Transform.SetParent(pUVar13,dst,false);
				pUVar13 = UnityEngine_GameObject.get_transform(pUVar10);
				UVar20 = UnityEngine_Transform.get_localPosition(__this_02);
				UnityEngine_Transform.set_localPosition(pUVar13,UVar20);
				pUVar13 = UnityEngine_GameObject.get_transform(pUVar10);
				value_01 = UnityEngine_Transform.get_localRotation(__this_02);
				UnityEngine_Transform.set_localRotation(pUVar13,value_01);
				pUVar13 = UnityEngine_GameObject.get_transform(pUVar10);
				UVar20 = UnityEngine_Transform.get_localScale(__this_02);
				UnityEngine_Transform.set_localScale(pUVar13,UVar20);
				pUVar13 = UnityEngine_GameObject.get_transform(pUVar10);
				if ((Wardraft_CargoPlane_Shop_BundleTabletPreview_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_CargoPlane_Shop_BundleTabletPreview.CopyVisual(__this_02,pUVar13,method_00);
			}
		} while( true );
		while( true ) {
			uVar18 = uVar18 - 1;
			piVar19 = piVar19 + 4;
			if (uVar18 == 0) break;
			if (*(System_IDisposable_c **)(piVar19 + -2) == System_IDisposable_TypeInfo) {
				puVar15 = (undefined8 *)(lVar17 + (long)*piVar19 * 0x10 + 0x138);
				goto LAB_02732058;
			}
		}
		LAB_0273203c:
		puVar15 = (undefined8 *)func_0x025e35b8(plVar14,System_IDisposable_TypeInfo,0);
		LAB_02732058:
		(*(code *)*puVar15)(plVar14,puVar15[1]);
		return;
	}

	private static void SetLayer(Transform t, int layer)
	{
		int iVar1;
		int iVar2;
		UnityEngine_GameObject_o *this;
		UnityEngine_Transform_o *t_00;
		MethodInfo *method_00;

		if ((t != null) && (this = UnityEngine_Component.get_gameObject(t), this != null)) {
			UnityEngine_GameObject.set_layer(this,layer);
			iVar1 = UnityEngine_Transform.get_childCount(t);
			if (0 < iVar1) {
				iVar1 = 0;
				do {
					method_00 = 0x0;
					t_00 = UnityEngine_Transform.GetChild(t,iVar1);
					if ((Wardraft_CargoPlane_Shop_BundleTabletPreview_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_CargoPlane_Shop_BundleTabletPreview_TypeInfo);
					}
					Wardraft_CargoPlane_Shop_BundleTabletPreview.SetLayer(t_00,layer,method_00);
					iVar1 = iVar1 + 1;
					iVar2 = UnityEngine_Transform.get_childCount(t);
				} while (iVar1 < iVar2);
			}
			return;
		}
		ThrowNullReferenceException();
	}

	private static Bounds MeshBounds(Transform root)
	{
		bool bVar1;
		undefined8 uVar2;
		float fVar3;
		float fVar4;
		float fVar5;
		bool bVar6;
		System_Object_array *pSVar7;
		UnityEngine_Object_o *x;
		UnityEngine_Mesh_o *this;
		UnityEngine_Transform_o *__this_00;
		UnityEngine_Vector3_StaticFields *pUVar8;
		int iVar9;
		UnityEngine_MeshFilter_o *__this_01;
		uint uVar10;
		uint uVar11;
		float fVar13;
		ulong uVar14;
		undefined8 uVar15;
		float fVar17;
		float fVar19;
		float fVar20;
		float fVar21;
		float fVar22;
		float fVar23;
		float fVar24;
		float fVar25;
		float fVar26;
		float fVar27;
		UnityEngine_Vector3_o UVar28;
		UnityEngine_Matrix4x4_o UStack_1e0;
		UnityEngine_Matrix4x4_o UStack_1a0;
		UnityEngine_Matrix4x4_o UStack_160;
		UnityEngine_Matrix4x4_o UStack_120;
		UnityEngine_Matrix4x4_o UStack_e0;
		float fVar12;
		float fVar16;
		float fVar18;

		UStack_e0.m22 = 0.0;
		UStack_e0.m32 = 0.0;
		UStack_e0.m02 = 0.0;
		UStack_e0.m12 = 0.0;
		UStack_e0.m23 = 0.0;
		UStack_e0.m33 = 0.0;
		UStack_e0.m03 = 0.0;
		UStack_e0.m13 = 0.0;
		UStack_e0.m20 = 0.0;
		UStack_e0.m30 = 0.0;
		UStack_e0.m00 = 0.0;
		UStack_e0.m10 = 0.0;
		UStack_e0.m21 = 0.0;
		UStack_e0.m31 = 0.0;
		UStack_e0.m01 = 0.0;
		UStack_e0.m11 = 0.0;
		if ((root == null) || (pSVar7 = UnityEngine_Component.GetComponentsInChildren<object>(root,true,  Method_UnityEngine_Component_GetComponentsInChildren<MeshFilter>__), pSVar7 == null)) {
		LAB_027326f0:
			ThrowNullReferenceException();
		}
		uVar10 = (uint)pSVar7.Length;
		if (0 < (int)uVar10) {
			uVar11 = 0;
			bVar1 = false;
			fVar25 = 0.0;
			fVar27 = 0.0;
			fVar26 = 0.0;
			fVar24 = 0.0;
			fVar23 = 0.0;
			fVar22 = 0.0;
			do {
				__this_01 = pSVar7[(int)uVar11];
				if (__this_01 == null) goto LAB_027326f0;
				x =  UnityEngine_MeshFilter.get_sharedMesh(__this_01);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar6 = UnityEngine_Object.op_Equality(x,null);
				if (!bVar6) {
					this = UnityEngine_MeshFilter.get_sharedMesh(__this_01);
					if (this == null) goto LAB_027326f0;
					UnityEngine_Mesh.get_bounds(&UStack_120,this);
					fVar5 = UStack_120.m11;
					fVar4 = UStack_120.m01;
					fVar3 = UStack_120.m30;
					fVar20 = UStack_120.m20;
					uVar2 = UStack_120._0_8_;
					UnityEngine_Transform.get_worldToLocalMatrix(&UStack_160,root);
					UStack_120.m20 = UStack_160.m20;
					UStack_120.m30 = UStack_160.m30;
					UStack_120.m00 = UStack_160.m00;
					UStack_120.m10 = UStack_160.m10;
					UStack_120.m21 = UStack_160.m21;
					UStack_120.m31 = UStack_160.m31;
					UStack_120.m01 = UStack_160.m01;
					UStack_120.m11 = UStack_160.m11;
					UStack_120.m22 = UStack_160.m22;
					UStack_120.m32 = UStack_160.m32;
					UStack_120.m02 = UStack_160.m02;
					UStack_120.m12 = UStack_160.m12;
					UStack_120.m23 = UStack_160.m23;
					UStack_120.m33 = UStack_160.m33;
					UStack_120.m03 = UStack_160.m03;
					UStack_120.m13 = UStack_160.m13;
					__this_00 = UnityEngine_Component.get_transform(__this_01);
					if (__this_00 == null) goto LAB_027326f0;
					UnityEngine_Transform.get_localToWorldMatrix(&UStack_160,__this_00);
					UStack_1e0.m20 = UStack_160.m20;
					UStack_1e0.m30 = UStack_160.m30;
					UStack_1e0.m00 = UStack_160.m00;
					UStack_1e0.m10 = UStack_160.m10;
					UStack_1e0.m21 = UStack_160.m21;
					UStack_1e0.m31 = UStack_160.m31;
					UStack_1e0.m01 = UStack_160.m01;
					UStack_1e0.m11 = UStack_160.m11;
					UStack_1a0.m30 = UStack_120.m30;
					UStack_1a0.m20 = UStack_120.m20;
					UStack_1a0.m11 = UStack_120.m11;
					UStack_1a0.m01 = UStack_120.m01;
					UStack_1e0.m22 = UStack_160.m22;
					UStack_1e0.m32 = UStack_160.m32;
					UStack_1e0.m02 = UStack_160.m02;
					UStack_1e0.m12 = UStack_160.m12;
					UStack_1e0.m23 = UStack_160.m23;
					UStack_1e0.m33 = UStack_160.m33;
					UStack_1e0.m03 = UStack_160.m03;
					UStack_1e0.m13 = UStack_160.m13;
					UStack_1a0.m00 = UStack_120.m00;
					UStack_1a0.m10 = UStack_120.m10;
					UStack_1a0.m21 = UStack_120.m21;
					UStack_1a0.m31 = UStack_120.m31;
					UStack_1a0.m22 = UStack_120.m22;
					UStack_1a0.m32 = UStack_120.m32;
					UStack_1a0.m02 = UStack_120.m02;
					UStack_1a0.m12 = UStack_120.m12;
					UStack_1a0.m23 = UStack_120.m23;
					UStack_1a0.m33 = UStack_120.m33;
					UStack_1a0.m03 = UStack_120.m03;
					UStack_1a0.m13 = UStack_120.m13;
					UnityEngine_Matrix4x4.op_Multiply(&UStack_160,&UStack_1a0,&UStack_1e0);
					iVar9 = 0;
					uVar10 = 0;
					UStack_e0.m20 = UStack_160.m20;
					UStack_e0.m30 = UStack_160.m30;
					UStack_e0.m00 = UStack_160.m00;
					UStack_e0.m10 = UStack_160.m10;
					UStack_e0.m21 = UStack_160.m21;
					UStack_e0.m31 = UStack_160.m31;
					UStack_e0.m01 = UStack_160.m01;
					UStack_e0.m11 = UStack_160.m11;
					UStack_e0.m22 = UStack_160.m22;
					UStack_e0.m32 = UStack_160.m32;
					UStack_e0.m02 = UStack_160.m02;
					UStack_e0.m12 = UStack_160.m12;
					UStack_e0.m23 = UStack_160.m23;
					UStack_e0.m33 = UStack_160.m33;
					UStack_e0.m03 = UStack_160.m03;
					UStack_e0.m13 = UStack_160.m13;
					do {
						uVar14 = CONCAT44(uVar10,iVar9) & 0x200000002;
						uVar15 = NEON_scvtf(CONCAT44((int)(uVar14 >> 0x20) + -1,(int)uVar14 + -1),4);
						UVar28.x = (float)uVar2 + fVar3 * (float)uVar15;
						UVar28.z = fVar20 + fVar5 * (float)(int)((uVar10 >> 1 & 2) - 1);
						UVar28.y = SUB84(uVar2,4) + fVar4 * (float)((ulong)uVar15 >> 0x20);
						UVar28 = UnityEngine_Matrix4x4.MultiplyPoint3x4(&UStack_e0,UVar28);
						fVar18 = UVar28.z;
						fVar16 = UVar28.y;
						fVar12 = UVar28.x;
						if (bVar1) {
							fVar13 = fVar22 - fVar26;
							if (fVar12 <= fVar22 - fVar26) {
								fVar13 = fVar12;
							}
							fVar17 = fVar23 - fVar27;
							if (fVar16 <= fVar23 - fVar27) {
								fVar17 = fVar16;
							}
							fVar19 = fVar24 - fVar25;
							if (fVar18 <= fVar24 - fVar25) {
								fVar19 = fVar18;
							}
							fVar21 = fVar26 + fVar22;
							if (fVar26 + fVar22 <= fVar12) {
								fVar21 = fVar12;
							}
							fVar22 = fVar27 + fVar23;
							if (fVar27 + fVar23 <= fVar16) {
								fVar22 = fVar16;
							}
							fVar23 = fVar25 + fVar24;
							if (fVar25 + fVar24 <= fVar18) {
								fVar23 = fVar18;
							}
							fVar26 = (fVar21 - fVar13) * 0.5;
							fVar27 = (fVar22 - fVar17) * 0.5;
							fVar25 = (fVar23 - fVar19) * 0.5;
							fVar22 = fVar13 + fVar26;
							fVar23 = fVar17 + fVar27;
							fVar24 = fVar19 + fVar25;
						}
						else {
							pUVar8 = UnityEngine_Vector3_TypeInfo.static_fields;
							fVar26 = (pUVar8.zeroVector).x * 0.5;
							fVar27 = (pUVar8.zeroVector).y * 0.5;
							fVar25 = (pUVar8.zeroVector).z * 0.5;
							fVar22 = fVar12;
							fVar23 = fVar16;
							fVar24 = fVar18;
						}
						uVar10 = uVar10 + 1;
						iVar9 = iVar9 + 2;
						bVar1 = true;
					} while (uVar10 != 8);
				}
				uVar10 = (uint)pSVar7.Length;
				uVar11 = uVar11 + 1;
			} while ((int)uVar11 < (int)uVar10);
			if (bVar1) {
				(__return_storage_ptr__.m_Center).x = fVar22;
				(__return_storage_ptr__.m_Center).y = fVar23;
				(__return_storage_ptr__.m_Center).z = fVar24;
				goto LAB_027326b8;
			}
		}
		pUVar8 = UnityEngine_Vector3_TypeInfo.static_fields;
		fVar22 = (pUVar8.zeroVector).x;
		fVar23 = (pUVar8.zeroVector).y;
		fVar24 = (pUVar8.zeroVector).z;
		if (cRam0000000005e09063 == '\0') {
			func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
			cRam0000000005e09063 = '\x01';
			pUVar8 = UnityEngine_Vector3_TypeInfo.static_fields;
		}
		fVar25 = (pUVar8.oneVector).x;
		fVar27 = (pUVar8.oneVector).y;
		fVar20 = (pUVar8.oneVector).z;
		(__return_storage_ptr__.m_Center).x = fVar22;
		(__return_storage_ptr__.m_Center).y = fVar23;
		(__return_storage_ptr__.m_Center).z = fVar24;
		fVar26 = fVar25 * 0.1 * 0.5;
		fVar27 = fVar27 * 0.1 * 0.5;
		fVar25 = fVar20 * 0.1 * 0.5;
		LAB_027326b8:
		(__return_storage_ptr__.m_Extents).x = fVar26;
		(__return_storage_ptr__.m_Extents).y = fVar27;
		(__return_storage_ptr__.m_Extents).z = fVar25;
		return;
	}

	private static Bounds SkinnedBounds(Transform root)
	{
		uint uVar1;
		bool bVar2;
		bool bVar3;
		UnityEngine_Mesh_o **ppUVar4;
		System_Collections_Generic_List_Vector3__o *this;
		System_Object_array *pSVar5;
		UnityEngine_Mesh_o *__this_00;
		UnityEngine_Transform_o *pUVar6;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *extraout_x1_05;
		MethodInfo *pMVar7;
		MethodInfo *extraout_x1_06;
		UnityEngine_Vector3_StaticFields *pUVar8;
		UnityEngine_Object_o *pUVar9;
		int index;
		UnityEngine_SkinnedMeshRenderer_o *__this_01;
		uint uVar10;
		float fVar11;
		float fVar12;
		float fVar13;
		float fVar14;
		float fVar15;
		float fVar16;
		float fVar17;
		float fVar18;
		float fVar19;
		float fVar20;
		float fVar21;
		float fVar22;
		UnityEngine_Vector3_o UVar23;
		UnityEngine_Quaternion_o q;
		float fStack_1e4;
		UnityEngine_Matrix4x4_o UStack_1e0;
		UnityEngine_Matrix4x4_o UStack_1a0;
		UnityEngine_Matrix4x4_o UStack_160;
		UnityEngine_Matrix4x4_o UStack_120;
		UnityEngine_Matrix4x4_o UStack_e0;

		UStack_e0.m22 = 0.0;
		UStack_e0.m32 = 0.0;
		UStack_e0.m02 = 0.0;
		UStack_e0.m12 = 0.0;
		UStack_e0.m23 = 0.0;
		UStack_e0.m33 = 0.0;
		UStack_e0.m03 = 0.0;
		UStack_e0.m13 = 0.0;
		UStack_e0.m20 = 0.0;
		UStack_e0.m30 = 0.0;
		UStack_e0.m00 = 0.0;
		UStack_e0.m10 = 0.0;
		UStack_e0.m21 = 0.0;
		UStack_e0.m31 = 0.0;
		UStack_e0.m01 = 0.0;
		UStack_e0.m11 = 0.0;
		if ((Wardraft_CargoPlane_Shop_BundleTabletPreview_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_Shop_BundleTabletPreview_TypeInfo,method);
			method = extraout_x1_00;
		}
		pUVar9 =  Wardraft_CargoPlane_Shop_BundleTabletPreview.bakeMesh;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar2 = UnityEngine_Object.op_Equality(pUVar9,null);
		if (bVar2) {
			pUVar9 = func_0x02600c80(UnityEngine_Mesh_TypeInfo);
			UnityEngine_Mesh.ctor(pUVar9);
			if (pUVar9 == null) goto LAB_02732ca8;
			UnityEngine_Object.set_name(pUVar9,"TabletPreviewBake");
			if ((Wardraft_CargoPlane_Shop_BundleTabletPreview_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			ppUVar4 = &Wardraft_CargoPlane_Shop_BundleTabletPreview.bakeMesh;
			*ppUVar4 = pUVar9;
			func_0x026009b8(ppUVar4,pUVar9);
		}
		this =  func_0x02600c80(System_Collections_Generic_List<Vector3>_TypeInfo);
		System_Collections_Generic_List<Vector3>.ctor(this,0x1000, Method_System_Collections_Generic_List<Vector3>__ctor__);
		if ((root != null) && (pSVar5 = UnityEngine_Component.GetComponentsInChildren<object>(root,true,  Method_UnityEngine_Component_GetComponentsInChildren<SkinnedMeshRenderer>__), pSVar5 != null)) {
			uVar1 = (uint)pSVar5.Length;
			pMVar7 = extraout_x1_01;
			if (0 < (int)uVar1) {
				fStack_1e4 = 0.0;
				uVar10 = 0;
				bVar2 = false;
				fVar18 = 0.0;
				fVar20 = 0.0;
				fVar21 = 0.0;
				fVar22 = 0.0;
				fVar19 = 0.0;
				do {
					__this_01 = pSVar5[(int)uVar10];
					if (__this_01 == null) goto LAB_02732ca8;
					pUVar9 =  UnityEngine_SkinnedMeshRenderer.get_sharedMesh(__this_01);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					bVar3 = UnityEngine_Object.op_Equality(pUVar9,null);
					pMVar7 = extraout_x1_02;
					if (!bVar3) {
						if ((Wardraft_CargoPlane_Shop_BundleTabletPreview_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						UnityEngine_SkinnedMeshRenderer.BakeMesh(__this_01, Wardraft_CargoPlane_Shop_BundleTabletPreview.bakeMesh);
						__this_00 = Wardraft_CargoPlane_Shop_BundleTabletPreview.bakeMesh;
						if (__this_00 == null) goto LAB_02732ca8;
						UnityEngine_Mesh.GetVertices(__this_00,this);
						UnityEngine_Transform.get_worldToLocalMatrix(&UStack_160,root);
						UStack_120.m20 = UStack_160.m20;
						UStack_120.m30 = UStack_160.m30;
						UStack_120.m00 = UStack_160.m00;
						UStack_120.m10 = UStack_160.m10;
						UStack_120.m21 = UStack_160.m21;
						UStack_120.m31 = UStack_160.m31;
						UStack_120.m01 = UStack_160.m01;
						UStack_120.m11 = UStack_160.m11;
						UStack_120.m22 = UStack_160.m22;
						UStack_120.m32 = UStack_160.m32;
						UStack_120.m02 = UStack_160.m02;
						UStack_120.m12 = UStack_160.m12;
						UStack_120.m23 = UStack_160.m23;
						UStack_120.m33 = UStack_160.m33;
						UStack_120.m03 = UStack_160.m03;
						UStack_120.m13 = UStack_160.m13;
						pUVar6 = UnityEngine_Component.get_transform(__this_01);
						if (pUVar6 == null) goto LAB_02732ca8;
						UVar23 = UnityEngine_Transform.get_position(pUVar6);
						pUVar6 = UnityEngine_Component.get_transform(__this_01);
						if (pUVar6 == null) goto LAB_02732ca8;
						q = UnityEngine_Transform.get_rotation(pUVar6);
						UnityEngine_Matrix4x4.TRS(&UStack_160,UVar23,q,UnityEngine_Vector3.oneVector);
						UStack_1e0.m20 = UStack_160.m20;
						UStack_1e0.m30 = UStack_160.m30;
						UStack_1e0.m00 = UStack_160.m00;
						UStack_1e0.m10 = UStack_160.m10;
						UStack_1e0.m21 = UStack_160.m21;
						UStack_1e0.m31 = UStack_160.m31;
						UStack_1e0.m01 = UStack_160.m01;
						UStack_1e0.m11 = UStack_160.m11;
						UStack_1e0.m22 = UStack_160.m22;
						UStack_1e0.m32 = UStack_160.m32;
						UStack_1e0.m02 = UStack_160.m02;
						UStack_1e0.m12 = UStack_160.m12;
						UStack_1e0.m23 = UStack_160.m23;
						UStack_1e0.m33 = UStack_160.m33;
						UStack_1e0.m03 = UStack_160.m03;
						UStack_1e0.m13 = UStack_160.m13;
						UStack_1a0.m20 = UStack_120.m20;
						UStack_1a0.m30 = UStack_120.m30;
						UStack_1a0.m00 = UStack_120.m00;
						UStack_1a0.m10 = UStack_120.m10;
						UStack_1a0.m21 = UStack_120.m21;
						UStack_1a0.m31 = UStack_120.m31;
						UStack_1a0.m01 = UStack_120.m01;
						UStack_1a0.m11 = UStack_120.m11;
						UStack_1a0.m22 = UStack_120.m22;
						UStack_1a0.m32 = UStack_120.m32;
						UStack_1a0.m02 = UStack_120.m02;
						UStack_1a0.m12 = UStack_120.m12;
						UStack_1a0.m23 = UStack_120.m23;
						UStack_1a0.m33 = UStack_120.m33;
						UStack_1a0.m03 = UStack_120.m03;
						UStack_1a0.m13 = UStack_120.m13;
						UnityEngine_Matrix4x4.op_Multiply(&UStack_160,&UStack_1a0,&UStack_1e0);
						UStack_e0.m20 = UStack_160.m20;
						UStack_e0.m30 = UStack_160.m30;
						UStack_e0.m00 = UStack_160.m00;
						UStack_e0.m10 = UStack_160.m10;
						UStack_e0.m21 = UStack_160.m21;
						UStack_e0.m31 = UStack_160.m31;
						UStack_e0.m01 = UStack_160.m01;
						UStack_e0.m11 = UStack_160.m11;
						UStack_e0.m22 = UStack_160.m22;
						UStack_e0.m32 = UStack_160.m32;
						UStack_e0.m02 = UStack_160.m02;
						UStack_e0.m12 = UStack_160.m12;
						UStack_e0.m23 = UStack_160.m23;
						UStack_e0.m33 = UStack_160.m33;
						UStack_e0.m03 = UStack_160.m03;
						UStack_e0.m13 = UStack_160.m13;
						if (this == null) goto LAB_02732ca8;
						pMVar7 = extraout_x1_03;
						if (0 < this._size) {
							index = 0;
							do {
								UVar23 = System_Collections_Generic_List<Vector3>.get_Item(this,index,  Method_System_Collections_Generic_List<Vector3>_get_Item__);
								UVar23 = UnityEngine_Matrix4x4.MultiplyPoint3x4(&UStack_e0,UVar23);
								fVar15 = UVar23.z;
								fVar13 = UVar23.y;
								fVar11 = UVar23.x;
								pMVar7 = extraout_x1_04;
								if (bVar2) {
									fVar12 = fStack_1e4 - fVar21;
									if (fVar11 <= fStack_1e4 - fVar21) {
										fVar12 = fVar11;
									}
									fVar14 = fVar18 - fVar22;
									if (fVar13 <= fVar18 - fVar22) {
										fVar14 = fVar13;
									}
									fVar16 = fVar20 - fVar19;
									if (fVar15 <= fVar20 - fVar19) {
										fVar16 = fVar15;
									}
									fVar17 = fStack_1e4 + fVar21;
									if (fStack_1e4 + fVar21 <= fVar11) {
										fVar17 = fVar11;
									}
									fVar11 = fVar18 + fVar22;
									if (fVar18 + fVar22 <= fVar13) {
										fVar11 = fVar13;
									}
									fVar18 = fVar20 + fVar19;
									if (fVar20 + fVar19 <= fVar15) {
										fVar18 = fVar15;
									}
									fVar21 = (fVar17 - fVar12) * 0.5;
									fVar22 = (fVar11 - fVar14) * 0.5;
									fVar19 = (fVar18 - fVar16) * 0.5;
									fStack_1e4 = fVar12 + fVar21;
									fVar20 = fVar16 + fVar19;
									fVar18 = fVar14 + fVar22;
								}
								else {
									pUVar8 = UnityEngine_Vector3_TypeInfo.static_fields;
									fVar21 = (pUVar8.zeroVector).x * 0.5;
									fVar22 = (pUVar8.zeroVector).y * 0.5;
									fVar19 = (pUVar8.zeroVector).z * 0.5;
									fStack_1e4 = fVar11;
									fVar20 = fVar15;
									fVar18 = fVar13;
								}
								index = index + 3;
								bVar2 = true;
							} while (index < this._size);
						}
					}
					uVar1 = (uint)pSVar5.Length;
					uVar10 = uVar10 + 1;
				} while ((int)uVar10 < (int)uVar1);
				if (bVar2) {
					(__return_storage_ptr__.m_Center).z = fVar20;
					(__return_storage_ptr__.m_Extents).x = fVar21;
					(__return_storage_ptr__.m_Center).x = fStack_1e4;
					(__return_storage_ptr__.m_Center).y = fVar18;
					(__return_storage_ptr__.m_Extents).y = fVar22;
					(__return_storage_ptr__.m_Extents).z = fVar19;
					return;
				}
			}
			if ((Wardraft_CargoPlane_Shop_BundleTabletPreview_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar7 = extraout_x1_06;
			}
			Wardraft_CargoPlane_Shop_BundleTabletPreview.MeshBounds(&UStack_120,root,pMVar7);
			(__return_storage_ptr__.m_Extents).y = UStack_120.m01;
			(__return_storage_ptr__.m_Extents).z = UStack_120.m11;
			*(undefined8 *)&(__return_storage_ptr__.m_Center).z = UStack_120._8_8_;
			(__return_storage_ptr__.m_Center).x = UStack_120.m00;
			(__return_storage_ptr__.m_Center).y = UStack_120.m10;
			return;
		}
		LAB_02732ca8:
		ThrowNullReferenceException();
	}

	private static void .cctor()
	{
		Wardraft_CargoPlane_Shop_BundleTabletPreview_StaticFields *pWVar1;
		float fVar2;
		float fVar3;
		float fVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		UnityEngine_Quaternion_o UVar10;

		pWVar1 = Wardraft_CargoPlane_Shop_BundleTabletPreview_TypeInfo.static_fields;
		(pWVar1.StudioOrigin).x = 0.0;
		(pWVar1.StudioOrigin).y = -2500.0;
		(pWVar1.StudioOrigin).z = 0.0;
		pWVar1 = Wardraft_CargoPlane_Shop_BundleTabletPreview_TypeInfo.static_fields;
		pWVar1.TextureSize = 0x380;
		pWVar1.Msaa = 4;
		UVar10 = UnityEngine_Quaternion.Internal_FromEulerRad((UnityEngine_Vector3_o)ZEXT412(0xbfc90fdb));
		fVar8 = UVar10.w;
		fVar6 = UVar10.z;
		fVar4 = UVar10.y;
		fVar2 = UVar10.x;
		UVar10 = UnityEngine_Quaternion.Internal_FromEulerRad((UnityEngine_Vector3_o)(ZEXT412(0x3fc90fdb) << 0x40));
		fVar9 = UVar10.w;
		fVar7 = UVar10.z;
		fVar5 = UVar10.y;
		fVar3 = UVar10.x;
		pWVar1 = Wardraft_CargoPlane_Shop_BundleTabletPreview_TypeInfo.static_fields;
		(pWVar1.KnifeUp).x = (fVar4 * fVar7 + fVar8 * fVar3 + fVar2 * fVar9) - fVar6 * fVar5;
		(pWVar1.KnifeUp).y = (fVar6 * fVar3 + fVar8 * fVar5 + fVar4 * fVar9) - fVar2 * fVar7;
		(pWVar1.KnifeUp).z = (fVar2 * fVar5 + fVar8 * fVar7 + fVar6 * fVar9) - fVar4 * fVar3;
		(pWVar1.KnifeUp).w = ((fVar8 * fVar9 - fVar2 * fVar3) - fVar4 * fVar5) - fVar6 * fVar7;
		return;
	}
}

