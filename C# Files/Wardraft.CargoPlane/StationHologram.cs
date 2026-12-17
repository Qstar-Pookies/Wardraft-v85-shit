// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
private sealed class StationHologram.PartFx // TypeDefIndex: 338
{
	// Fields
	public GameObject go; // 0x10
	public bool appearing; // 0x18
	public float t; // 0x1C
	public float y0; // 0x20
	public float y1; // 0x24
	public Renderer[] rs; // 0x28

	// Methods

	public void .ctor()
	{
		return;
	}
}

// Namespace: Wardraft.CargoPlane
public sealed class StationHologram : MonoBehaviour // TypeDefIndex: 339
{
	// Fields
	public Material material; // 0x20
	public float maxLength; // 0x28
	public float minScale; // 0x2C
	public float maxScale; // 0x30
	[Tooltip("The bare gun's height is fitted to at most this (m): tall short guns (18C / TEC-9 + mag) stay clear of the gun row.")]
	public float maxHeight; // 0x34
	[Tooltip("How fast a released spin slows down (1/s).")]
	public float spinDamping; // 0x38
	public float maxSpin; // 0x3C
	[Tooltip("A fingertip counts as touching within this distance of a part's box (m).")]
	public float tipRadius; // 0x40
	public float buildSeconds; // 0x44
	[Tooltip("(v4) One attachment dissolving out / materialising in (s).")]
	public float partSeconds; // 0x48
	public static Vector3[] TestTips; // 0x0
	[CompilerGenerated]
	private int <FullBuilds>k__BackingField; // 0x4C
	[CompilerGenerated]
	private int <PartChanges>k__BackingField; // 0x50
	private Transform pivot; // 0x58
	private GameObject built; // 0x60
	private GameObject builtPrefab; // 0x68
	private GameObject builtMag; // 0x70
	private Loadout shown; // 0x78
	private float yaw; // 0x7C
	private float spin; // 0x80
	private float flash; // 0x84
	private float handW; // 0x88
	private bool touching; // 0x8C
	private float build; // 0x90
	private readonly List<Renderer> renderers; // 0x98
	private readonly List<BoxCollider> boxes; // 0xA0
	private MaterialPropertyBlock mpb; // 0xA8
	private static readonly int FlashId; // 0x8
	private static readonly int AlphaId; // 0xC
	private static readonly int LocalId; // 0x10
	private static readonly int ScanYId; // 0x14
	private static readonly int BuildId; // 0x18
	private float alpha; // 0xB0
	private float shownAlpha; // 0xB4
	private bool fxDirty; // 0xB8
	private Bounds localBounds; // 0xBC
	private Bounds fullBounds; // 0xD4
	private readonly GameObject[] parts; // 0xF0
	private readonly Transform[] mountCopies; // 0xF8
	private readonly Vector3[] tips; // 0x100
	private readonly Vector3[] prevTips; // 0x108
	private readonly bool[] tipOn; // 0x110
	private readonly bool[] tipLeft; // 0x118
	private readonly bool[] hadPrev; // 0x120
	private readonly List<StationHologram.PartFx> partFx; // 0x128
	private readonly Dictionary<GameObject, GameObject> copies; // 0x130
	[TupleElementNames(new[] { "gun", "slot", "id" })]
	private readonly Dictionary<ValueTuple<GameObject, int, AttachmentId>, GameObject> pool; // 0x138
	[TupleElementNames(new[] { "gun", "slot", "id" })]
	private readonly Dictionary<GameObject, ValueTuple<GameObject, int, AttachmentId>> partKey; // 0x140
	[TupleElementNames(new[] { "gun", "slot", "id" })]
	private readonly Queue<ValueTuple<GameObject, int, AttachmentId>> prewarm; // 0x148
	private readonly Dictionary<GameObject, GameObject> seatedMags; // 0x150
	private readonly Dictionary<Renderer, GameObject> holders; // 0x158
	private readonly Dictionary<Renderer, Mesh> holderMesh; // 0x160
	private readonly List<BoxCollider> scratchBoxes; // 0x168
	[CompilerGenerated]
	private float <Dissolve>k__BackingField; // 0x170

	// Properties
	public float Yaw { get; }
	public float Spin { get; }
	public bool Touching { get; }
	public GameObject Current { get; }
	public bool Building { get; }
	public IReadOnlyList<BoxCollider> TouchBoxes { get; }
	public int FullBuilds { get; set; }
	public int PartChanges { get; set; }
	public int PartFxRunning { get; }
	public float BuildProgress { get; }
	public Vector3 HalfSize { get; }
	public float Scale { get; }
	public float Dissolve { get; set; }
	public bool Visible { get; }
	public Transform Pivot { get; }

	// Methods

	public float get_Yaw()
	{
		return this.yaw;
	}

	public float get_Spin()
	{
		return this.spin;
	}

	public bool get_Touching()
	{
		return this.touching;
	}

	public GameObject get_Current()
	{
		return this.built;
	}

	public bool get_Building()
	{
		return this.build < 1.0;
	}

	public IReadOnlyList<BoxCollider> get_TouchBoxes()
	{
		return this.boxes;
	}

	[CompilerGenerated]
	public int get_FullBuilds()
	{
		return this._FullBuilds_k__BackingField;
	}

	[CompilerGenerated]
	private void set_FullBuilds(int value)
	{
		this._FullBuilds_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public int get_PartChanges()
	{
		return this._PartChanges_k__BackingField;
	}

	[CompilerGenerated]
	private void set_PartChanges(int value)
	{
		this._PartChanges_k__BackingField = value;
		return;
	}

	private void Awake()
	{
		int iVar1;
		UnityEngine_GameObject_o *pUVar2;
		UnityEngine_Transform_o *pUVar3;
		UnityEngine_GameObject_o *__this_00;
		UnityEngine_Rigidbody_o *__this_01;
		MethodInfo *extraout_x1;
		UnityEngine_Transform_o **ppUVar4;
		UnityEngine_Transform_o *__this_02;

		pUVar2 = func_0x02600c80(UnityEngine_GameObject_TypeInfo,method);
		UnityEngine_GameObject.ctor(pUVar2,"Pivot");
		if (pUVar2 != null) {
			pUVar3 = UnityEngine_GameObject.get_transform(pUVar2);
			ppUVar4 = &this.pivot;
			*ppUVar4 = pUVar3;
			func_0x026009b8(ppUVar4,pUVar3);
			if (*ppUVar4 != null) {
				pUVar2 = UnityEngine_Component.get_gameObject(*ppUVar4);
				__this_00 = UnityEngine_Component.get_gameObject(this);
				if ((__this_00 != null) && (iVar1 = UnityEngine_GameObject.get_layer(__this_00), pUVar2 != null)) {
					UnityEngine_GameObject.set_layer(pUVar2,iVar1);
					__this_02 = this.pivot;
					pUVar3 = UnityEngine_Component.get_transform(this);
					if (__this_02 != null) {
						UnityEngine_Transform.SetParent(__this_02,pUVar3,false);
						if (((*ppUVar4 != null) && (pUVar2 = UnityEngine_Component.get_gameObject(*ppUVar4), pUVar2 != null)) && (__this_01 =  UnityEngine_GameObject.AddComponent<object>(pUVar2, Method_UnityEngine_GameObject_AddComponent<Rigidbody>__), __this_01 != null)) {
							UnityEngine_Rigidbody.set_isKinematic(__this_01,true);
							UnityEngine_Rigidbody.set_useGravity(__this_01,false);
							UnityEngine_Rigidbody.set_detectCollisions(__this_01,true);
							if ((Wardraft_CargoPlane_StationHologram_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							iVar1 = Wardraft_CargoPlane_StationHologram.BuildId;
							if (pcRam0000000005e1a388 == (code *)0x0) {
								pcRam0000000005e1a388 = (code *)func_0x026009d0(&UNK_0117ccb3 /* constant table: int[] {1953066581, 1735279993, 778399337, 1684105299} */);
							}
							(*pcRam0000000005e1a388)(0x3f800000,iVar1);
							return;
						}
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	private void OnDisable()
	{
		int length;
		uint uVar1;
		Il2CppObject *pIVar2;
		bool bVar3;
		MethodInfo *method_00;
		System_Collections_Generic_List_StationHologram_PartFx__o *pSVar4;
		ulong uVar5;
		System_Boolean_array *pSVar6;
		Il2CppClass *x;
		undefined1 auVar7 [16];
		System_Collections_Generic_List_Enumerator_T__o SStack_78;
		System_Collections_Generic_List_Enumerator_T__o aSStack_60 [2];

		auVar7._8_8_ = method;
		auVar7._0_8_ = this;
		pSVar6 = this.hadPrev;
		this.spin = 0.0;
		this.touching = false;
		if (pSVar6 != null) {
			uVar1 = (uint)pSVar6.Length;
			if (0 < (long)((ulong)uVar1 << 0x20)) {
				uVar5 = 0;
				do {
					pSVar6[uVar5] = false;
					uVar5 = uVar5 + 1;
				} while ((long)uVar5 < (long)(int)uVar1);
			}
			if ((Wardraft_CargoPlane_StationHologram_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UnityEngine_Shader.SetGlobalFloat(Wardraft_CargoPlane_StationHologram.BuildId,1.0);
			this.build = 1.0;
			aSStack_60[0]._list = 0x0;
			aSStack_60[0]._index = 0;
			aSStack_60[0]._version = 0;
			aSStack_60[0]._current = 0x0;
			if (this.partFx != null) {
				System_Collections_Generic_List<object>.GetEnumerator(&SStack_78,this.partFx,  Method_System_Collections_Generic_List<StationHologram_PartFx>_GetEnumerator__);
				aSStack_60[0]._index = SStack_78._index;
				aSStack_60[0]._version = SStack_78._version;
				aSStack_60[0]._list = SStack_78._list;
				aSStack_60[0]._current = SStack_78._current;
				while( true ) {
					bVar3 = System_Collections_Generic_List_Enumerator<object>.MoveNext(aSStack_60,  Method_System_Collections_Generic_List_Enumerator<StationHologram_PartFx>_MoveNext__);
					pIVar2 = aSStack_60[0]._current;
					if (!bVar3) break;
					x = aSStack_60[0]._current[1].klass;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					method_00 = 0x0;
					bVar3 = UnityEngine_Object.op_Equality(x,null);
					if ((!bVar3) && (*(char *)&pIVar2[1].monitor == '\0')) {
						Wardraft_CargoPlane_StationHologram.ReleasePart(this,pIVar2[1].klass,method_00);
					}
				}
				System_Collections_Generic_List_Enumerator<object>.Dispose(aSStack_60,  Method_System_Collections_Generic_List_Enumerator<StationHologram_PartFx>_Dispose__);
				pSVar4 = this.partFx;
				if (pSVar4 != null) {
					length = pSVar4._size;
					pSVar4._size = 0;
					pSVar4._version = pSVar4._version + 1;
					if (0 < length) {
						System_Array.Clear(pSVar4._items,0,length);
					}
					this.fxDirty = true;
					return;
				}
			}
			ThrowNullReferenceException();
		}
		ThrowNullReferenceException(auVar7._0_8_,auVar7._8_8_);
	}

	private GameObject TakePart(GameObject gunPrefab, AttachmentSlot slot, AttachmentId id)
	{
		System_ValueTuple_object__int__ByteEnum__o key;
		System_ValueTuple_object__int__ByteEnum__o key_00;
		System_ValueTuple_object__int__ByteEnum__o value;
		bool bVar1;
		UnityEngine_Object_o *pUVar2;
		MethodInfo *method_00;
		UnityEngine_Material_o *overrideMat;
		UnityEngine_GameObject_o *copy;
		System_ValueTuple_object__int__ByteEnum__o SStack_50;
		UnityEngine_Object_o *pUStack_38;

		SStack_50.Item1 = 0x0;
		SStack_50.Item2 = 0;
		SStack_50.Item3 = 0;
		SStack_50._13_3_ = 0;
		pUStack_38 = 0x0;
		if ((Wardraft_Weapons_Attachments_AttachmentCatalog_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = Wardraft_Weapons_Attachments_AttachmentCatalog.HasModel(id);
		pUVar2 = 0x0;
		if (bVar1) {
			System_ValueTuple<object,_int,_ByteEnum>.ctor(&SStack_50,gunPrefab,(uint)slot,id, Method_System_ValueTuple<GameObject,_int,_AttachmentId>__ctor__);
			if (this.pool == null) {
		LAB_026e640c:
				ThrowNullReferenceException();
			}
			key.Item2 = SStack_50.Item2;
			key.Item3 = SStack_50.Item3;
			key._13_3_ = SStack_50._13_3_;
			key.Item1 = SStack_50.Item1;
			bVar1 = System_Collections_Generic_Dictionary<ValueTuple<object,_int,_ByteEnum>,_object>.TryGetValue(this.pool,key, (Il2CppObject **)&pUStack_38,  Method_System_Collections_Generic_Dictionary<ValueTuple<GameObject,_int,_AttachmentId>,_GameObject>_TryGetValue__);
			pUVar2 = pUStack_38;
			if (bVar1) {
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Inequality(pUVar2,null);
				if (bVar1) {
					if ((this.pool != null) && (key_00.Item2 = SStack_50.Item2, key_00.Item3 = SStack_50.Item3, key_00._13_3_ = SStack_50._13_3_, key_00.Item1 = SStack_50.Item1, System_Collections_Generic_Dictionary<ValueTuple<object,_int,_ByteEnum>,_object>.Remove(this.pool,key_00,  Method_System_Collections_Generic_Dictionary<ValueTuple<GameObject,_int,_AttachmentId>,_GameObject>_Remove__), pUStack_38 != null)) {
						UnityEngine_GameObject.SetActive(pUStack_38,true);
						return pUStack_38;
					}
					goto LAB_026e640c;
				}
			}
			copy = this.built;
			overrideMat = this.material;
			if ((Wardraft_Weapons_Attachments_AttachmentVisuals_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pUVar2 =  Wardraft_Weapons_Attachments_AttachmentVisuals.AttachOne(gunPrefab,copy,slot,id,overrideMat);
			pUStack_38 = pUVar2;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			method_00 = 0x0;
			bVar1 = UnityEngine_Object.op_Equality(pUVar2,null);
			pUVar2 = 0x0;
			if (!bVar1) {
				Wardraft_CargoPlane_StationHologram.Prepare(this,pUStack_38,method_00);
				if (this.partKey == null) goto LAB_026e640c;
				value.Item2 = SStack_50.Item2;
				value.Item3 = SStack_50.Item3;
				value._13_3_ = SStack_50._13_3_;
				value.Item1 = SStack_50.Item1;
				System_Collections_Generic_Dictionary<object,_ValueTuple<object,_int,_ByteEnum>>.set_Item(this.partKey, pUStack_38,value,  Method_System_Collections_Generic_Dictionary<GameObject,_ValueTuple<GameObject,_int,_AttachmentId>>_set_Item__);
				pUVar2 = pUStack_38;
			}
		}
		return pUVar2;
	}

	private void ReleasePart(GameObject go)
	{
		System_ValueTuple_object__int__ByteEnum__o key;
		System_ValueTuple_object__int__ByteEnum__o key_00;
		bool bVar1;
		System_ValueTuple_object__int__ByteEnum__o SStack_40;

		SStack_40.Item1 = 0x0;
		SStack_40.Item2 = 0;
		SStack_40.Item3 = 0;
		SStack_40._13_3_ = 0;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(go,null);
		if (bVar1) {
			return;
		}
		if (go != null) {
			UnityEngine_GameObject.SetActive(go,false);
			if (this.partKey != null) {
				bVar1 = System_Collections_Generic_Dictionary<object,_ValueTuple<object,_int,_ByteEnum>>.TryGetValue(this.partKey, go,&SStack_40,  Method_System_Collections_Generic_Dictionary<GameObject,_ValueTuple<GameObject,_int,_AttachmentId>>_TryGetValue__);
				if (bVar1) {
					if (this.pool == null) goto LAB_026e6650;
					key.Item2 = SStack_40.Item2;
					key.Item3 = SStack_40.Item3;
					key._13_3_ = SStack_40._13_3_;
					key.Item1 = SStack_40.Item1;
					bVar1 = System_Collections_Generic_Dictionary<ValueTuple<object,_int,_ByteEnum>,_object>.ContainsKey(this.pool,key, Method_System_Collections_Generic_Dictionary<ValueTuple<GameObject,_int,_AttachmentId>,_GameObject>_ContainsKey__);
					if (!bVar1) {
						if (this.pool != null) {
							key_00.Item2 = SStack_40.Item2;
							key_00.Item3 = SStack_40.Item3;
							key_00._13_3_ = SStack_40._13_3_;
							key_00.Item1 = SStack_40.Item1;
							System_Collections_Generic_Dictionary<ValueTuple<object,_int,_ByteEnum>,_object>.set_Item(this.pool,key_00, go,  Method_System_Collections_Generic_Dictionary<ValueTuple<GameObject,_int,_AttachmentId>,_GameObject>_set_Item__);
							return;
						}
						goto LAB_026e6650;
					}
				}
				if (this.partKey != null) {
					System_Collections_Generic_Dictionary<object,_ValueTuple<object,_int,_ByteEnum>>.Remove(this.partKey, go,  Method_System_Collections_Generic_Dictionary<GameObject,_ValueTuple<GameObject,_int,_AttachmentId>>_Remove__);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					UnityEngine_Object.Destroy(go);
					return;
				}
			}
		}
		LAB_026e6650:
		ThrowNullReferenceException();
	}

	private void QueuePrewarm(GameObject gunPrefab, GunSpec spec)
	{
		uint uVar1;
		byte id;
		System_ValueTuple_object__int__ByteEnum__o key;
		System_ValueTuple_object__int__ByteEnum__o item;
		bool bVar2;
		Wardraft_Weapons_Attachments_AttachmentId_array *pWVar3;
		ulong uVar4;
		ulong uVar5;
		int item2;
		System_Collections_Generic_Dictionary_TKey__TValue__o *__this_00;
		System_Collections_Generic_Queue_ValueTuple_GameObject__int__AttachmentId___o *__this_01;
		System_ValueTuple_object__int__ByteEnum__o SStack_70;

		if (this.prewarm != null) {
			System_Collections_Generic_Queue<ValueTuple<object,_int,_ByteEnum>>.Clear(this.prewarm,  Method_System_Collections_Generic_Queue<ValueTuple<GameObject,_int,_AttachmentId>>_Clear__);
			if (spec != null) {
				item2 = 0;
				do {
					pWVar3 = Wardraft_Weapons_Attachments_GunSpec.Options(spec,(byte)item2);
					if (pWVar3 == null) goto LAB_026e6818;
					if (0 < (int)pWVar3.Length) {
						uVar5 = 0;
						uVar4 = pWVar3.Length & 0xffffffff;
						do {
							id = pWVar3[uVar5];
							if ((Wardraft_Weapons_Attachments_AttachmentCatalog_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar2 = Wardraft_Weapons_Attachments_AttachmentCatalog.HasModel(id);
							if (bVar2) {
								__this_00 = this.pool;
								SStack_70.Item1 = 0x0;
								SStack_70.Item2 = 0;
								SStack_70.Item3 = 0;
								SStack_70._13_3_ = 0;
								System_ValueTuple<object,_int,_ByteEnum>.ctor(&SStack_70,gunPrefab,item2,id,  Method_System_ValueTuple<GameObject,_int,_AttachmentId>__ctor__);
								if (__this_00 == null) goto LAB_026e6818;
								key.Item2 = SStack_70.Item2;
								key.Item3 = SStack_70.Item3;
								key._13_3_ = SStack_70._13_3_;
								key.Item1 = SStack_70.Item1;
								bVar2 = System_Collections_Generic_Dictionary<ValueTuple<object,_int,_ByteEnum>,_object>.ContainsKey(__this_00,key,  Method_System_Collections_Generic_Dictionary<ValueTuple<GameObject,_int,_AttachmentId>,_GameObject>_ContainsKey__);
								if (!bVar2) {
									__this_01 = this.prewarm;
									SStack_70.Item1 = 0x0;
									SStack_70.Item2 = 0;
									SStack_70.Item3 = 0;
									SStack_70._13_3_ = 0;
									System_ValueTuple<object,_int,_ByteEnum>.ctor(&SStack_70,gunPrefab,item2,id,  Method_System_ValueTuple<GameObject,_int,_AttachmentId>__ctor__);
									if (__this_01 == null) goto LAB_026e6818;
									item.Item2 = SStack_70.Item2;
									item.Item3 = SStack_70.Item3;
									item._13_3_ = SStack_70._13_3_;
									item.Item1 = SStack_70.Item1;
									System_Collections_Generic_Queue<ValueTuple<object,_int,_ByteEnum>>.Enqueue(__this_01,item,  Method_System_Collections_Generic_Queue<ValueTuple<GameObject,_int,_AttachmentId>>_Enqueue__);
								}
							}
							uVar1 = (uint)pWVar3.Length;
							uVar4 = (ulong)uVar1;
							uVar5 = uVar5 + 1;
						} while ((long)uVar5 < (long)(int)uVar1);
					}
					item2 = item2 + 1;
				} while (item2 != 5);
			}
			return;
		}
		LAB_026e6818:
		ThrowNullReferenceException();
	}

	private void TickPrewarm()
	{
		bool bVar1;
		System_Collections_Generic_Queue_ValueTuple_GameObject__int__AttachmentId___o *__this_00;
		System_ValueTuple_T1__T2__T3__o *other;
		MethodInfo *method_00;
		UnityEngine_GameObject_array *pUVar2;
		uint uVar3;
		UnityEngine_Object_o *pUVar4;
		UnityEngine_Material_o *overrideMat;
		UnityEngine_GameObject_o *copy;
		int iVar5;
		System_ValueTuple_object__int__ByteEnum__o key;
		System_ValueTuple_object__int__ByteEnum__o SStack_70;

		SStack_70.Item1 = 0x0;
		SStack_70.Item2 = 0;
		SStack_70.Item3 = 0;
		SStack_70._13_3_ = 0;
		iVar5 = 2;
		do {
			__this_00 = this.prewarm;
			if (__this_00 == null) goto LAB_026e6b04;
			if (__this_00._size < 1) {
				return;
			}
			key = System_Collections_Generic_Queue<ValueTuple<object,_int,_ByteEnum>>.Dequeue(__this_00,  Method_System_Collections_Generic_Queue<ValueTuple<GameObject,_int,_AttachmentId>>_Dequeue__);
			other = key.Item1;
			pUVar4 = this.builtPrefab;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(other,pUVar4);
			if (!bVar1) {
				pUVar4 = this.built;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Equality(pUVar4,null);
				if (!bVar1) {
					if (this.pool == null) goto LAB_026e6b04;
					bVar1 = System_Collections_Generic_Dictionary<ValueTuple<object,_int,_ByteEnum>,_object>.ContainsKey(this.pool,key, Method_System_Collections_Generic_Dictionary<ValueTuple<GameObject,_int,_AttachmentId>,_GameObject>_ContainsKey__);
					if (!bVar1) {
						pUVar2 = this.parts;
						if (pUVar2 == null) goto LAB_026e6b04;
						uVar3 = key.Item2;
						if ((uint)pUVar2.Length <= uVar3) {
		LAB_026e6b08:
							ThrowIndexOutOfRangeException();
						}
						pUVar4 = pUVar2[(int)uVar3];
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar1 = UnityEngine_Object.op_Inequality(pUVar4,null);
						if (bVar1) {
							pUVar2 = this.parts;
							if (pUVar2 == null) goto LAB_026e6b04;
							if ((uint)pUVar2.Length <= uVar3) goto LAB_026e6b08;
							if (this.partKey == null) goto LAB_026e6b04;
							bVar1 = System_Collections_Generic_Dictionary<object,_ValueTuple<object,_int,_ByteEnum>>.TryGetValue( this.partKey,pUVar2[(int)uVar3], &SStack_70,  Method_System_Collections_Generic_Dictionary<GameObject,_ValueTuple<GameObject,_int,_AttachmentId>>_TryGetValue__);
							if ((bVar1) && (bVar1 = System_ValueTuple<object,_int,_ByteEnum>.Equals(&SStack_70,other,key._8_8_), bVar1)) goto LAB_026e6adc;
						}
						copy = this.built;
						overrideMat = this.material;
						if ((Wardraft_Weapons_Attachments_AttachmentVisuals_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pUVar4 =  Wardraft_Weapons_Attachments_AttachmentVisuals.AttachOne(other,copy,(byte)key.Item2,key.Item3, overrideMat);
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Object_TypeInfo);
						}
						method_00 = 0x0;
						bVar1 = UnityEngine_Object.op_Equality(pUVar4,null);
						if (!bVar1) {
							Wardraft_CargoPlane_StationHologram.Prepare(this,pUVar4,method_00);
							if (pUVar4 == null) {
		LAB_026e6b04:
								ThrowNullReferenceException();
							}
							UnityEngine_GameObject.SetActive(pUVar4,false);
							if (this.partKey == null) goto LAB_026e6b04;
							System_Collections_Generic_Dictionary<object,_ValueTuple<object,_int,_ByteEnum>>.set_Item(this.partKey, pUVar4,key,  Method_System_Collections_Generic_Dictionary<GameObject,_ValueTuple<GameObject,_int,_AttachmentId>>_set_Item__);
							if (this.pool == null) goto LAB_026e6b04;
							System_Collections_Generic_Dictionary<ValueTuple<object,_int,_ByteEnum>,_object>.set_Item(this.pool,key, pUVar4,  Method_System_Collections_Generic_Dictionary<ValueTuple<GameObject,_int,_AttachmentId>,_GameObject>_set_Item__);
						}
					}
				}
			}
		LAB_026e6adc:
			iVar5 = iVar5 + -1;
			if (iVar5 == 0) {
				return;
			}
		} while( true );
	}

	public void Show(GameObject gunPrefab, GameObject magPrefab, Loadout l, int flashSlot = -1)
	{
		undefined8 *puVar1;
		int iVar2;
		undefined8 uVar3;
		Wardraft_Weapons_Attachments_Loadout_o WVar4;
		bool bVar5;
		byte bVar6;
		byte bVar7;
		byte bVar8;
		byte bVar9;
		uint uVar10;
		UnityEngine_MaterialPropertyBlock_o *__this_00;
		Wardraft_Weapons_Attachments_GunSpec_o *__this_01;
		Wardraft_Weapons_Gun_o *gun;
		UnityEngine_Transform_o *copyRoot;
		System_Object_array *pSVar11;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *method_00;
		MethodInfo *method_01;
		UnityEngine_GameObject_o *extraout_x1_04;
		MethodInfo *method_02;
		MethodInfo *method_03;
		MethodInfo *method_04;
		MethodInfo *pMVar12;
		MethodInfo *method_05;
		MethodInfo *method_06;
		UnityEngine_GameObject_array *pUVar13;
		UnityEngine_Transform_array *pUVar14;
		System_Collections_Generic_List_Renderer__o *pSVar15;
		ulong uVar16;
		UnityEngine_Vector3_StaticFields *pUVar17;
		System_Collections_Generic_List_BoxCollider__o *pSVar18;
		UnityEngine_Object_o *pUVar19;
		UnityEngine_GameObject_o **ppUVar20;
		long lVar21;
		MethodInfo *pMVar22;
		long lVar23;
		UnityEngine_MaterialPropertyBlock_o **ppUVar24;
		ulong uVar25;
		UnityEngine_GameObject_o *pUVar26;
		UnityEngine_Transform_o *pUVar27;
		Wardraft_Weapons_MagazineWell_o *x;
		UnityEngine_Transform_o *t;
		UnityEngine_Material_o *pUVar28;
		System_Collections_Generic_Dictionary_GameObject__GameObject__o *__this_02;
		undefined4 uVar29;
		undefined4 uVar30;
		float fVar31;
		float fVar32;
		UnityEngine_Vector3_o value;
		UnityEngine_Vector3_o value_00;
		undefined1 auStack_90 [8];
		undefined1 auStack_88 [32];
		Wardraft_Weapons_Attachments_Loadout_o aWStack_68 [4];
		undefined8 uStack_58;

		pMVar12 = (ulong)(uint)flashSlot;
		ppUVar24 = &this.mpb;
		if (*ppUVar24 == null) {
			__this_00 =  func_0x02600c80(UnityEngine_MaterialPropertyBlock_TypeInfo);
			UnityEngine_MaterialPropertyBlock.ctor(__this_00);
			*ppUVar24 = __this_00;
			func_0x026009b8(ppUVar24,__this_00);
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar5 = UnityEngine_Object.op_Equality(gunPrefab,null);
		if (bVar5) {
			pMVar12 = extraout_x1;
			Wardraft_CargoPlane_StationHologram.FinishPartFx(this,pMVar12);
			pUVar13 = this.parts;
			if (pUVar13 != null) {
				lVar21 = 4;
				lVar23 = 0x20;
				do {
					uVar10 = (uint)pUVar13.Length;
					uVar25 = lVar21 - 4;
					if ((long)(int)uVar10 <= (long)uVar25) {
						ppUVar20 = &this.built;
						pUVar19 = *ppUVar20;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar5 = UnityEngine_Object.op_Inequality(pUVar19,null);
						if (bVar5) {
							if (*ppUVar20 == null) break;
							UnityEngine_GameObject.SetActive(*ppUVar20,false);
						}
						this.built = 0x0;
						func_0x026009b8(ppUVar20,0);
						this.builtPrefab = 0x0;
						func_0x026009b8(&this.builtPrefab,0);
						this.builtMag = 0x0;
						func_0x026009b8(&this.builtMag,0);
						pSVar15 = this.renderers;
						if (pSVar15 != null) {
							iVar2 = pSVar15._size;
							pSVar15._size = 0;
							pSVar15._version = pSVar15._version + 1;
							if (0 < iVar2) {
								System_Array.Clear(pSVar15._items,0,iVar2);
							}
							uStack_58._0_4_ = 0.0;
							uStack_58._4_4_ = 0.0;
							if (this.holders != null) {
								System_Collections_Generic_Dictionary<object,_object>.GetEnumerator( auStack_88, this.holders,  Method_System_Collections_Generic_Dictionary<Renderer,_GameObject>_GetEnumerator__);
								uStack_58._0_4_ = (float)auStack_88._8_4_;
								uStack_58._4_4_ = (float)auStack_88._12_4_;
								while (bVar5 = System_Collections_Generic_Dictionary_Enumerator<object,_object>.MoveNext(&stack0xffffffffffffffa0,  Method_System_Collections_Generic_Dictionary_Enumerator<Renderer,_GameObject>_MoveNext__), bVar5) {
									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									bVar5 = UnityEngine_Object.op_Inequality(auStack_88._24_8_, 0x0);
									if (bVar5) {
										bVar5 = UnityEngine_GameObject.get_activeSelf(auStack_88._24_8_);
										if (bVar5) {
											UnityEngine_GameObject.SetActive(auStack_88._24_8_,false);
										}
									}
								}
								System_Collections_Generic_Dictionary_Enumerator<object,_object>.Dispose( &stack0xffffffffffffffa0,  Method_System_Collections_Generic_Dictionary_Enumerator<Renderer,_GameObject>_Dispose__);
								pSVar18 = this.boxes;
								if (pSVar18 != null) {
									iVar2 = pSVar18._size;
									pSVar18._size = 0;
									pSVar18._version = pSVar18._version + 1;
									if (0 < iVar2) {
										System_Array.Clear(pSVar18._items,0,iVar2);
									}
									return;
								}
							}
							ThrowNullReferenceException();
						}
						break;
					}
					if (uVar10 <= uVar25) {
		LAB_026e6ce4:
						ThrowIndexOutOfRangeException();
					}
					pUVar19 = pUVar13[lVar21 + -4];
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pMVar12 = 0x0;
					bVar5 = UnityEngine_Object.op_Inequality(pUVar19,null);
					if (bVar5) {
						pUVar13 = this.parts;
						if (pUVar13 == null) break;
						if ((uint)pUVar13.Length <= uVar25) goto LAB_026e6ce4;
						Wardraft_CargoPlane_StationHologram.ReleasePart(this,pUVar13[lVar21 + -4],pMVar12);
					}
					pUVar13 = this.parts;
					if (pUVar13 == null) break;
					if ((uint)pUVar13.Length <= uVar25) goto LAB_026e6ce4;
					puVar1 = (undefined8 *)((long)pUVar13.m_Items + lVar23 + -0x20);
					*puVar1 = 0;
					func_0x026009b8(puVar1,0);
					pUVar14 = this.mountCopies;
					if (pUVar14 == null) break;
					if ((uint)pUVar14.Length <= uVar25) goto LAB_026e6ce4;
					puVar1 = (undefined8 *)((long)pUVar14.m_Items + lVar23 + -0x20);
					*puVar1 = 0;
					func_0x026009b8(puVar1,0);
					pUVar13 = this.parts;
					lVar21 = lVar21 + 1;
					lVar23 = lVar23 + 8;
				} while (pUVar13 != null);
			}
			ThrowNullReferenceException();
		}
		if ((Wardraft_Weapons_Attachments_AttachmentVisuals_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		__this_01 = Wardraft_Weapons_Attachments_AttachmentVisuals.SpecOf(gunPrefab);
		if (__this_01 != null) {
			l = Wardraft_Weapons_Attachments_GunSpec.Clean(__this_01,l);
		}
		method_05 = (ulong)l.code;
		pUVar19 = this.builtPrefab;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar5 = UnityEngine_Object.op_Equality(gunPrefab,pUVar19);
		if (bVar5) {
			pUVar19 = this.built;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar5 = UnityEngine_Object.op_Inequality(pUVar19,null);
			if (bVar5) {
				uStack_58._0_2_ = l.code;
				method_06 = pMVar12;
				aWStack_68[0].code = (this.shown).code;
				if (aWStack_68[0].code != l.code) {
					(this.shown).code = l.code;
					if ((Wardraft_Weapons_Attachments_Loadout_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar6 = Wardraft_Weapons_Attachments_Loadout.Get(aWStack_68,1);
					bVar7 = Wardraft_Weapons_Attachments_Loadout.Get(&uStack_58,1);
					bVar8 = Wardraft_Weapons_Attachments_Loadout.Get(aWStack_68,0);
					bVar9 = Wardraft_Weapons_Attachments_Loadout.Get(&uStack_58,0);
					if (((bVar6 == 0) == (bVar7 != 0)) || ((bVar8 == 0) == (bVar9 != 0))) {
						pUVar26 = this.built;
						WVar4.code = uStack_58._0_2_;
						if ((Wardraft_Weapons_Attachments_AttachmentVisuals_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						method_05 = 0x0;
						Wardraft_Weapons_Attachments_AttachmentVisuals.SetStripped(pUVar26,__this_01,WVar4);
					}
					pMVar22 = 0x0;
					lVar21 = 0x20;
					do {
						if ((Wardraft_Weapons_Attachments_Loadout_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar6 = (byte)pMVar22;
						bVar7 = Wardraft_Weapons_Attachments_Loadout.Get(aWStack_68,bVar6);
						bVar8 = Wardraft_Weapons_Attachments_Loadout.Get(&uStack_58,bVar6);
						uVar10 = (uint)bVar8;
						method_00 = extraout_x1_01;
						if (bVar7 != uVar10) {
							pUVar13 = this.parts;
							this._PartChanges_k__BackingField = this._PartChanges_k__BackingField + 1;
							if (pUVar13 == null) {
		LAB_026e6ff8:
								ThrowNullReferenceException();
							}
							if ((ulong)(uint)pUVar13.Length <= pMVar22) {
		LAB_026e6ffc:
								ThrowIndexOutOfRangeException();
							}
							pUVar19 = pUVar13[(long)pMVar22];
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar5 = UnityEngine_Object.op_Inequality(pUVar19,null);
							if (bVar5) {
								pUVar13 = this.parts;
								if (pUVar13 == null) goto LAB_026e6ff8;
								if ((ulong)(uint)pUVar13.Length <= pMVar22) goto LAB_026e6ffc;
								Wardraft_CargoPlane_StationHologram.StartFx(this,pUVar13[(long)pMVar22],false,method_05);
							}
							pUVar13 = this.parts;
							if (uVar10 == 0) {
								pUVar26 = 0x0;
							}
							else {
								method_05 = (ulong)uVar10;
								pUVar26 = Wardraft_CargoPlane_StationHologram.TakePart(this,gunPrefab,bVar6,bVar8,method_06);
							}
							if (pUVar13 == null) goto LAB_026e6ff8;
							if ((ulong)(uint)pUVar13.Length <= pMVar22) goto LAB_026e6ffc;
							pUVar13[(long)pMVar22] = pUVar26;
							func_0x026009b8((long)pUVar13.m_Items + lVar21 + -0x20);
							pUVar13 = this.parts;
							if (pUVar13 == null) goto LAB_026e6ff8;
							if ((ulong)(uint)pUVar13.Length <= pMVar22) goto LAB_026e6ffc;
							pUVar19 = pUVar13[(long)pMVar22];
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar5 = UnityEngine_Object.op_Inequality(pUVar19,null);
							method_00 = extraout_x1_02;
							if (bVar5) {
								pUVar13 = this.parts;
								if (pUVar13 == null) goto LAB_026e6ff8;
								if ((ulong)(uint)pUVar13.Length <= pMVar22) goto LAB_026e6ffc;
								Wardraft_CargoPlane_StationHologram.StartFx(this,pUVar13[(long)pMVar22],true,method_05);
								method_00 = extraout_x1_03;
							}
							if (pMVar12 == pMVar22) {
								this.flash = 1.0;
							}
						}
						pMVar22 = pMVar22 + 1;
						lVar21 = lVar21 + 8;
					} while (pMVar22 != 0x5);
					Wardraft_CargoPlane_StationHologram.Refit(this,method_00);
					Wardraft_CargoPlane_StationHologram.Apply(this,method_01);
				}
				return;
			}
		}
		pUVar26 = gunPrefab;
		aWStack_68[0].code = l.code;
		auStack_88._16_8_ = 0x0;
		auStack_88._24_8_ = 0x0;
		Wardraft_CargoPlane_StationHologram.Clear(this,pUVar26);
		this._FullBuilds_k__BackingField = this._FullBuilds_k__BackingField + 1;
		if (gunPrefab == null) goto LAB_026e76a8;
		gun =  UnityEngine_GameObject.GetComponent<object>(gunPrefab,Method_UnityEngine_GameObject_GetComponent<Gun>__);
		if (this.copies == null) goto LAB_026e76a8;
		bVar5 = System_Collections_Generic_Dictionary<object,_object>.TryGetValue(this.copies, gunPrefab,(Il2CppObject **)(auStack_88 + 0x18),  Method_System_Collections_Generic_Dictionary<GameObject,_GameObject>_TryGetValue__);
		uVar3 = auStack_88._24_8_;
		if (bVar5) {
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar5 = UnityEngine_Object.op_Equality(uVar3,null);
			if (bVar5) goto LAB_026e712c;
		}
		else {
		LAB_026e712c:
			pUVar27 = this.pivot;
			pUVar28 = this.material;
			if ((Wardraft_Weapons_Attachments_AttachmentVisuals_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			auStack_88._24_8_ = Wardraft_Weapons_Attachments_AttachmentVisuals.MeshCopy(gunPrefab,pUVar27,pUVar28);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			pUVar26 = 0x0;
			bVar5 = UnityEngine_Object.op_Inequality(magPrefab,null);
			if (bVar5) {
				if (gun == null) goto LAB_026e76a8;
				x = gun.magazineWell;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pUVar26 = 0x0;
				bVar5 = UnityEngine_Object.op_Inequality(x,null);
				if (bVar5) {
					if (gun.magazineWell == null) goto LAB_026e76a8;
					t = gun.magazineWell.socket;
					pUVar27 = UnityEngine_GameObject.get_transform(gunPrefab);
					if (auStack_88._24_8_ == null) goto LAB_026e76a8;
					copyRoot = UnityEngine_GameObject.get_transform(auStack_88._24_8_);
					if ((Wardraft_Weapons_Attachments_AttachmentVisuals_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_Weapons_Attachments_AttachmentVisuals_TypeInfo);
					}
					pUVar27 = Wardraft_Weapons_Attachments_AttachmentVisuals.Mirror(t,pUVar27,copyRoot);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					pUVar26 = 0x0;
					bVar5 = UnityEngine_Object.op_Inequality(pUVar27,null);
					if (bVar5) {
						__this_02 = this.seatedMags;
						pUVar28 = this.material;
						if ((Wardraft_Weapons_Attachments_AttachmentVisuals_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pUVar26 = Wardraft_Weapons_Attachments_AttachmentVisuals.MeshCopy(magPrefab,pUVar27,pUVar28);
						if (__this_02 == null) goto LAB_026e76a8;
						System_Collections_Generic_Dictionary<object,_object>.set_Item(__this_02, gunPrefab,pUVar26,  Method_System_Collections_Generic_Dictionary<GameObject,_GameObject>_set_Item__);
					}
				}
			}
			Wardraft_CargoPlane_StationHologram.SetLayer(this,auStack_88._24_8_,pUVar26);
			if ((auStack_88._24_8_ == null) || (pSVar11 = UnityEngine_GameObject.GetComponentsInChildren<object>(auStack_88._24_8_,true,  Method_UnityEngine_GameObject_GetComponentsInChildren<Collider>__), pSVar11 == null)) goto LAB_026e76a8;
			if (0 < (int)pSVar11.Length) {
				uVar25 = 0;
				uVar16 = pSVar11.Length & 0xffffffff;
				do {
					if (uVar16 <= uVar25) goto LAB_026e76ac;
					pUVar19 = pSVar11[uVar25];
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					UnityEngine_Object.Destroy(pUVar19);
					uVar10 = (uint)pSVar11.Length;
					uVar16 = (ulong)uVar10;
					uVar25 = uVar25 + 1;
				} while ((long)uVar25 < (long)(int)uVar10);
			}
			if (this.copies == null) goto LAB_026e76a8;
			System_Collections_Generic_Dictionary<object,_object>.set_Item(this.copies, gunPrefab,auStack_88._24_8_,  Method_System_Collections_Generic_Dictionary<GameObject,_GameObject>_set_Item__);
		}
		if (auStack_88._24_8_ != null) {
			UnityEngine_GameObject.SetActive(auStack_88._24_8_,true);
			if (this.seatedMags != null) {
				bVar5 = System_Collections_Generic_Dictionary<object,_object>.TryGetValue( this.seatedMags,gunPrefab, (Il2CppObject **)(auStack_88 + 0x10),  Method_System_Collections_Generic_Dictionary<GameObject,_GameObject>_TryGetValue__);
				pUVar26 = auStack_88._16_8_;
				if (!bVar5) {
					pUVar26 = 0x0;
				}
				ppUVar20 = &this.builtMag;
				*ppUVar20 = pUVar26;
				func_0x026009b8(ppUVar20);
				pUVar19 = *ppUVar20;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar5 = UnityEngine_Object.op_Inequality(pUVar19,null);
				if (bVar5) {
					if (*ppUVar20 == null) goto LAB_026e76a8;
					UnityEngine_GameObject.SetActive(*ppUVar20,true);
				}
				WVar4.code = aWStack_68[0].code;
				uVar3 = auStack_88._24_8_;
				if ((Wardraft_Weapons_Attachments_AttachmentVisuals_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pMVar12 = 0x0;
				Wardraft_Weapons_Attachments_AttachmentVisuals.SetStripped(uVar3,__this_01,WVar4);
				this.built = auStack_88._24_8_;
				func_0x026009b8();
				this.builtPrefab = gunPrefab;
				func_0x026009b8(&this.builtPrefab,gunPrefab);
				uVar25 = 0;
				(this.shown).code = aWStack_68[0].code;
				lVar21 = 0x20;
				do {
					if ((Wardraft_Weapons_Attachments_Loadout_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar6 = Wardraft_Weapons_Attachments_Loadout.Get(aWStack_68,(byte)uVar25);
					pUVar13 = this.parts;
					if (bVar6 == 0) {
						pUVar26 = 0x0;
					}
					else {
						pMVar12 = (ulong)(uint)bVar6;
						pUVar26 = Wardraft_CargoPlane_StationHologram.TakePart(this,gunPrefab,(byte)uVar25,bVar6,method_05);
					}
					if (pUVar13 == null) goto LAB_026e76a8;
					if ((uint)pUVar13.Length <= uVar25) {
		LAB_026e76ac:
						ThrowIndexOutOfRangeException();
					}
					*(UnityEngine_GameObject_o **)((long)pUVar13.m_Items + lVar21 + -0x20) = pUVar26;
					func_0x026009b8();
					uVar25 = uVar25 + 1;
					lVar21 = lVar21 + 8;
				} while (uVar25 != 5);
				Wardraft_CargoPlane_StationHologram.QueuePrewarm(this,gunPrefab,__this_01,pMVar12);
				pUVar19 = auStack_88._24_8_;
				Wardraft_CargoPlane_StationHologram.FindMounts(this,gunPrefab,gun,auStack_88._24_8_,method_05);
				if (auStack_88._24_8_ != null) {
					pUVar27 = UnityEngine_GameObject.get_transform(auStack_88._24_8_);
					if ((pUVar27 != null) && (UnityEngine_Transform.set_localScale(pUVar27,UnityEngine_Vector3.oneVector), auStack_88._24_8_ != null)) {
						pUVar27 = UnityEngine_GameObject.get_transform(auStack_88._24_8_);
						if (pUVar27 != null) {
							UnityEngine_Transform.set_localPosition(pUVar27,UnityEngine_Vector3.zeroVector);
							Wardraft_CargoPlane_StationHologram.BoundsOf(auStack_90,this, auStack_88._24_8_,true,pUVar19);
							(this.localBounds).m_Extents.y = (float)auStack_88._8_4_;
							(this.localBounds).m_Extents.z = (float)auStack_88._12_4_;
							fVar31 = (this.localBounds).m_Extents.y;
							fVar32 = (this.localBounds).m_Extents.z;
							*(undefined8 *)&(this.localBounds).m_Center.z = auStack_88._0_8_;
							(this.localBounds).m_Center.x = (float)auStack_90._0_4_;
							(this.localBounds).m_Center.y = (float)auStack_90._4_4_;
							fVar31 = fVar31 + fVar31;
							if (fVar31 <= 0.03) {
								fVar31 = 0.03;
							}
							fVar32 = this.maxLength / (fVar32 + fVar32);
							fVar31 = this.maxHeight / fVar31;
							if (fVar31 <= fVar32) {
								fVar32 = fVar31;
							}
							fVar31 = this.maxScale;
							if (fVar32 <= this.maxScale) {
								fVar31 = fVar32;
							}
							if (fVar32 < this.minScale) {
								fVar31 = this.minScale;
							}
							if (auStack_88._24_8_ != null) {
								pUVar27 = UnityEngine_GameObject.get_transform(auStack_88._24_8_);
								if (pUVar27 != null) {
									pUVar17 = UnityEngine_Vector3_TypeInfo.static_fields;
									value.z = fVar31 * (pUVar17.oneVector).z;
									value.y = fVar31 * (pUVar17.oneVector).y;
									value.x = fVar31 * (pUVar17.oneVector).x;
									UnityEngine_Transform.set_localScale(pUVar27,value);
									if ((auStack_88._24_8_ != null) && (pUVar27 = UnityEngine_GameObject.get_transform(auStack_88._24_8_), pUVar27 != null)) {
										uVar29 = (this.localBounds).m_Center.x;
										uVar30 = (this.localBounds).m_Center.y;
										value_00.z = fVar31 * -(this.localBounds).m_Center.z;
										value_00.x = -(float)uVar29 * fVar31;
										value_00.y = -(float)uVar30 * fVar31;
										UnityEngine_Transform.set_localPosition(pUVar27,value_00);
										Wardraft_CargoPlane_StationHologram.Refit(this,method_02);
										Wardraft_CargoPlane_StationHologram.BuildIn(this,method_03);
										Wardraft_CargoPlane_StationHologram.Apply(this,method_04);
										return;
									}
								}
							}
						}
					}
				}
			}
		}
		LAB_026e76a8:
		ThrowNullReferenceException();
	}

	private void Clear()
	{
		undefined8 *puVar1;
		int iVar2;
		uint uVar3;
		bool bVar4;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		UnityEngine_GameObject_array *pUVar5;
		UnityEngine_Transform_array *pUVar6;
		System_Collections_Generic_List_Renderer__o *pSVar7;
		System_Collections_Generic_List_BoxCollider__o *pSVar8;
		UnityEngine_Object_o *pUVar9;
		UnityEngine_GameObject_o **ppUVar10;
		long lVar11;
		long lVar12;
		ulong uVar13;
		System_Collections_Generic_Dictionary_Enumerator_TKey__TValue__o SStack_88;
		System_Collections_Generic_Dictionary_TKey__TValue__o *pSStack_60;
		undefined8 uStack_58;
		Il2CppObject *pIStack_50;
		UnityEngine_Object_o *pUStack_48;

		Wardraft_CargoPlane_StationHologram.FinishPartFx(this,method);
		pUVar5 = this.parts;
		if (pUVar5 != null) {
			lVar11 = 4;
			lVar12 = 0x20;
			do {
				uVar3 = (uint)pUVar5.Length;
				uVar13 = lVar11 - 4;
				if ((long)(int)uVar3 <= (long)uVar13) {
					ppUVar10 = &this.built;
					pUVar9 = *ppUVar10;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar4 = UnityEngine_Object.op_Inequality(pUVar9,null);
					if (bVar4) {
						if (*ppUVar10 == null) break;
						UnityEngine_GameObject.SetActive(*ppUVar10,false);
					}
					this.built = 0x0;
					func_0x026009b8(ppUVar10,0);
					this.builtPrefab = 0x0;
					func_0x026009b8(&this.builtPrefab,0);
					this.builtMag = 0x0;
					func_0x026009b8(&this.builtMag,0);
					pSVar7 = this.renderers;
					if (pSVar7 != null) {
						iVar2 = pSVar7._size;
						pSVar7._size = 0;
						pSVar7._version = pSVar7._version + 1;
						if (0 < iVar2) {
							System_Array.Clear(pSVar7._items,0,iVar2);
						}
						uStack_58._0_4_ = 0;
						uStack_58._4_4_ = 0;
						pSStack_60 = 0x0;
						pUStack_48 = 0x0;
						pIStack_50 = 0x0;
						if (this.holders != null) {
							System_Collections_Generic_Dictionary<object,_object>.GetEnumerator(&SStack_88, this.holders,  Method_System_Collections_Generic_Dictionary<Renderer,_GameObject>_GetEnumerator__);
							uStack_58._0_4_ = SStack_88._version;
							uStack_58._4_4_ = SStack_88._index;
							pSStack_60 = SStack_88._dictionary;
							pUStack_48 = SStack_88._current.value;
							pIStack_50 = SStack_88._current.key;
							while (bVar4 = System_Collections_Generic_Dictionary_Enumerator<object,_object>.MoveNext(&pSStack_60,  Method_System_Collections_Generic_Dictionary_Enumerator<Renderer,_GameObject>_MoveNext__), pUVar9 = pUStack_48, bVar4) {
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar4 = UnityEngine_Object.op_Inequality(pUVar9,null);
								if (bVar4) {
									bVar4 = UnityEngine_GameObject.get_activeSelf(pUVar9);
									if (bVar4) {
										UnityEngine_GameObject.SetActive(pUVar9,false);
									}
								}
							}
							System_Collections_Generic_Dictionary_Enumerator<object,_object>.Dispose( &pSStack_60,  Method_System_Collections_Generic_Dictionary_Enumerator<Renderer,_GameObject>_Dispose__);
							pSVar8 = this.boxes;
							if (pSVar8 != null) {
								iVar2 = pSVar8._size;
								pSVar8._size = 0;
								pSVar8._version = pSVar8._version + 1;
								if (0 < iVar2) {
									System_Array.Clear(pSVar8._items,0,iVar2);
								}
								return;
							}
						}
						ThrowNullReferenceException();
					}
					break;
				}
				if (uVar3 <= uVar13) {
		LAB_026e6ce4:
					ThrowIndexOutOfRangeException();
				}
				pUVar9 = pUVar5[lVar11 + -4];
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				method_00 = 0x0;
				bVar4 = UnityEngine_Object.op_Inequality(pUVar9,null);
				if (bVar4) {
					pUVar5 = this.parts;
					if (pUVar5 == null) break;
					if ((uint)pUVar5.Length <= uVar13) goto LAB_026e6ce4;
					Wardraft_CargoPlane_StationHologram.ReleasePart(this,pUVar5[lVar11 + -4],method_00);
				}
				pUVar5 = this.parts;
				if (pUVar5 == null) break;
				if ((uint)pUVar5.Length <= uVar13) goto LAB_026e6ce4;
				puVar1 = (undefined8 *)((long)pUVar5.m_Items + lVar12 + -0x20);
				*puVar1 = 0;
				func_0x026009b8(puVar1,0);
				pUVar6 = this.mountCopies;
				if (pUVar6 == null) break;
				if ((uint)pUVar6.Length <= uVar13) goto LAB_026e6ce4;
				puVar1 = (undefined8 *)((long)pUVar6.m_Items + lVar12 + -0x20);
				*puVar1 = 0;
				func_0x026009b8(puVar1,0);
				pUVar5 = this.parts;
				lVar11 = lVar11 + 1;
				lVar12 = lVar12 + 8;
			} while (pUVar5 != null);
		}
		ThrowNullReferenceException();
	}

	private void FullBuild(GameObject gunPrefab, GameObject magPrefab, GunSpec spec, Loadout l)
	{
		uint uVar1;
		Wardraft_Weapons_Attachments_Loadout_o l_00;
		bool bVar2;
		byte id;
		Wardraft_Weapons_Gun_o *gun;
		UnityEngine_Transform_o *copyRoot;
		System_Object_array *pSVar3;
		UnityEngine_GameObject_o *extraout_x1;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		UnityEngine_GameObject_o *pUVar4;
		MethodInfo *method_03;
		MethodInfo *method_04;
		ulong uVar5;
		UnityEngine_Vector3_StaticFields *pUVar6;
		UnityEngine_GameObject_o **ppUVar7;
		UnityEngine_Transform_o *pUVar8;
		Wardraft_Weapons_MagazineWell_o *x;
		UnityEngine_Transform_o *t;
		UnityEngine_Object_o *pUVar9;
		long lVar10;
		UnityEngine_Material_o *pUVar11;
		System_Collections_Generic_Dictionary_GameObject__GameObject__o *__this_00;
		ulong uVar12;
		UnityEngine_GameObject_array *pUVar13;
		undefined4 uVar14;
		undefined4 uVar15;
		float fVar16;
		float fVar17;
		UnityEngine_Vector3_o value;
		UnityEngine_Vector3_o value_00;
		UnityEngine_Bounds_o UStack_90;
		UnityEngine_GameObject_o *pUStack_78;
		UnityEngine_Object_o *pUStack_70;
		Wardraft_Weapons_Attachments_Loadout_o aWStack_68 [4];

		method_04 = (ulong)l.code;
		pUVar4 = gunPrefab;
		aWStack_68[0].code = l.code;
		pUStack_78 = 0x0;
		pUStack_70 = 0x0;
		Wardraft_CargoPlane_StationHologram.Clear(this,pUVar4);
		this._FullBuilds_k__BackingField = this._FullBuilds_k__BackingField + 1;
		if (gunPrefab == null) goto LAB_026e76a8;
		gun =  UnityEngine_GameObject.GetComponent<object>(gunPrefab,Method_UnityEngine_GameObject_GetComponent<Gun>__);
		if (this.copies == null) goto LAB_026e76a8;
		bVar2 = System_Collections_Generic_Dictionary<object,_object>.TryGetValue(this.copies, gunPrefab,(Il2CppObject **)&pUStack_70,  Method_System_Collections_Generic_Dictionary<GameObject,_GameObject>_TryGetValue__);
		pUVar9 = pUStack_70;
		if (bVar2) {
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Equality(pUVar9,null);
			if (bVar2) goto LAB_026e712c;
		}
		else {
		LAB_026e712c:
			pUVar8 = this.pivot;
			pUVar11 = this.material;
			if ((Wardraft_Weapons_Attachments_AttachmentVisuals_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pUStack_70 =  Wardraft_Weapons_Attachments_AttachmentVisuals.MeshCopy(gunPrefab,pUVar8,pUVar11);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			pUVar4 = 0x0;
			bVar2 = UnityEngine_Object.op_Inequality(magPrefab,null);
			if (bVar2) {
				if (gun == null) goto LAB_026e76a8;
				x = gun.magazineWell;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pUVar4 = 0x0;
				bVar2 = UnityEngine_Object.op_Inequality(x,null);
				if (bVar2) {
					if (gun.magazineWell == null) goto LAB_026e76a8;
					t = gun.magazineWell.socket;
					pUVar8 = UnityEngine_GameObject.get_transform(gunPrefab);
					if (pUStack_70 == null) goto LAB_026e76a8;
					copyRoot = UnityEngine_GameObject.get_transform(pUStack_70);
					if ((Wardraft_Weapons_Attachments_AttachmentVisuals_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_Weapons_Attachments_AttachmentVisuals_TypeInfo);
					}
					pUVar8 = Wardraft_Weapons_Attachments_AttachmentVisuals.Mirror(t,pUVar8,copyRoot);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					pUVar4 = 0x0;
					bVar2 = UnityEngine_Object.op_Inequality(pUVar8,null);
					if (bVar2) {
						__this_00 = this.seatedMags;
						pUVar11 = this.material;
						if ((Wardraft_Weapons_Attachments_AttachmentVisuals_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pUVar4 = Wardraft_Weapons_Attachments_AttachmentVisuals.MeshCopy(magPrefab,pUVar8,pUVar11);
						if (__this_00 == null) goto LAB_026e76a8;
						System_Collections_Generic_Dictionary<object,_object>.set_Item(__this_00, gunPrefab,pUVar4,  Method_System_Collections_Generic_Dictionary<GameObject,_GameObject>_set_Item__);
					}
				}
			}
			Wardraft_CargoPlane_StationHologram.SetLayer(this,pUStack_70,pUVar4);
			if ((pUStack_70 == null) || (pSVar3 = UnityEngine_GameObject.GetComponentsInChildren<object>(pUStack_70,true,  Method_UnityEngine_GameObject_GetComponentsInChildren<Collider>__), pSVar3 == null)) goto LAB_026e76a8;
			if (0 < (int)pSVar3.Length) {
				uVar12 = 0;
				uVar5 = pSVar3.Length & 0xffffffff;
				do {
					if (uVar5 <= uVar12) goto LAB_026e76ac;
					pUVar9 = pSVar3[uVar12];
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					UnityEngine_Object.Destroy(pUVar9);
					uVar1 = (uint)pSVar3.Length;
					uVar5 = (ulong)uVar1;
					uVar12 = uVar12 + 1;
				} while ((long)uVar12 < (long)(int)uVar1);
			}
			if (this.copies == null) goto LAB_026e76a8;
			System_Collections_Generic_Dictionary<object,_object>.set_Item(this.copies, gunPrefab,pUStack_70,  Method_System_Collections_Generic_Dictionary<GameObject,_GameObject>_set_Item__);
		}
		if (pUStack_70 != null) {
			UnityEngine_GameObject.SetActive(pUStack_70,true);
			if (this.seatedMags != null) {
				bVar2 = System_Collections_Generic_Dictionary<object,_object>.TryGetValue( this.seatedMags,gunPrefab,(Il2CppObject **)&pUStack_78,  Method_System_Collections_Generic_Dictionary<GameObject,_GameObject>_TryGetValue__);
				pUVar4 = pUStack_78;
				if (!bVar2) {
					pUVar4 = 0x0;
				}
				ppUVar7 = &this.builtMag;
				*ppUVar7 = pUVar4;
				func_0x026009b8(ppUVar7);
				pUVar9 = *ppUVar7;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Object.op_Inequality(pUVar9,null);
				if (bVar2) {
					if (*ppUVar7 == null) goto LAB_026e76a8;
					UnityEngine_GameObject.SetActive(*ppUVar7,true);
				}
				l_00.code = aWStack_68[0].code;
				pUVar9 = pUStack_70;
				if ((Wardraft_Weapons_Attachments_AttachmentVisuals_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				method_03 = 0x0;
				Wardraft_Weapons_Attachments_AttachmentVisuals.SetStripped(pUVar9,spec,l_00);
				this.built = pUStack_70;
				func_0x026009b8();
				this.builtPrefab = gunPrefab;
				func_0x026009b8(&this.builtPrefab,gunPrefab);
				uVar12 = 0;
				(this.shown).code = aWStack_68[0].code;
				lVar10 = 0x20;
				do {
					if ((Wardraft_Weapons_Attachments_Loadout_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					id = Wardraft_Weapons_Attachments_Loadout.Get(aWStack_68,(byte)uVar12);
					pUVar13 = this.parts;
					if (id == 0) {
						pUVar4 = 0x0;
					}
					else {
						method_03 = (ulong)(uint)id;
						pUVar4 = Wardraft_CargoPlane_StationHologram.TakePart(this,gunPrefab,(byte)uVar12,id,method_04);
					}
					if (pUVar13 == null) goto LAB_026e76a8;
					if ((uint)pUVar13.Length <= uVar12) {
		LAB_026e76ac:
						ThrowIndexOutOfRangeException();
					}
					*(UnityEngine_GameObject_o **)((long)pUVar13.m_Items + lVar10 + -0x20) = pUVar4;
					func_0x026009b8();
					uVar12 = uVar12 + 1;
					lVar10 = lVar10 + 8;
				} while (uVar12 != 5);
				Wardraft_CargoPlane_StationHologram.QueuePrewarm(this,gunPrefab,spec,method_03);
				pUVar9 = pUStack_70;
				Wardraft_CargoPlane_StationHologram.FindMounts(this,gunPrefab,gun,pUStack_70,method_04);
				if (pUStack_70 != null) {
					pUVar8 = UnityEngine_GameObject.get_transform(pUStack_70);
					if ((pUVar8 != null) && (UnityEngine_Transform.set_localScale(pUVar8,UnityEngine_Vector3.oneVector), pUStack_70 != null)) {
						pUVar8 = UnityEngine_GameObject.get_transform(pUStack_70);
						if (pUVar8 != null) {
							UnityEngine_Transform.set_localPosition(pUVar8,UnityEngine_Vector3.zeroVector);
							Wardraft_CargoPlane_StationHologram.BoundsOf(&UStack_90,this,pUStack_70,true, pUVar9);
							(this.localBounds).m_Extents.y = UStack_90.m_Extents.y;
							(this.localBounds).m_Extents.z = UStack_90.m_Extents.z;
							fVar16 = (this.localBounds).m_Extents.y;
							fVar17 = (this.localBounds).m_Extents.z;
							*(undefined8 *)&(this.localBounds).m_Center.z = UStack_90._8_8_;
							(this.localBounds).m_Center.x = UStack_90.m_Center.x;
							(this.localBounds).m_Center.y = UStack_90.m_Center.y;
							fVar16 = fVar16 + fVar16;
							if (fVar16 <= 0.03) {
								fVar16 = 0.03;
							}
							fVar17 = this.maxLength / (fVar17 + fVar17);
							fVar16 = this.maxHeight / fVar16;
							if (fVar16 <= fVar17) {
								fVar17 = fVar16;
							}
							fVar16 = this.maxScale;
							if (fVar17 <= this.maxScale) {
								fVar16 = fVar17;
							}
							if (fVar17 < this.minScale) {
								fVar16 = this.minScale;
							}
							if (pUStack_70 != null) {
								pUVar8 = UnityEngine_GameObject.get_transform(pUStack_70);
								if (pUVar8 != null) {
									pUVar6 = UnityEngine_Vector3_TypeInfo.static_fields;
									value.z = fVar16 * (pUVar6.oneVector).z;
									value.y = fVar16 * (pUVar6.oneVector).y;
									value.x = fVar16 * (pUVar6.oneVector).x;
									UnityEngine_Transform.set_localScale(pUVar8,value);
									if ((pUStack_70 != null) && (pUVar8 = UnityEngine_GameObject.get_transform(pUStack_70), pUVar8 != null)) {
										uVar14 = (this.localBounds).m_Center.x;
										uVar15 = (this.localBounds).m_Center.y;
										value_00.z = fVar16 * -(this.localBounds).m_Center.z;
										value_00.x = -(float)uVar14 * fVar16;
										value_00.y = -(float)uVar15 * fVar16;
										UnityEngine_Transform.set_localPosition(pUVar8,value_00);
										Wardraft_CargoPlane_StationHologram.Refit(this,method_00);
										Wardraft_CargoPlane_StationHologram.BuildIn(this,method_01);
										Wardraft_CargoPlane_StationHologram.Apply(this,method_02);
										return;
									}
								}
							}
						}
					}
				}
			}
		}
		LAB_026e76a8:
		ThrowNullReferenceException();
	}

	private void ChangeParts(GameObject gunPrefab, GunSpec spec, Loadout l, int flashSlot)
	{
		Wardraft_Weapons_Attachments_Loadout_o l_00;
		byte bVar1;
		byte bVar2;
		byte bVar3;
		byte bVar4;
		bool bVar5;
		uint uVar6;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *pMVar7;
		MethodInfo *method_03;
		UnityEngine_GameObject_array *pUVar8;
		MethodInfo *pMVar9;
		UnityEngine_Object_o *pUVar10;
		UnityEngine_GameObject_o *pUVar11;
		long lVar12;
		Wardraft_Weapons_Attachments_Loadout_o aWStack_68 [4];
		Wardraft_Weapons_Attachments_Loadout_o aWStack_58 [4];

		pMVar7 = (ulong)(uint)flashSlot;
		method_02 = (ulong)l.code;
		method_03 = pMVar7;
		aWStack_58[0].code = l.code;
		aWStack_68[0].code = (this.shown).code;
		if (aWStack_68[0].code != l.code) {
			(this.shown).code = l.code;
			if ((Wardraft_Weapons_Attachments_Loadout_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = Wardraft_Weapons_Attachments_Loadout.Get(aWStack_68,1);
			bVar2 = Wardraft_Weapons_Attachments_Loadout.Get(aWStack_58,1);
			bVar3 = Wardraft_Weapons_Attachments_Loadout.Get(aWStack_68,0);
			bVar4 = Wardraft_Weapons_Attachments_Loadout.Get(aWStack_58,0);
			l_00.code = aWStack_58[0].code;
			if (((bVar1 == 0) == (bVar2 != 0)) || ((bVar3 == 0) == (bVar4 != 0))) {
				pUVar11 = this.built;
				if ((Wardraft_Weapons_Attachments_AttachmentVisuals_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				method_02 = 0x0;
				Wardraft_Weapons_Attachments_AttachmentVisuals.SetStripped(pUVar11,spec,l_00);
			}
			pMVar9 = 0x0;
			lVar12 = 0x20;
			do {
				if ((Wardraft_Weapons_Attachments_Loadout_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = (byte)pMVar9;
				bVar2 = Wardraft_Weapons_Attachments_Loadout.Get(aWStack_68,bVar1);
				bVar3 = Wardraft_Weapons_Attachments_Loadout.Get(aWStack_58,bVar1);
				uVar6 = (uint)bVar3;
				method_00 = extraout_x1;
				if (bVar2 != uVar6) {
					pUVar8 = this.parts;
					this._PartChanges_k__BackingField = this._PartChanges_k__BackingField + 1;
					if (pUVar8 == null) {
		LAB_026e6ff8:
						ThrowNullReferenceException();
					}
					if ((ulong)(uint)pUVar8.Length <= pMVar9) {
		LAB_026e6ffc:
						ThrowIndexOutOfRangeException();
					}
					pUVar10 = pUVar8[(long)pMVar9];
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar5 = UnityEngine_Object.op_Inequality(pUVar10,null);
					if (bVar5) {
						pUVar8 = this.parts;
						if (pUVar8 == null) goto LAB_026e6ff8;
						if ((ulong)(uint)pUVar8.Length <= pMVar9) goto LAB_026e6ffc;
						Wardraft_CargoPlane_StationHologram.StartFx(this,pUVar8[(long)pMVar9],false,method_02);
					}
					pUVar8 = this.parts;
					if (uVar6 == 0) {
						pUVar11 = 0x0;
					}
					else {
						method_02 = (ulong)uVar6;
						pUVar11 = Wardraft_CargoPlane_StationHologram.TakePart(this,gunPrefab,bVar1,bVar3,method_03);
					}
					if (pUVar8 == null) goto LAB_026e6ff8;
					if ((ulong)(uint)pUVar8.Length <= pMVar9) goto LAB_026e6ffc;
					pUVar8[(long)pMVar9] = pUVar11;
					func_0x026009b8((long)pUVar8.m_Items + lVar12 + -0x20);
					pUVar8 = this.parts;
					if (pUVar8 == null) goto LAB_026e6ff8;
					if ((ulong)(uint)pUVar8.Length <= pMVar9) goto LAB_026e6ffc;
					pUVar10 = pUVar8[(long)pMVar9];
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar5 = UnityEngine_Object.op_Inequality(pUVar10,null);
					method_00 = extraout_x1_00;
					if (bVar5) {
						pUVar8 = this.parts;
						if (pUVar8 == null) goto LAB_026e6ff8;
						if ((ulong)(uint)pUVar8.Length <= pMVar9) goto LAB_026e6ffc;
						Wardraft_CargoPlane_StationHologram.StartFx(this,pUVar8[(long)pMVar9],true,method_02);
						method_00 = extraout_x1_01;
					}
					if (pMVar7 == pMVar9) {
						this.flash = 1.0;
					}
				}
				pMVar9 = pMVar9 + 1;
				lVar12 = lVar12 + 8;
			} while (pMVar9 != 0x5);
			Wardraft_CargoPlane_StationHologram.Refit(this,method_00);
			Wardraft_CargoPlane_StationHologram.Apply(this,method_01);
		}
		return;
	}

	private void Prepare(GameObject go)
	{
		uint uVar1;
		System_Object_array *pSVar2;
		ulong uVar3;
		UnityEngine_Object_o *obj;
		ulong uVar4;

		Wardraft_CargoPlane_StationHologram.SetLayer(this,go,method);
		if ((go != null) && (pSVar2 = UnityEngine_GameObject.GetComponentsInChildren<object>(go,true, Method_UnityEngine_GameObject_GetComponentsInChildren<Collider>__), pSVar2 != null)) {
			if (0 < (int)pSVar2.Length) {
				uVar4 = 0;
				uVar3 = pSVar2.Length & 0xffffffff;
				do {
					obj = pSVar2[uVar4];
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					UnityEngine_Object.Destroy(obj);
					uVar1 = (uint)pSVar2.Length;
					uVar3 = (ulong)uVar1;
					uVar4 = uVar4 + 1;
				} while ((long)uVar4 < (long)(int)uVar1);
			}
			return;
		}
		ThrowNullReferenceException();
	}

	private void SetLayer(GameObject go)
	{
		uint uVar1;
		int value;
		System_Object_array *pSVar2;
		UnityEngine_GameObject_o *__this_00;
		UnityEngine_GameObject_o *__this_01;
		uint uVar3;

		if ((go != null) && (pSVar2 = UnityEngine_GameObject.GetComponentsInChildren<object>(go,true, Method_UnityEngine_GameObject_GetComponentsInChildren<Transform>__), pSVar2 != null)) {
			uVar1 = (uint)pSVar2.Length;
			if (0 < (int)uVar1) {
				uVar3 = 0;
				do {
					if (pSVar2[(int)uVar3] == null) goto LAB_026e7988;
					__this_00 = UnityEngine_Component.get_gameObject(pSVar2[(int)uVar3]);
					__this_01 = UnityEngine_Component.get_gameObject(this);
					if (__this_01 == null) goto LAB_026e7988;
					value = UnityEngine_GameObject.get_layer(__this_01);
					if (__this_00 == null) goto LAB_026e7988;
					UnityEngine_GameObject.set_layer(__this_00,value);
					uVar1 = (uint)pSVar2.Length;
					uVar3 = uVar3 + 1;
				} while ((int)uVar3 < (int)uVar1);
			}
			return;
		}
		LAB_026e7988:
		ThrowNullReferenceException();
	}

	private void FindMounts(GameObject gunPrefab, Gun gun, GameObject copy)
	{
		undefined8 *puVar1;
		bool bVar2;
		Wardraft_Weapons_Attachments_GunAttachments_o *__this_00;
		Wardraft_Weapons_Attachments_GunAttachments_Mount_o *pWVar3;
		UnityEngine_Transform_o *srcRoot;
		UnityEngine_Transform_o *copyRoot;
		long lVar4;
		undefined8 uVar5;
		byte id;
		UnityEngine_Transform_array *pUVar6;
		ulong uVar7;
		UnityEngine_Transform_o *pUVar8;
		Wardraft_Weapons_FireSelector_o *pWVar9;
		long lVar10;

		if (gunPrefab != null) {
			__this_00 =  UnityEngine_GameObject.GetComponent<object>(gunPrefab,  Method_UnityEngine_GameObject_GetComponent<GunAttachments>__);
			uVar7 = 0;
			lVar10 = 0x20;
			while (pUVar6 = this.mountCopies, pUVar6 != null) {
				if ((uint)pUVar6.Length <= uVar7) {
		LAB_026e7c68:
					ThrowIndexOutOfRangeException();
				}
				puVar1 = (undefined8 *)((long)pUVar6.m_Items + lVar10 + -0x20);
				*puVar1 = 0;
				func_0x026009b8(puVar1,0);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Object.op_Equality(__this_00,null);
				if (!bVar2) {
					if (lVar10 == 0x40) {
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar2 = UnityEngine_Object.op_Inequality(gun,null);
						pUVar8 = 0x0;
						if (bVar2) {
							if (gun == null) break;
							pWVar9 = gun.selector;
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar2 = UnityEngine_Object.op_Inequality(pWVar9,null);
							pUVar8 = 0x0;
							if (bVar2) {
								if (gun.selector == null) break;
								pUVar8 = gun.selector.lever;
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar2 = UnityEngine_Object.op_Inequality(pUVar8,null);
								pWVar9 = gun.selector;
								if (pWVar9 == null) break;
								if (bVar2) {
									pUVar8 = pWVar9.lever;
								}
								else {
									pUVar8 = UnityEngine_Component.get_transform(pWVar9);
								}
							}
						}
					}
					else {
						if (__this_00 == null) break;
						id = 6;
						if (lVar10 != 0x38) {
							id = 0;
						}
						if ((uVar7 & 0xff) == 0) {
							id = 1;
						}
						pWVar3 = Wardraft_Weapons_Attachments_GunAttachments.MountFor(__this_00,(byte)uVar7,id);
						if (pWVar3 == null) {
							pUVar8 = 0x0;
						}
						else {
							pUVar8 = pWVar3.point;
						}
					}
					pUVar6 = this.mountCopies;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar2 = UnityEngine_Object.op_Inequality(pUVar8,null);
					if (bVar2) {
						srcRoot = UnityEngine_GameObject.get_transform(gunPrefab);
						if (copy == null) break;
						copyRoot = UnityEngine_GameObject.get_transform(copy);
						if ((Wardraft_Weapons_Attachments_AttachmentVisuals_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(Wardraft_Weapons_Attachments_AttachmentVisuals_TypeInfo);
						}
						pUVar8 = Wardraft_Weapons_Attachments_AttachmentVisuals.Mirror(pUVar8,srcRoot,copyRoot);
						if (pUVar6 == null) break;
					}
					else {
						if (pUVar6 == null) break;
						pUVar8 = 0x0;
					}
					if ((uint)pUVar6.Length <= uVar7) goto LAB_026e7c68;
					puVar1 = (undefined8 *)((long)pUVar6.m_Items + lVar10 + -0x20);
					*puVar1 = pUVar8;
					func_0x026009b8(puVar1,pUVar8);
				}
				lVar10 = lVar10 + 8;
				uVar7 = uVar7 + 1;
				if (lVar10 == 0x48) {
					return;
				}
			}
		}
		ThrowNullReferenceException();
	}

	private void Refit()
	{
		int iVar1;
		uint uVar2;
		Il2CppObject *pIVar3;
		Il2CppObject *x;
		bool bVar4;
		System_Predicate_object__o *__this_00;
		Wardraft_Weapons_Attachments_AttachmentLibrary_o *__this_01;
		System_Collections_Generic_HashSet_object__o *__this_02;
		UnityEngine_Object_o *x_00;
		UnityEngine_Object_o *pUVar5;
		UnityEngine_Mesh_o *pUVar6;
		UnityEngine_Bounds_array *pUVar7;
		UnityEngine_Transform_o *__this_03;
		UnityEngine_Transform_o *parent;
		UnityEngine_Collider_o *__this_04;
		UnityEngine_Object_o *y;
		MethodInfo *method_00;
		System_Collections_Generic_List_Renderer__o *pSVar8;
		System_Collections_Generic_List_BoxCollider__o *pSVar9;
		ulong uVar10;
		System_Collections_Generic_Dictionary_Renderer__Mesh__o *__this_05;
		float *pfVar11;
		ulong uVar12;
		float fVar13;
		float fVar14;
		float fVar15;
		UnityEngine_Vector3_o UVar16;
		System_Collections_Generic_Dictionary_TKey__TValue__o *apSStack_138 [2];
		UnityEngine_Object_o *pUStack_128;
		System_Collections_Generic_Dictionary_Enumerator_TKey__TValue__o SStack_120;
		UnityEngine_Object_o *pUStack_f0;
		UnityEngine_Object_o *pUStack_e8;
		System_Collections_Generic_Dictionary_Enumerator_object__object__o SStack_e0;
		System_Collections_Generic_List_Enumerator_T__o SStack_b0;

		SStack_b0._list = 0x0;
		SStack_b0._index = 0;
		SStack_b0._version = 0;
		SStack_b0._current = 0x0;
		SStack_e0._getEnumeratorRetType = 0;
		SStack_e0._36_4_ = 0;
		pUStack_f0 = 0x0;
		pUStack_e8 = 0x0;
		SStack_e0._version = 0;
		SStack_e0._index = 0;
		SStack_e0._dictionary = 0x0;
		SStack_e0._current.value = 0x0;
		SStack_e0._current.key = 0x0;
		pSVar8 = this.renderers;
		if (pSVar8 != null) {
			iVar1 = pSVar8._size;
			pSVar8._size = 0;
			pSVar8._version = pSVar8._version + 1;
			if (0 < iVar1) {
				System_Array.Clear(pSVar8._items,0,iVar1);
			}
			if (this.built != null) {
				UnityEngine_GameObject.GetComponentsInChildren<object>(this.built,false,this.renderers,  Method_UnityEngine_GameObject_GetComponentsInChildren<Renderer>__);
				pSVar8 = this.renderers;
				__this_00 = func_0x02600c80(System_Predicate<Renderer>_TypeInfo);
				method_00 = 0x0;
				System_Predicate<object>.ctor(__this_00,this, (longlong)Method_Wardraft_CargoPlane_StationHologram_<Refit>b__82_0__, 0x0);
				if (pSVar8 != null) {
					System_Collections_Generic_List<object>.RemoveAll(pSVar8, __this_00,  Method_System_Collections_Generic_List<Renderer>_RemoveAll__);
					if (this.renderers != null) {
						System_Collections_Generic_List<object>.GetEnumerator(&SStack_120, this.renderers,  Method_System_Collections_Generic_List<Renderer>_GetEnumerator__);
						SStack_b0._index = SStack_120._version;
						SStack_b0._version = SStack_120._index;
						SStack_b0._list = SStack_120._dictionary;
						SStack_b0._current = SStack_120._current.key;
						while (bVar4 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_b0,  Method_System_Collections_Generic_List_Enumerator<Renderer>_MoveNext__), pIVar3 = SStack_b0._current, bVar4) {
							UnityEngine_Renderer.set_shadowCastingMode(SStack_b0._current,0);
							UnityEngine_Renderer.set_lightProbeUsage(pIVar3,0);
							UnityEngine_Renderer.set_reflectionProbeUsage(pIVar3,0);
						}
						System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_b0,  Method_System_Collections_Generic_List_Enumerator<Renderer>_Dispose__);
						pSVar9 = this.boxes;
						if (pSVar9 != null) {
							iVar1 = pSVar9._size;
							pSVar9._size = 0;
							pSVar9._version = pSVar9._version + 1;
							if (0 < iVar1) {
								method_00 = 0x0;
								System_Array.Clear(pSVar9._items,0,iVar1);
							}
							__this_01 = Wardraft_Weapons_Attachments_AttachmentLibrary.Get();
							pSVar8 = this.renderers;
							__this_02 =  func_0x02600c80(System_Collections_Generic_HashSet<Renderer>_TypeInfo);
							System_Collections_Generic_HashSet<object>.ctor(__this_02,pSVar8,  Method_System_Collections_Generic_HashSet<Renderer>__ctor__);
							if (this.holders != null) {
								System_Collections_Generic_Dictionary<object,_object>.GetEnumerator(&SStack_120, this.holders,  Method_System_Collections_Generic_Dictionary<Renderer,_GameObject>_GetEnumerator__);
								SStack_e0._version = SStack_120._version;
								SStack_e0._index = SStack_120._index;
								SStack_e0._dictionary = SStack_120._dictionary;
								SStack_e0._current.value = SStack_120._current.value;
								SStack_e0._current.key = SStack_120._current.key;
								SStack_e0._getEnumeratorRetType = SStack_120._getEnumeratorRetType;
								SStack_e0._36_4_ = SStack_120._36_4_;
		LAB_026e8520:
								bVar4 = System_Collections_Generic_Dictionary_Enumerator<object,_object>.MoveNext(&SStack_e0,  Method_System_Collections_Generic_Dictionary_Enumerator<Renderer,_GameObject>_MoveNext__);
								x = SStack_e0._current.value;
								pIVar3 = SStack_e0._current.key;
								if (bVar4) {
									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									bVar4 = UnityEngine_Object.op_Equality(pIVar3,null);
									if (!bVar4) goto code_r0x026e8558;
									goto LAB_026e8570;
								}
								System_Collections_Generic_Dictionary_Enumerator<object,_object>.Dispose(&SStack_e0,  Method_System_Collections_Generic_Dictionary_Enumerator<Renderer,_GameObject>_Dispose__);
								if (this.renderers != null) {
									System_Collections_Generic_List<object>.GetEnumerator(&SStack_120, this.renderers,  Method_System_Collections_Generic_List<Renderer>_GetEnumerator__);
									SStack_b0._index = SStack_120._version;
									SStack_b0._version = SStack_120._index;
									SStack_b0._list = SStack_120._dictionary;
									SStack_b0._current = SStack_120._current.key;
									do {
										do {
											do {
												bVar4 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_b0,  Method_System_Collections_Generic_List_Enumerator<Renderer>_MoveNext__);
												pIVar3 = SStack_b0._current;
												if (!bVar4) {
													System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_b0,  Method_System_Collections_Generic_List_Enumerator<Renderer>_Dispose__);
													Wardraft_CargoPlane_StationHologram.BoundsOf(&SStack_120,this,this.built,false, method_00);
													this.shownAlpha = -1.0;
													*(Il2CppObject **)&(this.fullBounds).m_Extents.y = SStack_120._current.key;
													*(undefined8 *)&(this.fullBounds).m_Center.z = SStack_120._8_8_;
													*(System_Collections_Generic_Dictionary_TKey__TValue__o **) &(this.fullBounds).m_Center = SStack_120._dictionary;
													this.fxDirty = true;
													return;
												}
												if (SStack_b0._current == null)
												{
													ThrowNullReferenceException();
												}
												x_00 =  UnityEngine_Component.GetComponent<object>(SStack_b0._current,  Method_UnityEngine_Component_GetComponent<MeshFilter>__);
												if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
												}
												bVar4 = UnityEngine_Object.op_Equality(x_00,null);
											} while (bVar4);
											pUVar5 =  UnityEngine_MeshFilter.get_sharedMesh(x_00);
											if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											bVar4 = UnityEngine_Object.op_Equality(pUVar5,null);
										} while (bVar4);
										bVar4 = System_Collections_Generic_Dictionary<object,_object>.TryGetValue( this.holders,pIVar3,(Il2CppObject **)&pUStack_e8,  Method_System_Collections_Generic_Dictionary<Renderer,_GameObject>_TryGetValue__);
										pUVar5 = pUStack_e8;
										if (bVar4) {
											if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											bVar4 = UnityEngine_Object.op_Equality(pUVar5,null);
											if (bVar4) goto LAB_026e86cc;
											method_00 = Method_System_Collections_Generic_Dictionary<Renderer,_Mesh>_TryGetValue__;
											bVar4 = System_Collections_Generic_Dictionary<object,_object>.TryGetValue( this.holderMesh,pIVar3,(Il2CppObject **)&pUStack_f0,  Method_System_Collections_Generic_Dictionary<Renderer,_Mesh>_TryGetValue__);
											pUVar5 = pUStack_f0;
											if (bVar4) {
												y =  UnityEngine_MeshFilter.get_sharedMesh(x_00);
												if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
												}
												bVar4 = UnityEngine_Object.op_Inequality(pUVar5,y);
												if (bVar4) goto LAB_026e86cc;
											}
										}
										else {
		LAB_026e86cc:
											pUVar5 = pUStack_e8;
											if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											bVar4 = UnityEngine_Object.op_Inequality(pUVar5,null);
											pUVar5 = pUStack_e8;
											if (bVar4) {
												if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
												}
												UnityEngine_Object.Destroy(pUVar5);
											}
											if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											bVar4 = UnityEngine_Object.op_Inequality(__this_01,null);
											if (bVar4) {
												pUVar6 = UnityEngine_MeshFilter.get_sharedMesh(x_00);
												pUVar7 = Wardraft_Weapons_Attachments_AttachmentLibrary.TouchBoxes(__this_01,pUVar6);
												if (pUVar7 == null) goto LAB_026e8760;
											}
											else {
		LAB_026e8760:
												pUVar7 =  func_0x02600adc(UnityEngine_Bounds___TypeInfo,1);
												pUVar6 = UnityEngine_MeshFilter.get_sharedMesh(x_00);
												UnityEngine_Mesh.get_bounds(apSStack_138,pUVar6);
												SStack_120._8_8_ = apSStack_138[1];
												SStack_120._dictionary = apSStack_138[0];
												SStack_120._current.key = pUStack_128;
												*(UnityEngine_Object_o **)&pUVar7[0].m_Extents.y = pUStack_128;
												*(System_Collections_Generic_Dictionary_TKey__TValue__o **) &pUVar7[0].m_Center.z = apSStack_138[1];
												*(System_Collections_Generic_Dictionary_TKey__TValue__o **) &pUVar7[0].m_Center = apSStack_138[0];
											}
											pUVar5 =  func_0x02600c80(UnityEngine_GameObject_TypeInfo);
											UnityEngine_GameObject.ctor(pUVar5,"__Touch");
											pUStack_e8 = pUVar5;
											UnityEngine_GameObject.set_layer(pUVar5,2);
											__this_03 = UnityEngine_GameObject.get_transform(pUStack_e8);
											parent = UnityEngine_Component.get_transform(pIVar3);
											UnityEngine_Transform.SetParent(__this_03,parent,false);
											if (0 < (int)pUVar7.Length) {
												uVar12 = 0;
												uVar10 = pUVar7.Length & 0xffffffff;
												pfVar11 = &pUVar7[0].m_Extents.z;
												do {
													UVar16 = *(pfVar11 + -5);
													fVar13 = ((pfVar11 + -2)).x;
													fVar14 = pfVar11[-1];
													fVar15 = *pfVar11;
													__this_04 =  UnityEngine_GameObject.AddComponent<object>(pUStack_e8,  Method_UnityEngine_GameObject_AddComponent<BoxCollider>__);
													UnityEngine_Collider.set_isTrigger(__this_04,true);
													UnityEngine_BoxCollider.set_center(__this_04,UVar16);
													UVar16.x = fVar13 + fVar13;
													UVar16.y = fVar14 + fVar14;
													UVar16.z = fVar15 + fVar15;
													UnityEngine_BoxCollider.set_size(__this_04,UVar16);
													uVar2 = (uint)pUVar7.Length;
													uVar10 = (ulong)uVar2;
													uVar12 = uVar12 + 1;
													pfVar11 = pfVar11 + 6;
												} while ((long)uVar12 < (long)(int)uVar2);
											}
											System_Collections_Generic_Dictionary<object,_object>.set_Item( this.holders,pIVar3,pUStack_e8,  Method_System_Collections_Generic_Dictionary<Renderer,_GameObject>_set_Item__);
											__this_05 = this.holderMesh;
											pUVar6 = UnityEngine_MeshFilter.get_sharedMesh(x_00);
											if (__this_05 == null)
											{
												ThrowNullReferenceException();
											}
											method_00 = Method_System_Collections_Generic_Dictionary<Renderer,_Mesh>_set_Item__;
											System_Collections_Generic_Dictionary<object,_object>.set_Item(__this_05, pIVar3,pUVar6,  Method_System_Collections_Generic_Dictionary<Renderer,_Mesh>_set_Item__);
										}
										bVar4 = UnityEngine_GameObject.get_activeSelf(pUStack_e8);
										if (!bVar4) {
											UnityEngine_GameObject.SetActive(pUStack_e8,true);
										}
										UnityEngine_GameObject.GetComponents<object>(pUStack_e8, this.scratchBoxes,  Method_UnityEngine_GameObject_GetComponents<BoxCollider>__);
										System_Collections_Generic_List<object>.AddRange(this.boxes, this.scratchBoxes,  Method_System_Collections_Generic_List<BoxCollider>_AddRange__);
									} while( true );
								}
							}
						}
					}
				}
			}
		}
		ThrowNullReferenceException();
		code_r0x026e8558:
		bVar4 = System_Collections_Generic_HashSet<object>.Contains(__this_02,pIVar3,  Method_System_Collections_Generic_HashSet<Renderer>_Contains__);
		if (!bVar4) {
		LAB_026e8570:
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar4 = UnityEngine_Object.op_Inequality(x,null);
			if (bVar4) {
				bVar4 = UnityEngine_GameObject.get_activeSelf(x);
				if (bVar4) {
					UnityEngine_GameObject.SetActive(x,false);
				}
			}
		}
		goto LAB_026e8520;
	}

	private bool IsGoing(Renderer r)
	{
		Il2CppObject *pIVar1;
		bool bVar2;
		bool bVar3;
		UnityEngine_Transform_o *__this_00;
		UnityEngine_Transform_o *parent;
		int iVar4;
		Il2CppClass *x;
		System_Collections_Generic_List_Enumerator_T__o SStack_78;
		System_Collections_Generic_List_Enumerator_T__o SStack_60;

		SStack_60._list = 0x0;
		SStack_60._index = 0;
		SStack_60._version = 0;
		SStack_60._current = 0x0;
		System_Collections_Generic_List<object>.GetEnumerator(&SStack_78,this.partFx,  Method_System_Collections_Generic_List<StationHologram_PartFx>_GetEnumerator__);
		SStack_60._index = SStack_78._index;
		SStack_60._version = SStack_78._version;
		SStack_60._list = SStack_78._list;
		SStack_60._current = SStack_78._current;
		do {
			do {
				do {
					bVar2 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_60,  Method_System_Collections_Generic_List_Enumerator<StationHologram_PartFx>_MoveNext__);
					pIVar1 = SStack_60._current;
					if (!bVar2) {
						iVar4 = 5;
						goto LAB_026e9730;
					}
				} while (*(char *)&SStack_60._current[1].monitor != '\0');
				x = SStack_60._current[1].klass;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar3 = UnityEngine_Object.op_Inequality(x,null);
			} while (!bVar3);
			__this_00 = UnityEngine_Component.get_transform(r);
			parent = UnityEngine_GameObject.get_transform(pIVar1[1].klass);
			bVar3 = UnityEngine_Transform.IsChildOf(__this_00,parent);
		} while (!bVar3);
		iVar4 = 4;
		LAB_026e9730:
		System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_60,  Method_System_Collections_Generic_List_Enumerator<StationHologram_PartFx>_Dispose__);
		return bVar2 && iVar4 == 4;
	}

	private void ClearBoxes()
	{
		int length;
		Il2CppObject *x;
		bool bVar1;
		System_Collections_Generic_List_BoxCollider__o *pSVar2;
		System_Collections_Generic_Dictionary_Enumerator_TKey__TValue__o SStack_88;
		System_Collections_Generic_Dictionary_Enumerator_object__object__o SStack_60;

		SStack_60._getEnumeratorRetType = 0;
		SStack_60._36_4_ = 0;
		SStack_60._version = 0;
		SStack_60._index = 0;
		SStack_60._dictionary = 0x0;
		SStack_60._current.value = 0x0;
		SStack_60._current.key = 0x0;
		if (this.holders != null) {
			System_Collections_Generic_Dictionary<object,_object>.GetEnumerator(&SStack_88,this.holders, Method_System_Collections_Generic_Dictionary<Renderer,_GameObject>_GetEnumerator__);
			SStack_60._version = SStack_88._version;
			SStack_60._index = SStack_88._index;
			SStack_60._dictionary = SStack_88._dictionary;
			SStack_60._current.value = SStack_88._current.value;
			SStack_60._current.key = SStack_88._current.key;
			SStack_60._getEnumeratorRetType = SStack_88._getEnumeratorRetType;
			SStack_60._36_4_ = SStack_88._36_4_;
			while (bVar1 = System_Collections_Generic_Dictionary_Enumerator<object,_object>.MoveNext(&SStack_60,  Method_System_Collections_Generic_Dictionary_Enumerator<Renderer,_GameObject>_MoveNext__), x = SStack_60._current.value, bVar1) {
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Inequality(x,null);
				if (bVar1) {
					bVar1 = UnityEngine_GameObject.get_activeSelf(x);
					if (bVar1) {
						UnityEngine_GameObject.SetActive(x,false);
					}
				}
			}
			System_Collections_Generic_Dictionary_Enumerator<object,_object>.Dispose(&SStack_60,  Method_System_Collections_Generic_Dictionary_Enumerator<Renderer,_GameObject>_Dispose__);
			pSVar2 = this.boxes;
			if (pSVar2 != null) {
				length = pSVar2._size;
				pSVar2._size = 0;
				pSVar2._version = pSVar2._version + 1;
				if (0 < length) {
					System_Array.Clear(pSVar2._items,0,length);
				}
				return;
			}
		}
		ThrowNullReferenceException();
	}

	private Bounds BoundsOf(GameObject copy, bool bareOnly)
	{
		bool bVar1;
		undefined8 uVar2;
		float fVar3;
		float fVar4;
		float fVar5;
		float fVar6;
		bool bVar7;
		System_Object_array *pSVar8;
		UnityEngine_Transform_o *pUVar9;
		UnityEngine_Transform_o *parent;
		UnityEngine_Object_o *x;
		UnityEngine_Mesh_o *__this_00;
		ulong uVar10;
		ulong uVar11;
		UnityEngine_Vector3_StaticFields *pUVar12;
		ulong uVar13;
		UnityEngine_GameObject_array *pUVar14;
		byte bVar15;
		int iVar16;
		UnityEngine_Component_o *__this_01;
		uint uVar17;
		UnityEngine_Object_o *pUVar18;
		float fVar20;
		undefined8 uVar21;
		float fVar23;
		float fVar25;
		float fVar26;
		float fVar27;
		float fVar28;
		float fVar29;
		float fVar30;
		float fVar31;
		float fVar32;
		UnityEngine_Vector3_o UVar33;
		UnityEngine_Matrix4x4_o UStack_1e0;
		UnityEngine_Matrix4x4_o UStack_1a0;
		UnityEngine_Matrix4x4_o UStack_160;
		UnityEngine_Matrix4x4_o UStack_120;
		UnityEngine_Matrix4x4_o UStack_e0;
		float fVar19;
		float fVar22;
		float fVar24;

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
		if ((copy != null) && (pSVar8 = UnityEngine_GameObject.GetComponentsInChildren<object>(copy,false,  Method_UnityEngine_GameObject_GetComponentsInChildren<Renderer>__), pSVar8 != null)) {
			if ((int)pSVar8.Length < 1) {
				fVar27 = 0.0;
				fVar28 = 0.0;
				fVar32 = 0.0;
				fVar31 = 0.0;
				fVar30 = 0.0;
				fVar29 = 0.0;
			}
			else {
				bVar1 = false;
				uVar13 = 0;
				uVar10 = pSVar8.Length & 0xffffffff;
				fVar29 = 0.0;
				fVar30 = 0.0;
				fVar31 = 0.0;
				fVar32 = 0.0;
				fVar28 = 0.0;
				fVar27 = 0.0;
				do {
					if (uVar10 <= uVar13) {
		LAB_026e8168:
						ThrowIndexOutOfRangeException();
					}
					__this_01 = pSVar8[uVar13];
					if (bareOnly) {
						pUVar14 = this.parts;
						if (pUVar14 == null) goto LAB_026e8164;
						if ((int)pUVar14.Length < 1) goto LAB_026e7e50;
						bVar15 = 0;
						uVar10 = 0;
						uVar11 = pUVar14.Length & 0xffffffff;
						do {
							if (uVar11 <= uVar10) goto LAB_026e8168;
							pUVar18 = pUVar14[uVar10];
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar7 = UnityEngine_Object.op_Inequality(pUVar18,null);
							if (bVar7) {
								if (((__this_01 == null) || (pUVar9 = UnityEngine_Component.get_transform(__this_01), pUVar18 == null)) || (parent = UnityEngine_GameObject.get_transform(pUVar18), pUVar9 == null)) goto LAB_026e8164;
								bVar7 = UnityEngine_Transform.IsChildOf(pUVar9,parent);
								bVar15 = bVar15 | bVar7;
							}
							uVar17 = (uint)pUVar14.Length;
							uVar11 = (ulong)uVar17;
							uVar10 = uVar10 + 1;
						} while ((long)uVar10 < (long)(int)uVar17);
						if (bVar15 == 0) goto LAB_026e7e50;
					}
					else {
		LAB_026e7e50:
						if (__this_01 == null) goto LAB_026e8164;
						pUVar18 =  UnityEngine_Component.GetComponent<object>(__this_01,  Method_UnityEngine_Component_GetComponent<MeshFilter>__);
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Object_TypeInfo);
						}
						bVar7 = UnityEngine_Object.op_Equality(pUVar18,null);
						if (!bVar7) {
							if (pUVar18 == null) goto LAB_026e8164;
							x =  UnityEngine_MeshFilter.get_sharedMesh(pUVar18);
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(UnityEngine_Object_TypeInfo);
							}
							bVar7 = UnityEngine_Object.op_Equality(x,null);
							if (!bVar7) {
								__this_00 = UnityEngine_MeshFilter.get_sharedMesh(pUVar18);
								if (__this_00 == null) goto LAB_026e8164;
								UnityEngine_Mesh.get_bounds(&UStack_120,__this_00);
								fVar6 = UStack_120.m11;
								fVar5 = UStack_120.m01;
								fVar4 = UStack_120.m30;
								fVar3 = UStack_120.m20;
								uVar2 = UStack_120._0_8_;
								pUVar9 = UnityEngine_GameObject.get_transform(copy);
								if (pUVar9 == null) goto LAB_026e8164;
								UnityEngine_Transform.get_worldToLocalMatrix(&UStack_160,pUVar9);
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
								pUVar9 = UnityEngine_Component.get_transform(__this_01);
								if (pUVar9 == null) goto LAB_026e8164;
								UnityEngine_Transform.get_localToWorldMatrix(&UStack_160,pUVar9);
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
								iVar16 = 0;
								uVar17 = 0;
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
									uVar10 = CONCAT44(uVar17,iVar16) & 0x200000002;
									uVar21 = NEON_scvtf(CONCAT44((int)(uVar10 >> 0x20) + -1,(int)uVar10 + -1),4);
									UVar33.x = (float)uVar2 + fVar4 * (float)uVar21;
									UVar33.z = fVar3 + fVar6 * (float)(int)((uVar17 >> 1 & 2) - 1);
									UVar33.y = SUB84(uVar2,4) + fVar5 * (float)((ulong)uVar21 >> 0x20);
									UVar33 = UnityEngine_Matrix4x4.MultiplyPoint3x4(&UStack_e0,UVar33);
									fVar24 = UVar33.z;
									fVar22 = UVar33.y;
									fVar19 = UVar33.x;
									if (bVar1) {
										fVar20 = fVar27 - fVar31;
										if (fVar19 <= fVar27 - fVar31) {
											fVar20 = fVar19;
										}
										fVar23 = fVar28 - fVar30;
										if (fVar22 <= fVar28 - fVar30) {
											fVar23 = fVar22;
										}
										fVar25 = fVar32 - fVar29;
										if (fVar24 <= fVar32 - fVar29) {
											fVar25 = fVar24;
										}
										fVar26 = fVar31 + fVar27;
										if (fVar31 + fVar27 <= fVar19) {
											fVar26 = fVar19;
										}
										fVar27 = fVar30 + fVar28;
										if (fVar30 + fVar28 <= fVar22) {
											fVar27 = fVar22;
										}
										fVar28 = fVar29 + fVar32;
										if (fVar29 + fVar32 <= fVar24) {
											fVar28 = fVar24;
										}
										fVar31 = (fVar26 - fVar20) * 0.5;
										fVar30 = (fVar27 - fVar23) * 0.5;
										fVar29 = (fVar28 - fVar25) * 0.5;
										fVar27 = fVar20 + fVar31;
										fVar28 = fVar23 + fVar30;
										fVar32 = fVar25 + fVar29;
									}
									else {
										pUVar12 = UnityEngine_Vector3_TypeInfo.static_fields;
										fVar31 = (pUVar12.zeroVector).x * 0.5;
										fVar30 = (pUVar12.zeroVector).y * 0.5;
										fVar29 = (pUVar12.zeroVector).z * 0.5;
										fVar27 = fVar19;
										fVar28 = fVar22;
										fVar32 = fVar24;
									}
									uVar17 = uVar17 + 1;
									iVar16 = iVar16 + 2;
									bVar1 = true;
								} while (uVar17 != 8);
							}
						}
					}
					uVar17 = (uint)pSVar8.Length;
					uVar10 = (ulong)uVar17;
					uVar13 = uVar13 + 1;
				} while ((long)uVar13 < (long)(int)uVar17);
			}
			(__return_storage_ptr__.m_Center).x = fVar27;
			(__return_storage_ptr__.m_Center).y = fVar28;
			(__return_storage_ptr__.m_Center).z = fVar32;
			(__return_storage_ptr__.m_Extents).x = fVar31;
			(__return_storage_ptr__.m_Extents).y = fVar30;
			(__return_storage_ptr__.m_Extents).z = fVar29;
			return;
		}
		LAB_026e8164:
		ThrowNullReferenceException();
	}

	private void StartFx(GameObject go, bool appearing)
	{
		uint uVar1;
		MethodInfo *pMVar2;
		bool bVar3;
		System_Object_array *pSVar4;
		System_Collections_Generic_List_object__o *__this_00;
		UnityEngine_GameObject_o *__this_01;
		UnityEngine_Renderer_array *pUVar5;
		UnityEngine_Transform_o *__this_02;
		Wardraft_CargoPlane_StationHologram_PartFx_o *__this_03;
		float fVar6;
		ulong uVar7;
		System_Object_array *pSVar8;
		Wardraft_CargoPlane_StationHologram_PartFx_array *pWVar9;
		uint uVar10;
		System_Collections_Generic_List_StationHologram_PartFx__o *__this_04;
		UnityEngine_Object_o *x;
		ulong uVar11;
		float fVar12;
		UnityEngine_Vector3_o UVar13;
		UnityEngine_Bounds_o UStack_88;

		if ((go != null) && (pSVar4 = UnityEngine_GameObject.GetComponentsInChildren<object>(go,false, Method_UnityEngine_GameObject_GetComponentsInChildren<Renderer>__), pSVar4 != null)) {
			__this_00 =  func_0x02600c80(System_Collections_Generic_List<Renderer>_TypeInfo);
			System_Collections_Generic_List<object>.ctor(__this_00,(int)pSVar4.Length, Method_System_Collections_Generic_List<Renderer>__ctor__);
			if (0 < (int)pSVar4.Length) {
				uVar11 = 0;
				uVar7 = pSVar4.Length & 0xffffffff;
				do {
					if (uVar7 <= uVar11) goto LAB_026e95e0;
					x = pSVar4[uVar11];
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar3 = UnityEngine_Object.op_Inequality(x,null);
					if (bVar3) {
						if (x == null) goto LAB_026e95dc;
						bVar3 = UnityEngine_Renderer.get_enabled(x);
						if (bVar3) {
							__this_01 = UnityEngine_Component.get_gameObject(x);
							if (__this_01 == null) goto LAB_026e95dc;
							bVar3 = UnityEngine_GameObject.get_activeInHierarchy(__this_01);
							pMVar2 = Method_System_Collections_Generic_List<Renderer>_Add__;
							if (bVar3) {
								if (__this_00 == null) goto LAB_026e95dc;
								pSVar8 = __this_00._items;
								__this_00._version = __this_00._version + 1;
								if (pSVar8 == null) goto LAB_026e95dc;
								uVar1 = __this_00._size;
								if (uVar1 < (uint)pSVar8.Length) {
									__this_00._size = uVar1 + 1;
									pSVar8[(int)uVar1] = x;
									func_0x026009b8(pSVar8.m_Items + (int)uVar1,x);
								}
								else {
									System_Collections_Generic_List<object>.AddWithResize(__this_00,x, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
								}
							}
						}
					}
					uVar1 = (uint)pSVar4.Length;
					uVar7 = (ulong)uVar1;
					uVar11 = uVar11 + 1;
				} while ((long)uVar11 < (long)(int)uVar1);
			}
			if ((__this_00 != null) && (pUVar5 =  System_Collections_Generic_List<object>.ToArray(__this_00,  Method_System_Collections_Generic_List<Renderer>_ToArray__), pUVar5 != null)) {
				uVar1 = (uint)pUVar5.Length;
				if ((int)uVar1 < 1) {
					fVar6 = -3.4028235e+38;
					fVar12 = 3.4028235e+38;
				}
				else {
					uVar10 = 0;
					fVar12 = 3.4028235e+38;
					fVar6 = -3.4028235e+38;
					do {
						if (uVar1 <= uVar10) {
		LAB_026e95e0:
							ThrowIndexOutOfRangeException();
						}
						if (pUVar5[(int)uVar10] == null) goto LAB_026e95dc;
						UnityEngine_Renderer.get_bounds(&UStack_88,pUVar5[(int)uVar10]);
						uVar1 = (uint)pUVar5.Length;
						uVar10 = uVar10 + 1;
						if (UStack_88.m_Center.y - UStack_88.m_Extents.y <= fVar12) {
							fVar12 = UStack_88.m_Center.y - UStack_88.m_Extents.y;
						}
						if (fVar6 <= UStack_88.m_Center.y + UStack_88.m_Extents.y) {
							fVar6 = UStack_88.m_Center.y + UStack_88.m_Extents.y;
						}
					} while ((int)uVar10 < (int)uVar1);
				}
				if (fVar6 < fVar12) {
					__this_02 = UnityEngine_GameObject.get_transform(go);
					if (__this_02 == null) goto LAB_026e95dc;
					UVar13 = UnityEngine_Transform.get_position(__this_02);
					fVar12 = UVar13.y;
					fVar6 = fVar12;
				}
				__this_04 = this.partFx;
				__this_03 =  func_0x02600c80(Wardraft_CargoPlane_StationHologram_PartFx_TypeInfo);
				System_Object.ctor(__this_03);
				if (__this_03 != null) {
					__this_03.go = go;
					func_0x026009b8(&__this_03.go,go);
					__this_03.rs = pUVar5;
					__this_03.appearing = appearing;
					__this_03.t = 0.0;
					__this_03.y0 = fVar12 + -0.01;
					__this_03.y1 = fVar6 + 0.01;
					func_0x026009b8(&__this_03.rs,pUVar5);
					pMVar2 = Method_System_Collections_Generic_List<StationHologram_PartFx>_Add__;
					if (__this_04 != null) {
						pWVar9 = __this_04._items;
						__this_04._version = __this_04._version + 1;
						if (pWVar9 != null) {
							uVar1 = __this_04._size;
							if (uVar1 < (uint)pWVar9.Length) {
								__this_04._size = uVar1 + 1;
								pWVar9[(int)uVar1] = __this_03;
								func_0x026009b8(pWVar9.m_Items + (int)uVar1,__this_03);
							}
							else {
								System_Collections_Generic_List<object>.AddWithResize(__this_04, __this_03, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
							}
							this.fxDirty = true;
							return;
						}
					}
				}
			}
		}
		LAB_026e95dc:
		ThrowNullReferenceException();
	}

	private void TickPartFx(float dt)
	{
		bool bVar1;
		System_Collections_Generic_List_StationHologram_PartFx__o *__this_00;
		Il2CppObject *pIVar2;
		MethodInfo *method_00;
		float fVar3;
		ulong uVar4;
		int index;
		Il2CppClass *x;
		UnityEngine_Object_o *pUVar5;
		UnityEngine_MaterialPropertyBlock_o *__this_01;
		void *pvVar6;
		ulong uVar7;
		float fVar8;
		UnityEngine_Bounds_o UStack_b8;

		__this_00 = this.partFx;
		if (__this_00 != null) {
			if (__this_00._size != 0) {
				index = __this_00._size + -1;
				if (-1 < index) {
					do {
						pIVar2 = System_Collections_Generic_List<object>.get_Item(__this_00,index,  Method_System_Collections_Generic_List<StationHologram_PartFx>_get_Item__);
						if (pIVar2 == null) break;
						fVar8 = this.partSeconds;
						if (this.partSeconds <= 0.05) {
							fVar8 = 0.05;
						}
						fVar8 = *(float *)((long)&pIVar2[1].monitor + 4) + dt / fVar8;
						if (1.0 < fVar8) {
							fVar8 = 1.0;
						}
						*(float *)((long)&pIVar2[1].monitor + 4) = fVar8;
						x = pIVar2[1].klass;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar1 = UnityEngine_Object.op_Equality(x,null);
						if (bVar1) {
							if (this.partFx == null) break;
							System_Collections_Generic_List<object>.RemoveAt(this.partFx,index,  Method_System_Collections_Generic_List<StationHologram_PartFx>_RemoveAt__);
						}
						else {
							pvVar6 = pIVar2[2].monitor;
							if (pvVar6 == (void *)0x0) break;
							if ((int)*(ulong *)((long)pvVar6 + 0x18) < 1) {
								fVar3 = -3.4028235e+38;
								fVar8 = 3.4028235e+38;
							}
							else {
								uVar7 = 0;
								uVar4 = *(ulong *)((long)pvVar6 + 0x18) & 0xffffffff;
								fVar8 = 3.4028235e+38;
								fVar3 = -3.4028235e+38;
								do {
									if (uVar4 <= uVar7) goto LAB_026e9b68;
									pUVar5 = *(UnityEngine_Object_o **)((long)pvVar6 + uVar7 * 8 + 0x20);
									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									bVar1 = UnityEngine_Object.op_Inequality(pUVar5,null);
									if (bVar1) {
										if (pUVar5 == null) goto LAB_026e9b2c;
										UnityEngine_Renderer.get_bounds(&UStack_b8,pUVar5);
										if (UStack_b8.m_Center.y - UStack_b8.m_Extents.y <= fVar8) {
											fVar8 = UStack_b8.m_Center.y - UStack_b8.m_Extents.y;
										}
										if (fVar3 <= UStack_b8.m_Center.y + UStack_b8.m_Extents.y) {
											fVar3 = UStack_b8.m_Center.y + UStack_b8.m_Extents.y;
										}
									}
									uVar4 = (ulong)*(uint *)((long)pvVar6 + 0x18);
									uVar7 = uVar7 + 1;
								} while ((long)uVar7 < (long)(int)*(uint *)((long)pvVar6 + 0x18));
							}
							if (fVar8 <= fVar3) {
								*(float *)&pIVar2[2].klass = fVar8 + -0.01;
								*(float *)((long)&pIVar2[2].klass + 4) = fVar3 + 0.01;
							}
							if (1.0 <= *(float *)((long)&pIVar2[1].monitor + 4)) {
								if (this.partFx == null) break;
								method_00 = Method_System_Collections_Generic_List<StationHologram_PartFx>_RemoveAt__;
								System_Collections_Generic_List<object>.RemoveAt(this.partFx,index,  Method_System_Collections_Generic_List<StationHologram_PartFx>_RemoveAt__);
								if (*(char *)&pIVar2[1].monitor == '\0') {
									Wardraft_CargoPlane_StationHologram.ReleasePart(this,pIVar2[1].klass,method_00);
								}
								else {
									pvVar6 = pIVar2[2].monitor;
									if (pvVar6 == (void *)0x0) break;
									if (0 < (int)*(ulong *)((long)pvVar6 + 0x18)) {
										uVar7 = 0;
										uVar4 = *(ulong *)((long)pvVar6 + 0x18) & 0xffffffff;
										do {
											if (uVar4 <= uVar7) {
		LAB_026e9b68:
												ThrowIndexOutOfRangeException();
											}
											pUVar5 = *(UnityEngine_Object_o **)((long)pvVar6 + uVar7 * 8 + 0x20);
											if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											bVar1 = UnityEngine_Object.op_Inequality(pUVar5,null);
											if (bVar1) {
												if (pUVar5 == null) goto LAB_026e9b2c;
												UnityEngine_Renderer.GetPropertyBlock(pUVar5,this.mpb);
												__this_01 = this.mpb;
												if ((Wardraft_CargoPlane_StationHologram_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
												}
												if (__this_01 == null) goto LAB_026e9b2c;
												UnityEngine_MaterialPropertyBlock.SetVector(__this_01, Wardraft_CargoPlane_StationHologram. LocalId,(UnityEngine_Vector4_o)(ZEXT816(0x3f800000) << 0x40));
												UnityEngine_Renderer.SetPropertyBlock(pUVar5,this.mpb);
											}
											uVar4 = (ulong)*(uint *)((long)pvVar6 + 0x18);
											uVar7 = uVar7 + 1;
										} while ((long)uVar7 < (long)(int)*(uint *)((long)pvVar6 + 0x18));
									}
								}
							}
						}
						index = index + -1;
						if (index < 0) goto LAB_026e9b30;
						__this_00 = this.partFx;
					} while (__this_00 != null);
					goto LAB_026e9b2c;
				}
		LAB_026e9b30:
				this.fxDirty = true;
			}
			return;
		}
		LAB_026e9b2c:
		ThrowNullReferenceException();
	}

	private void FinishPartFx()
	{
		int length;
		Il2CppObject *pIVar1;
		bool bVar2;
		MethodInfo *method_00;
		System_Collections_Generic_List_StationHologram_PartFx__o *pSVar3;
		Il2CppClass *x;
		System_Collections_Generic_List_Enumerator_T__o SStack_78;
		System_Collections_Generic_List_Enumerator_T__o SStack_60;

		SStack_60._list = 0x0;
		SStack_60._index = 0;
		SStack_60._version = 0;
		SStack_60._current = 0x0;
		if (this.partFx != null) {
			System_Collections_Generic_List<object>.GetEnumerator(&SStack_78,this.partFx,  Method_System_Collections_Generic_List<StationHologram_PartFx>_GetEnumerator__);
			SStack_60._index = SStack_78._index;
			SStack_60._version = SStack_78._version;
			SStack_60._list = SStack_78._list;
			SStack_60._current = SStack_78._current;
			while( true ) {
				bVar2 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_60,  Method_System_Collections_Generic_List_Enumerator<StationHologram_PartFx>_MoveNext__);
				pIVar1 = SStack_60._current;
				if (!bVar2) break;
				x = SStack_60._current[1].klass;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				method_00 = 0x0;
				bVar2 = UnityEngine_Object.op_Equality(x,null);
				if ((!bVar2) && (*(char *)&pIVar1[1].monitor == '\0')) {
					Wardraft_CargoPlane_StationHologram.ReleasePart(this,pIVar1[1].klass,method_00);
				}
			}
			System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_60,  Method_System_Collections_Generic_List_Enumerator<StationHologram_PartFx>_Dispose__);
			pSVar3 = this.partFx;
			if (pSVar3 != null) {
				length = pSVar3._size;
				pSVar3._size = 0;
				pSVar3._version = pSVar3._version + 1;
				if (0 < length) {
					System_Array.Clear(pSVar3._items,0,length);
				}
				this.fxDirty = true;
				return;
			}
		}
		ThrowNullReferenceException();
	}

	public int get_PartFxRunning()
	{
		undefined1 auVar1 [16];

		auVar1._8_8_ = method;
		auVar1._0_8_ = this;
		if (this.partFx != null) {
			return this.partFx._size;
		}
		ThrowNullReferenceException(auVar1._0_8_,auVar1._8_8_);
	}

	public void BuildIn()
	{
		int iVar1;
		UnityEngine_Transform_o *__this_00;
		MethodInfo *extraout_x1;
		float fVar2;
		float fVar3;
		UnityEngine_Vector3_o UVar4;
		UnityEngine_Vector3_o UVar5;

		this.build = 0.0;
		UVar4 = Wardraft_CargoPlane_StationHologram.get_HalfSize(this,method);
		if ((Wardraft_CargoPlane_StationHologram_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UVar4.x,UVar4.y,UVar4.z);
		}
		UnityEngine_Shader.SetGlobalFloat(Wardraft_CargoPlane_StationHologram.BuildId,0.0);
		iVar1 = Wardraft_CargoPlane_StationHologram.ScanYId;
		__this_00 = UnityEngine_Component.get_transform(this);
		if (__this_00 != null) {
			UVar5 = UnityEngine_Transform.get_position(__this_00);
			fVar3 = UVar5.y - (UVar4.y + 0.02);
			fVar2 = fVar3 + -0.05;
			if (pcRam0000000005e1a388 == (code *)0x0) {
				pcRam0000000005e1a388 = (code *)func_0x026009d0(fVar2,fVar3,UVar5.z,&UNK_0117ccb3 /* constant table: int[] {1953066581, 1735279993, 778399337, 1684105299} */);
			}
			(*pcRam0000000005e1a388)(fVar2,iVar1);
			return;
		}
		ThrowNullReferenceException();
	}

	public float get_BuildProgress()
	{
		return this.build;
	}

	public Vector3 get_HalfSize()
	{
		bool bVar1;
		UnityEngine_Transform_o *__this_00;
		MethodInfo *extraout_x1;
		UnityEngine_Vector3_StaticFields *pUVar2;
		UnityEngine_Object_o *x;
		float fVar3;
		float fVar4;
		float fVar5;
		UnityEngine_Vector3_o UVar6;

		x = this.built;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar1) {
			if (this.built != null) {
				fVar3 = (this.fullBounds).m_Extents.x;
				fVar4 = (this.fullBounds).m_Extents.y;
				fVar5 = (this.fullBounds).m_Extents.z;
				__this_00 = UnityEngine_GameObject.get_transform(this.built);
				if (__this_00 != null) {
					UVar6 = UnityEngine_Transform.get_localScale(__this_00);
					fVar3 = fVar3 * UVar6.x;
					fVar4 = fVar4 * UVar6.y;
					fVar5 = fVar5 * UVar6.z;
					goto LAB_026e9c84;
				}
			}
			ThrowNullReferenceException();
		}
		pUVar2 = UnityEngine_Vector3_TypeInfo.static_fields;
		fVar3 = (pUVar2.zeroVector).x;
		fVar4 = (pUVar2.zeroVector).y;
		fVar5 = (pUVar2.zeroVector).z;
		LAB_026e9c84:
		UVar6.y = fVar4;
		UVar6.x = fVar3;
		UVar6.z = fVar5;
		return UVar6;
	}

	public float get_Scale()
	{
		bool bVar1;
		UnityEngine_Transform_o *__this_00;
		MethodInfo *extraout_x1;
		UnityEngine_Object_o *x;
		float fVar2;
		UnityEngine_Vector3_o UVar3;

		x = this.built;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		fVar2 = 1.0;
		if (bVar1) {
			UVar3 = UnityEngine_Transform.get_localScale(__this_00);
			fVar2 = UVar3.x;
		}
		return fVar2;
	}

	[CompilerGenerated]
	public float get_Dissolve()
	{
		return this._Dissolve_k__BackingField;
	}

	[CompilerGenerated]
	private void set_Dissolve(float value)
	{
		this._Dissolve_k__BackingField = value;
		return;
	}

	public void SetDissolve(float k)
	{
		uint uVar1;
		Il2CppObject *pIVar2;
		bool bVar3;
		bool bVar4;
		System_Object_array *pSVar5;
		UnityEngine_Transform_o *__this_00;
		UnityEngine_Transform_o *parent;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		ulong uVar6;
		UnityEngine_Object_o *pUVar7;
		Il2CppClass *x;
		UnityEngine_MaterialPropertyBlock_o *pUVar8;
		ulong uVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		undefined4 uVar13;
		float fVar14;
		float fVar15;
		undefined4 uVar16;
		UnityEngine_Vector4_o value;
		System_Collections_Generic_List_Enumerator_T__o SStack_d8;
		System_Collections_Generic_List_Enumerator_T__o SStack_c0;

		if (k < 0.0) {
			k = 0.0;
		}
		if (0.0001 <= ABS(k - this._Dissolve_k__BackingField)) {
			this._Dissolve_k__BackingField = k;
			this.fxDirty = true;
			pUVar7 = this.built;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
			}
			bVar3 = UnityEngine_Object.op_Inequality(pUVar7,null);
			if ((bVar3) && (bVar3 = Wardraft_CargoPlane_StationHologram.get_Visible(this,method_00), bVar3)) {
				SStack_c0._list = 0x0;
				SStack_c0._index = 0;
				SStack_c0._version = 0;
				SStack_c0._current = 0x0;
				if (this.mpb == null) {
					return;
				}
				if (this.fxDirty == false) {
					fVar10 = this.alpha;
					if (this.shownAlpha == fVar10) {
						return;
					}
				}
				else {
					fVar10 = this.alpha;
				}
				this.fxDirty = false;
				this.shownAlpha = fVar10;
				if (this.built != null) {
					pSVar5 = UnityEngine_GameObject.GetComponentsInChildren<object>(this.built,false,  Method_UnityEngine_GameObject_GetComponentsInChildren<Renderer>__);
					fVar10 = this._Dissolve_k__BackingField;
					fVar14 = 1.0;
					if (0.0 < fVar10) {
						fVar12 = (fVar10 + -0.65) / 0.35;
						fVar14 = fVar12;
						if (1.0 < fVar12) {
							fVar14 = 1.0;
						}
						if (fVar12 < 0.0) {
							fVar14 = 0.0;
						}
						if (fVar14 <= 0.0) {
							fVar14 = 0.0;
						}
						fVar14 = fVar14 * fVar14 * 3.0 - fVar14 * fVar14 * (fVar14 + fVar14);
						fVar14 = 1.0 - (fVar14 + (1.0 - fVar14) * 0.0);
					}
					if (pSVar5 != null) {
						if ((int)pSVar5.Length < 1) {
							return;
						}
						uVar13 = 0xbf800000;
						uVar9 = 0;
						uVar6 = pSVar5.Length & 0xffffffff;
						fVar12 = fVar10 * 0.92;
						if (fVar10 <= 0.0) {
							uVar13 = 0;
							fVar12 = 1.0;
						}
						do {
							pUVar7 = pSVar5[uVar9];
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar3 = UnityEngine_Object.op_Equality(pUVar7,null);
							if (!bVar3) {
								if (this.partFx == null) break;
								System_Collections_Generic_List<object>.GetEnumerator(&SStack_d8,this.partFx,  Method_System_Collections_Generic_List<StationHologram_PartFx>_GetEnumerator__);
								bVar3 = false;
								fVar15 = 0.0;
								SStack_c0._index = SStack_d8._index;
								SStack_c0._version = SStack_d8._version;
								SStack_c0._list = SStack_d8._list;
								SStack_c0._current = SStack_d8._current;
								uVar16 = uVar13;
								fVar10 = fVar12;
								while (bVar4 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_c0,  Method_System_Collections_Generic_List_Enumerator<StationHologram_PartFx>_MoveNext__), pIVar2 = SStack_c0._current, bVar4) {
									x = SStack_c0._current[1].klass;
									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									bVar4 = UnityEngine_Object.op_Inequality(x,null);
									if (bVar4) {
										__this_00 = UnityEngine_Component.get_transform(pUVar7);
										parent = UnityEngine_GameObject.get_transform(pIVar2[1].klass);
										bVar4 = UnityEngine_Transform.IsChildOf(__this_00,parent);
										if (bVar4) {
											fVar10 = *(float *)((long)&pIVar2[1].monitor + 4);
											fVar15 = 0.0;
											fVar11 = fVar10;
											if (1.0 < fVar10) {
												fVar11 = 1.0;
											}
											if (fVar10 < 0.0) {
												fVar11 = fVar15;
											}
											if (*(char *)&pIVar2[1].monitor == '\0') {
												uVar16 = 0xbf800000;
											}
											else {
												fVar11 = fVar11 * fVar11 * 3.0 - fVar11 * fVar11 * (fVar11 + fVar11);
												uVar16 = 0x3f800000;
												fVar11 = fVar11 + (1.0 - fVar11) * 0.0;
												fVar15 = fVar11;
												if (1.0 < fVar11) {
													fVar15 = 1.0;
												}
												if (fVar11 < 0.0) {
													fVar15 = 0.0;
												}
												fVar15 = *(float *)&pIVar2[2].klass + fVar15 * (*(float *)((long)&pIVar2[2].klass + 4) - *(float *)&pIVar2[2].klass);
											}
											bVar3 = *(char *)&pIVar2[1].monitor != '\0';
										}
									}
								}
								System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_c0,  Method_System_Collections_Generic_List_Enumerator<StationHologram_PartFx>_Dispose__);
								if (this.mpb == null) break;
								UnityEngine_MaterialPropertyBlock.Clear(this.mpb);
								pUVar8 = this.mpb;
								if ((Wardraft_CargoPlane_StationHologram_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								fVar11 = 0.0;
								if ((bVar3) && (fVar11 = this.flash, fVar11 <= 0.5)) {
									fVar11 = 0.5;
								}
								if (pUVar8 == null) break;
								UnityEngine_MaterialPropertyBlock.SetFloat(pUVar8,Wardraft_CargoPlane_StationHologram.FlashId,fVar11);
								pUVar8 = this.mpb;
								if ((Wardraft_CargoPlane_StationHologram_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								if (pUVar8 == null) break;
								UnityEngine_MaterialPropertyBlock.SetFloat(pUVar8,Wardraft_CargoPlane_StationHologram.AlphaId,fVar14 * this.alpha);
								if ((this.mpb == null) || (value.y = (float)uVar16, value.x = fVar15, value.z = fVar10, value.w = 0.0, UnityEngine_MaterialPropertyBlock.SetVector(this.mpb, Wardraft_CargoPlane_StationHologram.LocalId, value), pUVar7 == null)) break;
								UnityEngine_Renderer.SetPropertyBlock(pUVar7,this.mpb);
							}
							uVar1 = (uint)pSVar5.Length;
							uVar6 = (ulong)uVar1;
							uVar9 = uVar9 + 1;
							if ((long)(int)uVar1 <= (long)uVar9) {
								return;
							}
						} while( true );
					}
				}
				ThrowNullReferenceException();
			}
		}
		return;
	}

	public void SetVisible(bool on)
	{
		int iVar1;
		Il2CppObject *pIVar2;
		bool bVar3;
		UnityEngine_Transform_o *pUVar4;
		UnityEngine_GameObject_o *pUVar5;
		MethodInfo *method_00;
		MethodInfo *method_01;
		System_Collections_Generic_List_StationHologram_PartFx__o *pSVar6;
		Il2CppClass *x;
		float value;
		float fVar7;
		UnityEngine_Vector3_o UVar8;
		UnityEngine_Vector3_o UVar9;
		System_Collections_Generic_List_Enumerator_T__o SStack_78;
		System_Collections_Generic_List_Enumerator_T__o aSStack_60 [2];

		if (on) {
			value = this.build;
			fVar7 = 1.0;
			if (value < 1.0) {
				if ((Wardraft_CargoPlane_StationHologram_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					value = this.build;
				}
				UnityEngine_Shader.SetGlobalFloat(Wardraft_CargoPlane_StationHologram.BuildId,value);
				fVar7 = 1.0;
				if (this.build <= 0.0) {
					if ((Wardraft_CargoPlane_StationHologram_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					iVar1 = Wardraft_CargoPlane_StationHologram.ScanYId;
					pUVar4 = UnityEngine_Component.get_transform(this);
					if (pUVar4 == null) goto LAB_026dce20;
					UVar8 = UnityEngine_Transform.get_position(pUVar4);
					UVar9 = Wardraft_CargoPlane_StationHologram.get_HalfSize(this,method_00);
					UnityEngine_Shader.SetGlobalFloat(iVar1,(UVar8.y - UVar9.y) + -0.07);
				}
			}
		}
		else {
			fVar7 = 0.0;
			if (this == null) goto LAB_026dce20;
		}
		this.alpha = fVar7;
		pUVar4 = this.pivot;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Inequality(pUVar4,null);
		if (bVar3) {
			if ((this.pivot == null) || (pUVar5 = UnityEngine_Component.get_gameObject(this.pivot), pUVar5 == null)) {
		LAB_026dce20:
				ThrowNullReferenceException();
			}
			bVar3 = UnityEngine_GameObject.get_activeSelf(pUVar5);
			if (bVar3 != on) {
				if ((this.pivot == null) || (pUVar5 = UnityEngine_Component.get_gameObject(this.pivot), pUVar5 == null)) goto LAB_026dce20;
				UnityEngine_GameObject.SetActive(pUVar5,on);
			}
		}
		if (on) {
			return;
		}
		this.spin = 0.0;
		this.touching = false;
		aSStack_60[0]._list = 0x0;
		aSStack_60[0]._index = 0;
		aSStack_60[0]._version = 0;
		aSStack_60[0]._current = 0x0;
		if (this.partFx != null) {
			System_Collections_Generic_List<object>.GetEnumerator(&SStack_78,this.partFx,  Method_System_Collections_Generic_List<StationHologram_PartFx>_GetEnumerator__);
			aSStack_60[0]._index = SStack_78._index;
			aSStack_60[0]._version = SStack_78._version;
			aSStack_60[0]._list = SStack_78._list;
			aSStack_60[0]._current = SStack_78._current;
			while (bVar3 = System_Collections_Generic_List_Enumerator<object>.MoveNext(aSStack_60,  Method_System_Collections_Generic_List_Enumerator<StationHologram_PartFx>_MoveNext__), pIVar2 = aSStack_60[0]._current, bVar3) {
				x = aSStack_60[0]._current[1].klass;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				method_01 = 0x0;
				bVar3 = UnityEngine_Object.op_Equality(x,null);
				if ((!bVar3) && (*(char *)&pIVar2[1].monitor == '\0')) {
					Wardraft_CargoPlane_StationHologram.ReleasePart(this,pIVar2[1].klass,method_01);
				}
			}
			System_Collections_Generic_List_Enumerator<object>.Dispose(aSStack_60,  Method_System_Collections_Generic_List_Enumerator<StationHologram_PartFx>_Dispose__);
			pSVar6 = this.partFx;
			if (pSVar6 != null) {
				iVar1 = pSVar6._size;
				pSVar6._size = 0;
				pSVar6._version = pSVar6._version + 1;
				if (0 < iVar1) {
					System_Array.Clear(pSVar6._items,0,iVar1);
				}
				this.fxDirty = true;
				return;
			}
		}
		ThrowNullReferenceException();
	}

	public bool get_Visible()
	{
		bool bVar1;
		undefined1 uVar2;
		UnityEngine_GameObject_o *pUVar3;
		MethodInfo *extraout_x1;
		UnityEngine_Transform_o *x;

		x = this.pivot;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar1) {
			if ((this.pivot != null) && (pUVar3 = UnityEngine_Component.get_gameObject(this.pivot), pUVar3 != null)) {
				if (pcRam0000000005e1ae10 == (code *)0x0) {
					pcRam0000000005e1ae10 = (code *)func_0x026009d0(&UNK_011614ed /* constant table: int[] {1953066581, 1735279993, 778399337, 1701667143} */);
				}
				uVar2 = (*pcRam0000000005e1ae10)(pUVar3);
				return (bool)uVar2;
			}
			ThrowNullReferenceException();
		}
		return false;
	}

	public bool Anchor(AttachmentSlot slot, out Vector3 world)
	{
		bool bVar1;
		UnityEngine_GameObject_array *pUVar2;
		UnityEngine_Transform_array *pUVar3;
		UnityEngine_Object_o *pUVar4;
		UnityEngine_Transform_o *pUVar5;
		UnityEngine_Vector3_o UVar6;
		UnityEngine_Bounds_o UStack_58;

		pUVar2 = this.parts;
		if (pUVar2 == null) goto LAB_026e9eec;
		if ((uint)pUVar2.Length <= (uint)slot) goto LAB_026e9ef0;
		pUVar4 = pUVar2[slot];
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pUVar4,null);
		if (bVar1) {
			if (pUVar4 == null) goto LAB_026e9eec;
			pUVar4 =  UnityEngine_GameObject.GetComponentInChildren<object>(pUVar4,  Method_UnityEngine_GameObject_GetComponentInChildren<Renderer>__);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar1 = UnityEngine_Object.op_Inequality(pUVar4,null);
			if (!bVar1) goto LAB_026e9e40;
			if (pUVar4 == null) goto LAB_026e9eec;
			UnityEngine_Renderer.get_bounds(&UStack_58,pUVar4);
		}
		else {
		LAB_026e9e40:
			pUVar3 = this.mountCopies;
			if (pUVar3 == null) goto LAB_026e9eec;
			if ((uint)pUVar3.Length <= (uint)slot) {
		LAB_026e9ef0:
				ThrowIndexOutOfRangeException();
			}
			pUVar5 = pUVar3[slot];
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(pUVar5,null);
			if (!bVar1) {
				pUVar5 = UnityEngine_Component.get_transform(this);
				if (pUVar5 == null) goto LAB_026e9eec;
				UVar6 = UnityEngine_Transform.get_position(pUVar5);
				UStack_58.m_Center.z = UVar6.z;
				UStack_58.m_Center.y = UVar6.y;
				UStack_58.m_Center.x = UVar6.x;
				bVar1 = false;
				goto LAB_026e9ecc;
			}
			pUVar3 = this.mountCopies;
			if (pUVar3 == null) {
		LAB_026e9eec:
				ThrowNullReferenceException();
			}
			if ((uint)pUVar3.Length <= (uint)slot) goto LAB_026e9ef0;
			if (pUVar3[slot] == null) goto LAB_026e9eec;
			UVar6 = UnityEngine_Transform.get_position(pUVar3[slot]);
			UStack_58.m_Center.z = UVar6.z;
			UStack_58.m_Center.y = UVar6.y;
			UStack_58.m_Center.x = UVar6.x;
		}
		bVar1 = true;
		LAB_026e9ecc:
		world.x = UStack_58.m_Center.x;
		world.y = UStack_58.m_Center.y;
		world.z = UStack_58.m_Center.z;
		return bVar1;
	}

	private void Update()
	{
		uint uVar1;
		int nameID;
		undefined1 auVar2 [12];
		Il2CppObject *pIVar3;
		bool bVar4;
		bool bVar5;
		System_Object_array *pSVar6;
		UnityEngine_Transform_o *parent;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_03;
		MethodInfo *method_04;
		ulong uVar7;
		UnityEngine_Object_o *pUVar8;
		UnityEngine_Transform_o *pUVar9;
		Il2CppClass *x;
		UnityEngine_MaterialPropertyBlock_o *pUVar10;
		ulong uVar11;
		float fVar12;
		float fVar13;
		float fVar14;
		undefined4 uVar15;
		float fVar16;
		float fVar17;
		undefined4 uVar18;
		UnityEngine_Vector3_o UVar19;
		UnityEngine_Vector3_o UVar20;
		UnityEngine_Vector4_o value;
		UnityEngine_Quaternion_o value_00;
		System_Collections_Generic_List_Enumerator_T__o SStack_d8;
		System_Collections_Generic_List_Enumerator_T__o SStack_c0;

		pUVar8 = this.built;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar5 = UnityEngine_Object.op_Equality(pUVar8,null);
		if ((bVar5) || (bVar5 = Wardraft_CargoPlane_StationHologram.get_Visible(this,method_00), !bVar5)) {
			return;
		}
		fVar13 = UnityEngine_Time.get_deltaTime();
		fVar16 = (float)NEON_fminnm(fVar13,0x3d4ccccd);
		Wardraft_CargoPlane_StationHologram.TickTouch(this,fVar16,method_01);
		fVar13 = this.yaw - (float)(int)(this.yaw / 360.0) * 360.0;
		pUVar9 = this.pivot;
		if (fVar13 < 0.0) {
			fVar13 = 0.0;
		}
		this.yaw = fVar13;
		auVar2._4_8_ = 0;
		auVar2._0_4_ = fVar13 * 0.017453292;
		value_00 = UnityEngine_Quaternion.Internal_FromEulerRad((UnityEngine_Vector3_o)(auVar2 << 0x20));
		if (pUVar9 == null) goto LAB_026ea1c8;
		UnityEngine_Transform.set_localRotation(pUVar9,value_00);
		if (0.0 < this.flash) {
			this.fxDirty = true;
			fVar13 = this.flash + fVar16 * -1.4;
			if (fVar13 <= 0.0) {
				fVar13 = 0.0;
			}
			this.flash = fVar13;
		}
		uVar15 = 0;
		method_03 = method_02;
		if (this.build < 1.0) {
			fVar13 = this.buildSeconds;
			if (this.buildSeconds <= 0.05) {
				fVar13 = 0.05;
			}
			uVar18 = 0;
			fVar13 = this.build + fVar16 / fVar13;
			if (1.0 < fVar13) {
				fVar13 = 1.0;
			}
			this.build = fVar13;
			UVar19 = Wardraft_CargoPlane_StationHologram.get_HalfSize(this,method_02);
			if ((Wardraft_CargoPlane_StationHologram_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UVar19.x,CONCAT44(uVar15,UVar19.y),CONCAT44(uVar18,UVar19.z));
			}
			nameID = Wardraft_CargoPlane_StationHologram.ScanYId;
			pUVar9 = UnityEngine_Component.get_transform(this);
			if (pUVar9 == null) goto LAB_026ea1c8;
			UVar20 = UnityEngine_Transform.get_position(pUVar9);
			pUVar9 = UnityEngine_Component.get_transform(this);
			if (pUVar9 == null) goto LAB_026ea1c8;
			fVar17 = UVar19.y + 0.02;
			UVar19 = UnityEngine_Transform.get_position(pUVar9);
			fVar14 = this.build;
			fVar13 = fVar14;
			if (1.0 < fVar14) {
				fVar13 = 1.0;
			}
			if (fVar14 < 0.0) {
				fVar13 = 0.0;
			}
			fVar13 = fVar13 * fVar13 * 3.0 - fVar13 * fVar13 * (fVar13 + fVar13);
			fVar13 = fVar13 + (1.0 - fVar13) * 0.0;
			fVar14 = UVar20.y - fVar17;
			if (fVar13 < 0.0) {
				fVar13 = 0.0;
			}
			UnityEngine_Shader.SetGlobalFloat(nameID,fVar14 + ((fVar17 + UVar19.y) - fVar14) * fVar13);
			UnityEngine_Shader.SetGlobalFloat(Wardraft_CargoPlane_StationHologram.BuildId,this.build);
			method_03 = extraout_x1_00;
		}
		Wardraft_CargoPlane_StationHologram.TickPartFx(this,fVar16,method_03);
		if (this.prewarm != null) {
			if (0 < this.prewarm._size) {
				if (this.partFx == null) goto LAB_026ea1c8;
				if ((this.partFx._size == 0) && (1.0 <= this.build)) {
					Wardraft_CargoPlane_StationHologram.TickPrewarm(this,method_04);
				}
			}
			SStack_c0._list = 0x0;
			SStack_c0._index = 0;
			SStack_c0._version = 0;
			SStack_c0._current = 0x0;
			if (this.mpb == null) {
				return;
			}
			if (this.fxDirty == false) {
				fVar13 = this.alpha;
				if (this.shownAlpha == fVar13) {
					return;
				}
			}
			else {
				fVar13 = this.alpha;
			}
			this.fxDirty = false;
			this.shownAlpha = fVar13;
			if (this.built != null) {
				pSVar6 = UnityEngine_GameObject.GetComponentsInChildren<object>(this.built,false,  Method_UnityEngine_GameObject_GetComponentsInChildren<Renderer>__);
				fVar13 = this._Dissolve_k__BackingField;
				fVar16 = 1.0;
				if (0.0 < fVar13) {
					fVar14 = (fVar13 + -0.65) / 0.35;
					fVar16 = fVar14;
					if (1.0 < fVar14) {
						fVar16 = 1.0;
					}
					if (fVar14 < 0.0) {
						fVar16 = 0.0;
					}
					if (fVar16 <= 0.0) {
						fVar16 = 0.0;
					}
					fVar16 = fVar16 * fVar16 * 3.0 - fVar16 * fVar16 * (fVar16 + fVar16);
					fVar16 = 1.0 - (fVar16 + (1.0 - fVar16) * 0.0);
				}
				if (pSVar6 != null) {
					if ((int)pSVar6.Length < 1) {
						return;
					}
					uVar15 = 0xbf800000;
					uVar11 = 0;
					uVar7 = pSVar6.Length & 0xffffffff;
					fVar14 = fVar13 * 0.92;
					if (fVar13 <= 0.0) {
						uVar15 = 0;
						fVar14 = 1.0;
					}
					do {
						pUVar8 = pSVar6[uVar11];
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar5 = UnityEngine_Object.op_Equality(pUVar8,null);
						if (!bVar5) {
							if (this.partFx == null) break;
							System_Collections_Generic_List<object>.GetEnumerator(&SStack_d8,this.partFx,  Method_System_Collections_Generic_List<StationHologram_PartFx>_GetEnumerator__);
							bVar5 = false;
							fVar17 = 0.0;
							SStack_c0._index = SStack_d8._index;
							SStack_c0._version = SStack_d8._version;
							SStack_c0._list = SStack_d8._list;
							SStack_c0._current = SStack_d8._current;
							uVar18 = uVar15;
							fVar13 = fVar14;
							while (bVar4 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_c0,  Method_System_Collections_Generic_List_Enumerator<StationHologram_PartFx>_MoveNext__), pIVar3 = SStack_c0._current, bVar4) {
								x = SStack_c0._current[1].klass;
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar4 = UnityEngine_Object.op_Inequality(x,null);
								if (bVar4) {
									pUVar9 = UnityEngine_Component.get_transform(pUVar8);
									parent = UnityEngine_GameObject.get_transform(pIVar3[1].klass);
									bVar4 = UnityEngine_Transform.IsChildOf(pUVar9,parent);
									if (bVar4) {
										fVar13 = *(float *)((long)&pIVar3[1].monitor + 4);
										fVar17 = 0.0;
										fVar12 = fVar13;
										if (1.0 < fVar13) {
											fVar12 = 1.0;
										}
										if (fVar13 < 0.0) {
											fVar12 = fVar17;
										}
										if (*(char *)&pIVar3[1].monitor == '\0') {
											uVar18 = 0xbf800000;
										}
										else {
											fVar12 = fVar12 * fVar12 * 3.0 - fVar12 * fVar12 * (fVar12 + fVar12);
											uVar18 = 0x3f800000;
											fVar12 = fVar12 + (1.0 - fVar12) * 0.0;
											fVar17 = fVar12;
											if (1.0 < fVar12) {
												fVar17 = 1.0;
											}
											if (fVar12 < 0.0) {
												fVar17 = 0.0;
											}
											fVar17 = *(float *)&pIVar3[2].klass + fVar17 * (*(float *)((long)&pIVar3[2].klass + 4) - *(float *)&pIVar3[2].klass);
										}
										bVar5 = *(char *)&pIVar3[1].monitor != '\0';
									}
								}
							}
							System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_c0,  Method_System_Collections_Generic_List_Enumerator<StationHologram_PartFx>_Dispose__);
							if (this.mpb == null) break;
							UnityEngine_MaterialPropertyBlock.Clear(this.mpb);
							pUVar10 = this.mpb;
							if ((Wardraft_CargoPlane_StationHologram_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							fVar12 = 0.0;
							if ((bVar5) && (fVar12 = this.flash, fVar12 <= 0.5)) {
								fVar12 = 0.5;
							}
							if (pUVar10 == null) break;
							UnityEngine_MaterialPropertyBlock.SetFloat(pUVar10,Wardraft_CargoPlane_StationHologram.FlashId, fVar12);
							pUVar10 = this.mpb;
							if ((Wardraft_CargoPlane_StationHologram_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							if (pUVar10 == null) break;
							UnityEngine_MaterialPropertyBlock.SetFloat(pUVar10,Wardraft_CargoPlane_StationHologram.AlphaId, fVar16 * this.alpha);
							if ((this.mpb == null) || (value.y = (float)uVar18, value.x = fVar17, value.z = fVar13, value.w = 0.0, UnityEngine_MaterialPropertyBlock.SetVector(this.mpb, Wardraft_CargoPlane_StationHologram.LocalId,value), pUVar8 == null)) break;
							UnityEngine_Renderer.SetPropertyBlock(pUVar8,this.mpb);
						}
						uVar1 = (uint)pSVar6.Length;
						uVar7 = (ulong)uVar1;
						uVar11 = uVar11 + 1;
						if ((long)(int)uVar1 <= (long)uVar11) {
							return;
						}
					} while( true );
				}
			}
			ThrowNullReferenceException();
		}
		LAB_026ea1c8:
		ThrowNullReferenceException();
	}

	private void Apply()
	{
		uint uVar1;
		Il2CppObject *pIVar2;
		bool bVar3;
		bool bVar4;
		System_Object_array *pSVar5;
		UnityEngine_Transform_o *__this_00;
		UnityEngine_Transform_o *parent;
		ulong uVar6;
		UnityEngine_Object_o *x;
		Il2CppClass *x_00;
		UnityEngine_MaterialPropertyBlock_o *pUVar7;
		ulong uVar8;
		float fVar9;
		float fVar10;
		float fVar11;
		undefined4 uVar12;
		float fVar13;
		float fVar14;
		undefined4 uVar15;
		UnityEngine_Vector4_o value;
		System_Collections_Generic_List_Enumerator_T__o SStack_d8;
		System_Collections_Generic_List_Enumerator_T__o SStack_c0;

		SStack_c0._list = 0x0;
		SStack_c0._index = 0;
		SStack_c0._version = 0;
		SStack_c0._current = 0x0;
		if (this.mpb == null) {
			return;
		}
		if (this.fxDirty == false) {
			fVar9 = this.alpha;
			if (this.shownAlpha == fVar9) {
				return;
			}
		}
		else {
			fVar9 = this.alpha;
		}
		this.fxDirty = false;
		this.shownAlpha = fVar9;
		if (this.built != null) {
			pSVar5 = UnityEngine_GameObject.GetComponentsInChildren<object>(this.built,false,  Method_UnityEngine_GameObject_GetComponentsInChildren<Renderer>__);
			fVar9 = this._Dissolve_k__BackingField;
			fVar13 = 1.0;
			if (0.0 < fVar9) {
				fVar11 = (fVar9 + -0.65) / 0.35;
				fVar13 = fVar11;
				if (1.0 < fVar11) {
					fVar13 = 1.0;
				}
				if (fVar11 < 0.0) {
					fVar13 = 0.0;
				}
				if (fVar13 <= 0.0) {
					fVar13 = 0.0;
				}
				fVar13 = fVar13 * fVar13 * 3.0 - fVar13 * fVar13 * (fVar13 + fVar13);
				fVar13 = 1.0 - (fVar13 + (1.0 - fVar13) * 0.0);
			}
			if (pSVar5 != null) {
				if ((int)pSVar5.Length < 1) {
					return;
				}
				uVar12 = 0xbf800000;
				uVar8 = 0;
				uVar6 = pSVar5.Length & 0xffffffff;
				fVar11 = fVar9 * 0.92;
				if (fVar9 <= 0.0) {
					uVar12 = 0;
					fVar11 = 1.0;
				}
				do {
					x = pSVar5[uVar8];
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar3 = UnityEngine_Object.op_Equality(x,null);
					if (!bVar3) {
						if (this.partFx == null) break;
						System_Collections_Generic_List<object>.GetEnumerator(&SStack_d8,this.partFx,  Method_System_Collections_Generic_List<StationHologram_PartFx>_GetEnumerator__);
						bVar3 = false;
						fVar14 = 0.0;
						SStack_c0._index = SStack_d8._index;
						SStack_c0._version = SStack_d8._version;
						SStack_c0._list = SStack_d8._list;
						SStack_c0._current = SStack_d8._current;
						uVar15 = uVar12;
						fVar9 = fVar11;
						while (bVar4 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_c0,  Method_System_Collections_Generic_List_Enumerator<StationHologram_PartFx>_MoveNext__), pIVar2 = SStack_c0._current, bVar4) {
							x_00 = SStack_c0._current[1].klass;
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar4 = UnityEngine_Object.op_Inequality(x_00,null);
							if (bVar4) {
								__this_00 = UnityEngine_Component.get_transform(x);
								parent = UnityEngine_GameObject.get_transform(pIVar2[1].klass);
								bVar4 = UnityEngine_Transform.IsChildOf(__this_00,parent);
								if (bVar4) {
									fVar9 = *(float *)((long)&pIVar2[1].monitor + 4);
									fVar14 = 0.0;
									fVar10 = fVar9;
									if (1.0 < fVar9) {
										fVar10 = 1.0;
									}
									if (fVar9 < 0.0) {
										fVar10 = fVar14;
									}
									if (*(char *)&pIVar2[1].monitor == '\0') {
										uVar15 = 0xbf800000;
									}
									else {
										fVar10 = fVar10 * fVar10 * 3.0 - fVar10 * fVar10 * (fVar10 + fVar10);
										uVar15 = 0x3f800000;
										fVar10 = fVar10 + (1.0 - fVar10) * 0.0;
										fVar14 = fVar10;
										if (1.0 < fVar10) {
											fVar14 = 1.0;
										}
										if (fVar10 < 0.0) {
											fVar14 = 0.0;
										}
										fVar14 = *(float *)&pIVar2[2].klass + fVar14 * (*(float *)((long)&pIVar2[2].klass + 4) - *(float *)&pIVar2[2].klass);
									}
									bVar3 = *(char *)&pIVar2[1].monitor != '\0';
								}
							}
						}
						System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_c0,  Method_System_Collections_Generic_List_Enumerator<StationHologram_PartFx>_Dispose__);
						if (this.mpb == null) break;
						UnityEngine_MaterialPropertyBlock.Clear(this.mpb);
						pUVar7 = this.mpb;
						if ((Wardraft_CargoPlane_StationHologram_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						fVar10 = 0.0;
						if ((bVar3) && (fVar10 = this.flash, fVar10 <= 0.5)) {
							fVar10 = 0.5;
						}
						if (pUVar7 == null) break;
						UnityEngine_MaterialPropertyBlock.SetFloat(pUVar7,Wardraft_CargoPlane_StationHologram.FlashId, fVar10);
						pUVar7 = this.mpb;
						if ((Wardraft_CargoPlane_StationHologram_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						if (pUVar7 == null) break;
						UnityEngine_MaterialPropertyBlock.SetFloat(pUVar7,Wardraft_CargoPlane_StationHologram.AlphaId, fVar13 * this.alpha);
						if ((this.mpb == null) || (value.y = (float)uVar15, value.x = fVar14, value.z = fVar9, value.w = 0.0, UnityEngine_MaterialPropertyBlock.SetVector(this.mpb, Wardraft_CargoPlane_StationHologram.LocalId,value), x == null)) break;
						UnityEngine_Renderer.SetPropertyBlock(x,this.mpb);
					}
					uVar1 = (uint)pSVar5.Length;
					uVar6 = (ulong)uVar1;
					uVar8 = uVar8 + 1;
					if ((long)(int)uVar1 <= (long)uVar8) {
						return;
					}
				} while( true );
			}
		}
		ThrowNullReferenceException();
	}

	public void TickTouch(float dt)
	{
		UnityEngine_Vector3_o *pUVar1;
		float *pfVar2;
		uint uVar3;
		UnityEngine_Vector3_o b;
		UnityEngine_Vector3_o p;
		UnityEngine_Vector3_o p_00;
		UnityEngine_Vector3_o world;
		bool bVar4;
		Wardraft_CargoPlane_StationHologram_c *pWVar5;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *method_00;
		MethodInfo *extraout_x1_05;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *method_03;
		MethodInfo *method_04;
		MethodInfo *extraout_x1_06;
		MethodInfo *extraout_x1_07;
		MethodInfo *in_x4;
		UnityEngine_Vector3_array *pUVar6;
		long lVar7;
		System_Boolean_array *pSVar8;
		long lVar9;
		byte bVar10;
		ulong uVar11;
		UnityEngine_Vector3_array *pUVar12;
		float fVar13;
		float fVar14;
		float fVar15;
		undefined4 uVar16;
		float fVar17;
		float fVar18;
		float fVar19;

		if ((Wardraft_CargoPlane_StationHologram_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_00;
		}
		if (Wardraft_CargoPlane_StationHologram.TestTips == null) {
			Wardraft_CargoPlane_HoloPoke.GatherTips(this.tips,this.tipOn,this.tipLeft,false,in_x4);
			method = extraout_x1_04;
		LAB_026ea354:
			pUVar6 = this.tips;
			if (pUVar6 != null) {
				bVar10 = 0;
				lVar7 = 0x20;
				lVar9 = 0x20;
				fVar15 = 0.0;
				do {
					uVar3 = (uint)pUVar6.Length;
					uVar11 = lVar9 - 0x20;
					if ((long)(int)uVar3 <= (long)uVar11) {
						if (bVar10 == 0) {
							if (this.touching == false) {
								fVar15 = this.spin;
							}
							else {
								fVar15 = this.maxSpin;
								fVar18 = this.handW;
								fVar17 = fVar15;
								if (fVar18 <= fVar15) {
									fVar17 = fVar18;
								}
								if (fVar18 < -fVar15) {
									fVar17 = -fVar15;
								}
								fVar15 = 0.0;
								if (30.0 <= ABS(fVar17)) {
									fVar15 = fVar17;
								}
								this.touching = false;
								this.spin = fVar15;
								this.handW = 0.0;
							}
							if (fVar15 != 0.0) {
								this.yaw = fVar15 * dt + this.yaw;
								fVar18 = (float)func_0x05699b80(-this.spinDamping * dt);
								fVar17 = 0.0;
								if (3.0 <= ABS(fVar15 * fVar18)) {
									fVar17 = fVar15 * fVar18;
								}
								this.spin = fVar17;
							}
						}
						else {
							this.yaw = fVar15 + this.yaw;
							fVar15 = fVar15 / dt;
							if (dt <= 0.0) {
								fVar15 = 0.0;
							}
							if (this.touching != false) {
								fVar15 = this.handW + (fVar15 - this.handW) * 0.5;
							}
							this.handW = fVar15;
							this.spin = 0.0;
							this.touching = true;
						}
						return;
					}
					pSVar8 = this.tipOn;
					if (pSVar8 == null) break;
					if ((uint)pSVar8.Length <= uVar11) goto LAB_026ea6c8;
					if (pSVar8[lVar9 + -0x20] == false) {
						pSVar8 = this.hadPrev;
						if (pSVar8 == null) break;
						if ((uint)pSVar8.Length <= uVar11) goto LAB_026ea6c8;
						pSVar8[lVar9 + -0x20] = false;
					}
					else {
						if (uVar3 <= uVar11) {
		LAB_026ea6c8:
							ThrowIndexOutOfRangeException();
						}
						pSVar8 = this.hadPrev;
						if (pSVar8 == null) break;
						if ((uint)pSVar8.Length <= uVar11) goto LAB_026ea6c8;
						pUVar1 = ((long)pUVar6.m_Items + lVar7 + -0x20);
						fVar19 = pUVar1.x;
						fVar18 = pUVar1.y;
						fVar17 = pUVar1.z;
						world = *pUVar1;
						p_00 = *pUVar1;
						p = *pUVar1;
						b = *pUVar1;
						if (pSVar8[lVar9 + -0x20] == false) {
		LAB_026ea540:
							if ((uint)pSVar8.Length <= uVar11) goto LAB_026ea6c8;
							if (pSVar8[lVar9 + -0x20] == false) {
								bVar4 = Wardraft_CargoPlane_StationHologram.Touches(this,world,method);
								bVar10 = bVar10 | bVar4;
								method = extraout_x1_07;
							}
						}
						else {
							bVar4 = Wardraft_CargoPlane_StationHologram.Touches(this,*pUVar1,method);
							method_01 = method_00;
							if (!bVar4) {
								pUVar6 = this.prevTips;
								if (pUVar6 == null) break;
								if ((uint)pUVar6.Length <= uVar11) goto LAB_026ea6c8;
								bVar4 = Wardraft_CargoPlane_StationHologram.SegmentTouches(this,* ((long)pUVar6.m_Items + lVar7 + -0x20),b,method_00);
								method_01 = extraout_x1_05;
								if (!bVar4) {
									pSVar8 = this.hadPrev;
									method = extraout_x1_05;
									if (pSVar8 != null) goto LAB_026ea540;
									break;
								}
							}
							pUVar6 = this.prevTips;
							if (pUVar6 == null) break;
							if ((uint)pUVar6.Length <= uVar11) goto LAB_026ea6c8;
							fVar13 = Wardraft_CargoPlane_StationHologram.Radial(this,* ((long)pUVar6.m_Items + lVar7 + -0x20),method_01);
							method = method_02;
							if ((0.025 < fVar13) && (fVar13 = Wardraft_CargoPlane_StationHologram.Radial(this,p,method_02), method = method_03, 0.025 < fVar13)) {
								pUVar6 = this.prevTips;
								if (pUVar6 == null) break;
								if ((uint)pUVar6.Length <= uVar11) goto LAB_026ea6c8;
								fVar13 = Wardraft_CargoPlane_StationHologram.AngleOf(this,* ((long)pUVar6.m_Items + lVar7 + -0x20),method_03);
								fVar14 = Wardraft_CargoPlane_StationHologram.AngleOf(this,p_00,method_04);
								fVar13 = (fVar14 - fVar13) + (float)(int)((fVar14 - fVar13) / 360.0) * -360.0;
								if (fVar13 < 0.0) {
									fVar13 = 0.0;
								}
								fVar14 = fVar13 + -360.0;
								if (fVar13 <= 180.0) {
									fVar14 = fVar13;
								}
								method = extraout_x1_06;
								if ((bVar10 == 0) || (ABS(fVar15) < ABS(fVar14))) {
									bVar10 = 1;
									fVar15 = fVar14;
									goto LAB_026ea570;
								}
							}
							bVar10 = 1;
						}
		LAB_026ea570:
						pUVar6 = this.prevTips;
						if (pUVar6 == null) break;
						if ((uint)pUVar6.Length <= uVar11) goto LAB_026ea6c8;
						pfVar2 = (float *)((long)pUVar6.m_Items + lVar7 + -0x20);
						*pfVar2 = fVar19;
						pfVar2[1] = fVar18;
						pfVar2[2] = fVar17;
						pSVar8 = this.hadPrev;
						if (pSVar8 == null) break;
						if ((uint)pSVar8.Length <= uVar11) goto LAB_026ea6c8;
						pSVar8[lVar9 + -0x20] = true;
						pUVar6 = this.tips;
					}
					lVar9 = lVar9 + 1;
					lVar7 = lVar7 + 0xc;
				} while (pUVar6 != null);
			}
		}
		else {
			pSVar8 = this.tipOn;
			if (pSVar8 != null) {
				uVar11 = 0;
				pWVar5 = Wardraft_CargoPlane_StationHologram_TypeInfo;
				do {
					if ((long)(int)pSVar8.Length <= (long)uVar11) {
						lVar9 = 0;
						uVar11 = 0;
						goto LAB_026ea2ac;
					}
					if ((pWVar5._2).cctor_finished == 0) {
						func_0x02600b6c();
						pWVar5 = Wardraft_CargoPlane_StationHologram_TypeInfo;
						method = extraout_x1_01;
					}
					pUVar6 = pWVar5.static_fields.TestTips;
					if (pUVar6 == null) break;
					if ((uint)pSVar8.Length <= uVar11) goto LAB_026ea6c8;
					pSVar8[uVar11] = (long)uVar11 < (long)(int)pUVar6.Length;
					pSVar8 = this.tipOn;
					uVar11 = uVar11 + 1;
				} while (pSVar8 != null);
			}
		}
		LAB_026ea5bc:
		ThrowNullReferenceException();
		LAB_026ea2ac:
		if ((pWVar5._2).cctor_finished == 0) {
			func_0x02600b6c();
			pWVar5 = Wardraft_CargoPlane_StationHologram_TypeInfo;
			method = extraout_x1_02;
		}
		pUVar6 = pWVar5.static_fields.TestTips;
		if (pUVar6 == null) goto LAB_026ea5bc;
		if ((long)(int)pUVar6.Length <= (long)uVar11) goto LAB_026ea354;
		pUVar12 = this.tips;
		if (pUVar12 == null) goto LAB_026ea5bc;
		if ((long)(int)pUVar12.Length <= (long)uVar11) goto LAB_026ea354;
		if ((pWVar5._2).cctor_finished == 0) {
			func_0x02600b6c();
			pUVar6 = Wardraft_CargoPlane_StationHologram.TestTips;
			method = extraout_x1_03;
			if (pUVar6 == null) goto LAB_026ea5bc;
		}
		if (((uint)pUVar6.Length <= uVar11) || ((uint)pUVar12.Length <= uVar11)) goto LAB_026ea6c8;
		uVar16 = *(undefined4 *)((long)&pUVar6[0].z + lVar9);
		uVar11 = uVar11 + 1;
		*(undefined8 *)((long)&pUVar12[0].x + lVar9) = *(undefined8 *)((long)&pUVar6[0].x + lVar9);
		*(undefined4 *)((long)&pUVar12[0].z + lVar9) = uVar16;
		lVar9 = lVar9 + 0xc;
		pWVar5 = Wardraft_CargoPlane_StationHologram_TypeInfo;
		goto LAB_026ea2ac;
	}

	private float Radial(Vector3 p)
	{
		UnityEngine_Transform_o *pUVar1;
		float fVar2;
		float fVar3;
		float fVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		UnityEngine_Vector3_o UVar10;
		UnityEngine_Vector3_o UVar11;

		pUVar1 = UnityEngine_Component.get_transform(this);
		if (pUVar1 != null) {
			UVar10 = UnityEngine_Transform.get_position(pUVar1);
			pUVar1 = UnityEngine_Component.get_transform(this);
			if (pUVar1 != null) {
				UVar11 = UnityEngine_Transform.get_up(pUVar1);
				fVar6 = UVar11.z;
				fVar4 = UVar11.y;
				fVar2 = UVar11.x;
				fVar3 = fVar6 * fVar6 + fVar2 * fVar2 + fVar4 * fVar4;
				fVar8 = p.x - UVar10.x;
				fVar7 = p.y - UVar10.y;
				fVar9 = p.z - UVar10.z;
				if (UnityEngine_Mathf.Epsilon <= fVar3) {
					fVar5 = fVar9 * fVar6 + fVar8 * fVar2 + fVar7 * fVar4;
					fVar8 = fVar8 - (fVar2 * fVar5) / fVar3;
					fVar7 = fVar7 - (fVar4 * fVar5) / fVar3;
					fVar9 = fVar9 - (fVar6 * fVar5) / fVar3;
				}
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				return SQRT(fVar8 * fVar8 + fVar7 * fVar7 + fVar9 * fVar9);
			}
		}
		ThrowNullReferenceException();
	}

	private float AngleOf(Vector3 p)
	{
		UnityEngine_Transform_o *__this_00;
		UnityEngine_Transform_o *pUVar1;
		float fVar2;
		float fVar3;
		float fVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		undefined4 uVar8;
		float fVar9;
		float fVar10;
		UnityEngine_Vector3_o UVar11;
		UnityEngine_Vector3_o UVar12;

		__this_00 = UnityEngine_Component.get_transform(this);
		pUVar1 = UnityEngine_Component.get_transform(this);
		if (pUVar1 != null) {
			UVar11 = UnityEngine_Transform.get_position(pUVar1);
			pUVar1 = UnityEngine_Component.get_transform(this);
			if (pUVar1 != null) {
				UVar12 = UnityEngine_Transform.get_up(pUVar1);
				fVar6 = UVar12.z;
				fVar4 = UVar12.y;
				fVar3 = UVar12.x;
				fVar9 = fVar6 * fVar6 + fVar3 * fVar3 + fVar4 * fVar4;
				fVar2 = p.x - UVar11.x;
				fVar5 = p.y - UVar11.y;
				fVar7 = p.z - UVar11.z;
				if (UnityEngine_Mathf.Epsilon <= fVar9) {
					fVar10 = fVar7 * fVar6 + fVar2 * fVar3 + fVar5 * fVar4;
					fVar2 = fVar2 - (fVar3 * fVar10) / fVar9;
					fVar5 = fVar5 - (fVar4 * fVar10) / fVar9;
					fVar7 = fVar7 - (fVar6 * fVar10) / fVar9;
				}
				uVar8 = 0;
				if (__this_00 != null) {
					UVar11.y = fVar5;
					UVar11.x = fVar2;
					UVar11.z = fVar7;
					UVar11 = UnityEngine_Transform.InverseTransformDirection(__this_00,UVar11);
					fVar3 = (float)func_0x05699b90(UVar11.x,CONCAT44(uVar8,UVar11.z));
					return fVar3 * 57.29578;
				}
			}
		}
		ThrowNullReferenceException();
	}

	public bool Touches(Vector3 world)
	{
		int iVar1;
		bool bVar2;
		System_Collections_Generic_List_BoxCollider__o *__this_00;
		UnityEngine_Object_o *x;
		UnityEngine_Transform_o *__this_01;
		MethodInfo *method_00;
		int index;
		UnityEngine_Vector3_o UVar3;
		UnityEngine_Vector3_o UVar4;
		UnityEngine_Vector3_o UVar5;
		UnityEngine_Vector3_o UVar6;

		__this_00 = this.boxes;
		if (__this_00 != null) {
			index = 0;
			do {
				iVar1 = __this_00._size;
				if (iVar1 <= index) {
		LAB_026ea858:
					return index < iVar1;
				}
				x =  System_Collections_Generic_List<object>.get_Item(__this_00,index,  Method_System_Collections_Generic_List<BoxCollider>_get_Item__);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				method_00 = 0x0;
				bVar2 = UnityEngine_Object.op_Equality(x,null);
				if (!bVar2) {
					if ((x == null) || (__this_01 = UnityEngine_Component.get_transform(x), __this_01 == null)) break;
					UVar3 = UnityEngine_Transform.InverseTransformPoint(__this_01,world);
					UVar4 = UnityEngine_BoxCollider.get_center(x);
					UVar5 = UnityEngine_BoxCollider.get_size(x);
					UVar6 = Wardraft_CargoPlane_StationHologram.Pad(this,__this_01,method_00);
					if ((ABS(UVar3.x - UVar4.x) <= UVar5.x * 0.5 + UVar6.x) && ((ABS(UVar3.y - UVar4.y) <= UVar5.y * 0.5 + UVar6.y && (ABS(UVar3.z - UVar4.z) <= UVar5.z * 0.5 + UVar6.z)))) goto LAB_026ea858;
				}
				__this_00 = this.boxes;
				index = index + 1;
			} while (__this_00 != null);
		}
		ThrowNullReferenceException();
	}

	private Vector3 Pad(Transform tr)
	{
		float fVar1;
		float fVar2;
		float fVar3;
		float fVar4;
		float fVar5;
		UnityEngine_Vector3_o UVar6;

		if (tr != null) {
			UVar6 = UnityEngine_Transform.get_lossyScale(tr);
			fVar5 = 1e-05;
			fVar4 = this.tipRadius;
			fVar1 = ABS(UVar6.x);
			if (ABS(UVar6.x) <= 1e-05) {
				fVar1 = fVar5;
			}
			fVar2 = ABS(UVar6.y);
			if (ABS(UVar6.y) <= 1e-05) {
				fVar2 = fVar5;
			}
			fVar3 = ABS(UVar6.z);
			if (ABS(UVar6.z) <= 1e-05) {
				fVar3 = fVar5;
			}
			UVar6.x = fVar4 / fVar1;
			UVar6.y = fVar4 / fVar2;
			UVar6.z = fVar4 / fVar3;
			return UVar6;
		}
		ThrowNullReferenceException();
	}

	public bool SegmentTouches(Vector3 a, Vector3 b)
	{
		int iVar1;
		bool bVar2;
		System_Collections_Generic_List_BoxCollider__o *__this_00;
		UnityEngine_Object_o *x;
		UnityEngine_Transform_o *__this_01;
		System_IndexOutOfRangeException_o *__this_02;
		System_String_o *message;
		undefined8 uVar3;
		MethodInfo *method_00;
		uint uVar4;
		int index;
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
		UnityEngine_Vector3_o UVar20;
		UnityEngine_Vector3_o UVar21;
		UnityEngine_Vector3_o UVar22;
		UnityEngine_Vector3_o UVar23;
		UnityEngine_Vector3_o UVar24;
		UnityEngine_Vector3_o UVar25;

		__this_00 = this.boxes;
		if (__this_00 != null) {
			index = 0;
			do {
				iVar1 = __this_00._size;
				if (iVar1 <= index) {
		LAB_026eab80:
					return index < iVar1;
				}
				x =  System_Collections_Generic_List<object>.get_Item(__this_00,index,  Method_System_Collections_Generic_List<BoxCollider>_get_Item__);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				method_00 = 0x0;
				bVar2 = UnityEngine_Object.op_Equality(x,null);
				if (!bVar2) {
					if ((x != null) && (__this_01 = UnityEngine_Component.get_transform(x), __this_01 != null)) {
						UVar20 = UnityEngine_Transform.InverseTransformPoint(__this_01,a);
						UVar21 = UnityEngine_BoxCollider.get_center(x);
						fVar12 = UVar20.x - UVar21.x;
						fVar5 = UVar20.z - UVar21.z;
						fVar13 = UVar20.y - UVar21.y;
						UVar22 = UnityEngine_Transform.InverseTransformPoint(__this_01,b);
						UVar23 = UnityEngine_BoxCollider.get_center(x);
						UVar24 = UnityEngine_BoxCollider.get_size(x);
						UVar25 = Wardraft_CargoPlane_StationHologram.Pad(this,__this_01,method_00);
						fVar6 = UVar24.x * 0.5 + UVar25.x;
						fVar7 = UVar24.y * 0.5 + UVar25.y;
						fVar8 = UVar24.z * 0.5 + UVar25.z;
						fVar9 = (UVar22.x - UVar23.x) - fVar12;
						fVar10 = (UVar22.y - UVar23.y) - fVar13;
						fVar11 = (UVar22.z - UVar23.z) - fVar5;
						fVar14 = 1.0;
						fVar15 = 0.0;
						uVar4 = 0xffffffff;
						do {
							fVar16 = fVar9;
							if (((uVar4 != 0xffffffff) && (fVar16 = fVar11, uVar4 != 1)) && (fVar16 = fVar10, uVar4 != 0)) {
		LAB_026eabb0:
								func_0x02600a20(&System_IndexOutOfRangeException_TypeInfo);
								__this_02 = func_0x02600c80();
								message = func_0x02600a20(&"Invalid Vector3 index!");
								System_IndexOutOfRangeException.ctor(__this_02,message);
								uVar3 = func_0x02600a20(&Method_UnityEngine_Vector3_get_Item__);
								FUN_02600b5c(__this_02,uVar3);
							}
							if (1e-09 <= ABS(fVar16)) {
								fVar17 = fVar12;
								fVar16 = (-fVar6 - fVar12) / fVar9;
								fVar19 = fVar6;
								fVar18 = fVar9;
								if (((uVar4 != 0xffffffff) && (fVar17 = fVar13, fVar16 = (-fVar7 - fVar13) / fVar10, fVar19 = fVar7, fVar18 = fVar10, uVar4 != 0)) && (fVar17 = fVar5, fVar16 = (-fVar8 - fVar5) / fVar11, fVar19 = fVar8, fVar18 = fVar11, uVar4 != 1)) goto LAB_026eabb0;
								fVar18 = (fVar19 - fVar17) / fVar18;
								fVar17 = fVar18;
								if (fVar16 <= fVar18) {
									fVar17 = fVar16;
									fVar16 = fVar18;
								}
								if (fVar15 <= fVar17) {
									fVar15 = fVar17;
								}
								if (fVar16 <= fVar14) {
									fVar14 = fVar16;
								}
								if (fVar14 < fVar15) goto LAB_026ea95c;
							}
							else {
								fVar16 = ABS(UVar20.x - UVar21.x);
								fVar17 = fVar6;
								if (((uVar4 != 0xffffffff) && (fVar16 = ABS(UVar20.y - UVar21.y), fVar17 = fVar7, uVar4 != 0)) && (fVar16 = ABS(UVar20.z - UVar21.z), fVar17 = fVar8, uVar4 != 1)) goto LAB_026eabb0;
								if (fVar17 < fVar16) goto LAB_026ea95c;
							}
							uVar4 = uVar4 + 1;
							if (1 < uVar4) goto LAB_026eab80;
						} while( true );
					}
					break;
				}
		LAB_026ea95c:
				__this_00 = this.boxes;
				index = index + 1;
			} while (__this_00 != null);
		}
		ThrowNullReferenceException();
	}

	public void TestSetYaw(float y)
	{
		undefined1 auVar1 [12];
		bool bVar2;
		MethodInfo *extraout_x1;
		UnityEngine_Transform_o *pUVar3;

		this.yaw = y;
		this.spin = 0.0;
		pUVar3 = this.pivot;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar2 = UnityEngine_Object.op_Inequality(pUVar3,null);
		if (bVar2) {
			pUVar3 = this.pivot;
			auVar1._4_8_ = 0;
			auVar1._0_4_ = this.yaw * 0.017453292;
			UnityEngine_Quaternion.Internal_FromEulerRad((UnityEngine_Vector3_o)(auVar1 << 0x20));
			if (pUVar3 != null) {
				if (pcRam0000000005e1b358 == (code *)0x0) {
					pcRam0000000005e1b358 = (code *)func_0x026009d0(&UNK_0117696c /* constant table: int[] {1953066581, 1735279993, 778399337, 1851880020} */,0);
				}
				(*pcRam0000000005e1b358)(pUVar3,&stack0xffffffffffffffd0);
				return;
			}
			ThrowNullReferenceException();
		}
		return;
	}

	public void TestSpin(float w)
	{
		float fVar1;
		float fVar2;

		fVar2 = this.maxSpin;
		fVar1 = fVar2;
		if (w <= fVar2) {
			fVar1 = w;
		}
		if (w < -fVar2) {
			fVar1 = -fVar2;
		}
		this.spin = fVar1;
		return;
	}

	public GameObject Part(AttachmentSlot s)
	{
		UnityEngine_GameObject_array *pUVar1;

		pUVar1 = this.parts;
		if ((uint)s < (uint)pUVar1.Length) {
			return pUVar1[s];
		}
		ThrowIndexOutOfRangeException();
	}

	public Transform get_Pivot()
	{
		return this.pivot;
	}

	public void .ctor()
	{
		System_Collections_Generic_List_Renderer__o *__this_00;
		System_Collections_Generic_List_BoxCollider__o *pSVar1;
		UnityEngine_GameObject_array *pUVar2;
		UnityEngine_Transform_array *pUVar3;
		UnityEngine_Vector3_array *pUVar4;
		System_Boolean_array *pSVar5;
		System_Collections_Generic_List_StationHologram_PartFx__o *__this_01;
		System_Collections_Generic_Dictionary_GameObject__GameObject__o *pSVar6;
		System_Collections_Generic_Dictionary_TKey__TValue__o *pSVar7;
		System_Collections_Generic_Queue_ValueTuple_GameObject__int__AttachmentId___o *__this_02;
		System_Collections_Generic_Dictionary_Renderer__GameObject__o *__this_03;
		System_Collections_Generic_Dictionary_Renderer__Mesh__o *__this_04;
		MethodInfo *extraout_x1;

		this.partSeconds = 0.45;
		this.maxScale = 2.2;
		this.maxHeight = 0.26;
		this.maxLength = 0.62;
		this.minScale = 0.6;
		this.tipRadius = 0.008;
		this.buildSeconds = 0.9;
		this.spinDamping = 1.6;
		this.maxSpin = 720.0;
		this.build = 1.0;
		__this_00 =  func_0x02600c80(System_Collections_Generic_List<Renderer>_TypeInfo,method);
		System_Collections_Generic_List<object>.ctor(__this_00, Method_System_Collections_Generic_List<Renderer>__ctor__);
		this.renderers = __this_00;
		func_0x026009b8(&this.renderers,__this_00);
		pSVar1 =  func_0x02600c80(System_Collections_Generic_List<BoxCollider>_TypeInfo);
		System_Collections_Generic_List<object>.ctor(pSVar1, Method_System_Collections_Generic_List<BoxCollider>__ctor__);
		this.boxes = pSVar1;
		func_0x026009b8(&this.boxes,pSVar1);
		this.alpha = 1.0;
		this.shownAlpha = -1.0;
		pUVar2 = func_0x02600adc(UnityEngine_GameObject___TypeInfo,5);
		this.parts = pUVar2;
		func_0x026009b8();
		pUVar3 = func_0x02600adc(UnityEngine_Transform___TypeInfo,5);
		this.mountCopies = pUVar3;
		func_0x026009b8();
		pUVar4 = func_0x02600adc(UnityEngine_Vector3___TypeInfo,0xc);
		this.tips = pUVar4;
		func_0x026009b8(&this.tips);
		pUVar4 = func_0x02600adc(UnityEngine_Vector3___TypeInfo,0xc);
		this.prevTips = pUVar4;
		func_0x026009b8(&this.prevTips);
		pSVar5 = func_0x02600adc(bool___TypeInfo,0xc);
		this.tipOn = pSVar5;
		func_0x026009b8(&this.tipOn);
		pSVar5 = func_0x02600adc(bool___TypeInfo,0xc);
		this.tipLeft = pSVar5;
		func_0x026009b8(&this.tipLeft);
		pSVar5 = func_0x02600adc(bool___TypeInfo,0xc);
		this.hadPrev = pSVar5;
		func_0x026009b8(&this.hadPrev);
		__this_01 =  func_0x02600c80(System_Collections_Generic_List<StationHologram_PartFx>_TypeInfo);
		System_Collections_Generic_List<object>.ctor(__this_01,  Method_System_Collections_Generic_List<StationHologram_PartFx>__ctor__);
		this.partFx = __this_01;
		func_0x026009b8(&this.partFx,__this_01);
		pSVar6 =  func_0x02600c80(System_Collections_Generic_Dictionary<GameObject,_GameObject>_TypeInfo);
		System_Collections_Generic_Dictionary<object,_object>.ctor(pSVar6,  Method_System_Collections_Generic_Dictionary<GameObject,_GameObject>__ctor__);
		this.copies = pSVar6;
		func_0x026009b8(&this.copies,pSVar6);
		pSVar7 =  func_0x02600c80(System_Collections_Generic_Dictionary<ValueTuple<GameObject,_int,_AttachmentId>,_GameObject>_TypeInfo);
		System_Collections_Generic_Dictionary<ValueTuple<object,_int,_ByteEnum>,_object>.ctor(pSVar7, Method_System_Collections_Generic_Dictionary<ValueTuple<GameObject,_int,_AttachmentId>,_GameObject>__ctor__);
		this.pool = pSVar7;
		func_0x026009b8(&this.pool,pSVar7);
		pSVar7 =  func_0x02600c80(System_Collections_Generic_Dictionary<GameObject,_ValueTuple<GameObject,_int,_AttachmentId>>_TypeInfo);
		System_Collections_Generic_Dictionary<object,_ValueTuple<object,_int,_ByteEnum>>.ctor(pSVar7, Method_System_Collections_Generic_Dictionary<GameObject,_ValueTuple<GameObject,_int,_AttachmentId>>__ctor__);
		this.partKey = pSVar7;
		func_0x026009b8(&this.partKey,pSVar7);
		__this_02 =  func_0x02600c80(System_Collections_Generic_Queue<ValueTuple<GameObject,_int,_AttachmentId>>_TypeInfo);
		System_Collections_Generic_Queue<ValueTuple<object,_int,_ByteEnum>>.ctor(__this_02,  Method_System_Collections_Generic_Queue<ValueTuple<GameObject,_int,_AttachmentId>>__ctor__);
		this.prewarm = __this_02;
		func_0x026009b8(&this.prewarm,__this_02);
		pSVar6 =  func_0x02600c80(System_Collections_Generic_Dictionary<GameObject,_GameObject>_TypeInfo);
		System_Collections_Generic_Dictionary<object,_object>.ctor(pSVar6,  Method_System_Collections_Generic_Dictionary<GameObject,_GameObject>__ctor__);
		this.seatedMags = pSVar6;
		func_0x026009b8(&this.seatedMags,pSVar6);
		__this_03 =  func_0x02600c80(System_Collections_Generic_Dictionary<Renderer,_GameObject>_TypeInfo);
		System_Collections_Generic_Dictionary<object,_object>.ctor(__this_03,  Method_System_Collections_Generic_Dictionary<Renderer,_GameObject>__ctor__);
		this.holders = __this_03;
		func_0x026009b8(&this.holders,__this_03);
		__this_04 =  func_0x02600c80(System_Collections_Generic_Dictionary<Renderer,_Mesh>_TypeInfo);
		System_Collections_Generic_Dictionary<object,_object>.ctor(__this_04,  Method_System_Collections_Generic_Dictionary<Renderer,_Mesh>__ctor__);
		this.holderMesh = __this_04;
		func_0x026009b8(&this.holderMesh,__this_04);
		pSVar1 =  func_0x02600c80(System_Collections_Generic_List<BoxCollider>_TypeInfo);
		System_Collections_Generic_List<object>.ctor(pSVar1, Method_System_Collections_Generic_List<BoxCollider>__ctor__);
		this.scratchBoxes = pSVar1;
		func_0x026009b8(&this.scratchBoxes,pSVar1);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}

	private static void .cctor()
	{
		int iVar1;

		iVar1 = UnityEngine_Shader.PropertyToID("_Flash");
		Wardraft_CargoPlane_StationHologram.FlashId = iVar1;
		iVar1 = UnityEngine_Shader.PropertyToID("_Alpha");
		Wardraft_CargoPlane_StationHologram.AlphaId = iVar1;
		iVar1 = UnityEngine_Shader.PropertyToID("_Local");
		Wardraft_CargoPlane_StationHologram.LocalId = iVar1;
		iVar1 = UnityEngine_Shader.PropertyToID("_HoloScanY");
		Wardraft_CargoPlane_StationHologram.ScanYId = iVar1;
		iVar1 = UnityEngine_Shader.PropertyToID("_HoloBuild");
		Wardraft_CargoPlane_StationHologram.BuildId = iVar1;
		return;
	}

	[CompilerGenerated]
	private bool <Refit>b__82_0(Renderer r)
	{
		Il2CppObject *pIVar1;
		bool bVar2;
		bool bVar3;
		UnityEngine_Transform_o *__this_00;
		UnityEngine_Transform_o *parent;
		UnityEngine_GameObject_o *__this_01;
		int iVar4;
		Il2CppClass *x;
		System_Collections_Generic_List_Enumerator_T__o SStack_78;
		System_Collections_Generic_List_Enumerator_T__o SStack_60;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Equality(r,null);
		if (!bVar3) {
			bVar3 = UnityEngine_GameObject.get_activeInHierarchy(__this_01);
			if (bVar3) {
				SStack_60._list = 0x0;
				SStack_60._index = 0;
				SStack_60._version = 0;
				SStack_60._current = 0x0;
				System_Collections_Generic_List<object>.GetEnumerator(&SStack_78,this.partFx,  Method_System_Collections_Generic_List<StationHologram_PartFx>_GetEnumerator__);
				SStack_60._index = SStack_78._index;
				SStack_60._version = SStack_78._version;
				SStack_60._list = SStack_78._list;
				SStack_60._current = SStack_78._current;
				do {
					do {
						do {
							bVar3 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_60,  Method_System_Collections_Generic_List_Enumerator<StationHologram_PartFx>_MoveNext__);
							pIVar1 = SStack_60._current;
							if (!bVar3) {
								iVar4 = 5;
								goto LAB_026e9730;
							}
						} while (*(char *)&SStack_60._current[1].monitor != '\0');
						x = SStack_60._current[1].klass;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar2 = UnityEngine_Object.op_Inequality(x,null);
					} while (!bVar2);
					__this_00 = UnityEngine_Component.get_transform(r);
					parent = UnityEngine_GameObject.get_transform(pIVar1[1].klass);
					bVar2 = UnityEngine_Transform.IsChildOf(__this_00,parent);
				} while (!bVar2);
				iVar4 = 4;
		LAB_026e9730:
				System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_60,  Method_System_Collections_Generic_List_Enumerator<StationHologram_PartFx>_Dispose__);
				return bVar3 && iVar4 == 4;
			}
		}
		return true;
	}
}

