// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
[Serializable]
public class AttachmentLibrary.Entry // TypeDefIndex: 156
{
	// Fields
	public AttachmentId id; // 0x10
	public string variant; // 0x18
	public GameObject prefab; // 0x20

	// Methods

	public void .ctor()
	{
		this.variant = "";
		func_0x026009b8();
		return;
	}
}

// Namespace: 
[Serializable]
public class AttachmentLibrary.StripEntry // TypeDefIndex: 157
{
	// Fields
	public string gun; // 0x10
	public string part; // 0x18
	public Mesh mesh; // 0x20

	// Methods

	public void .ctor()
	{
		return;
	}
}

// Namespace: 
[Serializable]
public class AttachmentLibrary.IronsEntry // TypeDefIndex: 158
{
	// Fields
	public string gun; // 0x10
	public string part; // 0x18
	public Mesh mesh; // 0x20
	[Tooltip("The same part with the muzzle device cut off too (null = that part has no muzzle-stripped twin).")]
	public Mesh both; // 0x28

	// Methods

	public void .ctor()
	{
		return;
	}
}

// Namespace: 
[Serializable]
public class AttachmentLibrary.TouchShape // TypeDefIndex: 159
{
	// Fields
	public Mesh mesh; // 0x10
	public Bounds[] boxes; // 0x18

	// Methods

	public void .ctor()
	{
		return;
	}
}

// Namespace: 
[Serializable]
public class AttachmentLibrary.SuppressedSet // TypeDefIndex: 160
{
	// Fields
	public string gunData; // 0x10
	public AudioClip[] clips; // 0x18

	// Methods

	public void .ctor()
	{
		return;
	}
}

// Namespace: Wardraft.Weapons.Attachments
[CreateAssetMenu(menuName = "WARDRAFT/Attachment Library", fileName = "AttachmentLibrary")]
public class AttachmentLibrary : ScriptableObject // TypeDefIndex: 161
{
	// Fields
	public List<AttachmentLibrary.Entry> prefabs; // 0x18
	[Header("Suppressed shots (derived from CC0 recordings, see Docs/licenses.md)")]
	public AudioClip[] suppressedPistol; // 0x20
	public AudioClip[] suppressedRifle; // 0x28
	public AudioClip[] suppressedHeavy; // 0x30
	[Header("Laser")]
	public Material laserBeam; // 0x38
	public Material laserDot; // 0x40
	[Tooltip("(v2) Gun body meshes with the gun's own built-in muzzle device cut off: used only while a muzzle attachment is mounted (the attachment replaces it, like on the real gun). Built in the editor.")]
	public List<AttachmentLibrary.StripEntry> muzzleStripped; // 0x48
	[Tooltip("(2026-11-17, no double sights) Gun meshes with the iron sights that would sit in the view through an optic folded flat: used only while an optic is mounted. Built in the editor (AttachmentBuilder.BuildIronsFolded).")]
	public List<AttachmentLibrary.IronsEntry> ironsFolded; // 0x50
	[Header("Station hologram")]
	public Material hologram; // 0x58
	[Tooltip("(v4) The station hologram's FITTED touch shape: per mesh (gun parts, stripped bodies, attachments), a few boxes in the mesh's own space that follow its real surface (slabs along the mesh, split where there is empty space, e.g. under a barrel). Built by Tools > WARDRAFT > Guns > Build Hologram Touch Shapes (also run by the plane builder's station step): mesh data isn't readable on the device.")]
	public List<AttachmentLibrary.TouchShape> touchShapes; // 0x60
	private Dictionary<Mesh, Bounds[]> touchMap; // 0x68
	private static AttachmentLibrary cached; // 0x0
	[Tooltip("(v2) Per-gun suppressed shots: that gun's own shot processed (crack cut, muffled, short tail) + its action.")]
	public List<AttachmentLibrary.SuppressedSet> suppressedPerGun; // 0x70

	// Methods

	public Mesh Stripped(string gun, string part)
	{
		Il2CppObject *pIVar1;
		bool bVar2;
		Il2CppClass *pIVar3;
		System_Collections_Generic_List_Enumerator_T__o SStack_48;

		SStack_48._list = 0x0;
		SStack_48._index = 0;
		SStack_48._version = 0;
		SStack_48._current = 0x0;
		System_Collections_Generic_List<object>.GetEnumerator(&SStack_48,this.muzzleStripped,  Method_System_Collections_Generic_List<AttachmentLibrary_StripEntry>_GetEnumerator__);
		do {
			bVar2 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_48,  Method_System_Collections_Generic_List_Enumerator<AttachmentLibrary_StripEntry>_MoveNext__);
			pIVar1 = SStack_48._current;
			if (!bVar2) {
				pIVar3 = 0x0;
				goto LAB_028d2fbc;
			}
		} while (((SStack_48._current == null) || (bVar2 = System_String.op_Equality(SStack_48._current[1].klass,gun), !bVar2)) || (bVar2 = System_String.op_Equality(pIVar1[1].monitor,part), !bVar2));
		pIVar3 = pIVar1[2].klass;
		LAB_028d2fbc:
		System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_48,  Method_System_Collections_Generic_List_Enumerator<AttachmentLibrary_StripEntry>_Dispose__);
		return pIVar3;
	}

	public AttachmentLibrary.IronsEntry Irons(string gun, string part)
	{
		bool bVar1;
		Wardraft_Weapons_Attachments_AttachmentLibrary_IronsEntry_o *pWVar2;
		System_Collections_Generic_List_Enumerator_T__o SStack_48;

		SStack_48._list = 0x0;
		SStack_48._index = 0;
		SStack_48._version = 0;
		SStack_48._current = 0x0;
		if (this.ironsFolded == null)
		{
			ThrowNullReferenceException();
		}
		System_Collections_Generic_List<object>.GetEnumerator(&SStack_48,this.ironsFolded,  Method_System_Collections_Generic_List<AttachmentLibrary_IronsEntry>_GetEnumerator__);
		do {
			bVar1 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_48,  Method_System_Collections_Generic_List_Enumerator<AttachmentLibrary_IronsEntry>_MoveNext__);
			pWVar2 = SStack_48._current;
			if (!bVar1) {
				pWVar2 = 0x0;
				break;
			}
		} while (((SStack_48._current == null) || (bVar1 = System_String.op_Equality(*(System_String_o **)((long)SStack_48._current + 0x10),gun), !bVar1)) || (bVar1 = System_String.op_Equality(*(System_String_o **)((long)pWVar2 + 0x18),part), !bVar1));
		System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_48,  Method_System_Collections_Generic_List_Enumerator<AttachmentLibrary_IronsEntry>_Dispose__);
		return pWVar2;
	}

	public Bounds[] TouchBoxes(Mesh m)
	{
		Il2CppObject *pIVar1;
		bool bVar2;
		System_Collections_Generic_Dictionary_Mesh__Bounds____o *pSVar3;
		UnityEngine_Bounds_array *pUVar4;
		Il2CppObject *value;
		System_Collections_Generic_Dictionary_Mesh__Bounds____o **ppSVar5;
		Il2CppClass *x;
		System_Collections_Generic_List_Enumerator_T__o SStack_78;
		System_Collections_Generic_List_Enumerator_T__o SStack_60;
		UnityEngine_Bounds_array *pUStack_48;

		SStack_60._current = 0x0;
		pUStack_48 = 0x0;
		SStack_60._list = 0x0;
		SStack_60._index = 0;
		SStack_60._version = 0;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Equality(m,null);
		pUVar4 = 0x0;
		if (!bVar2) {
			ppSVar5 = &this.touchMap;
			pSVar3 = *ppSVar5;
			if (pSVar3 == null) {
				pSVar3 =  func_0x02600c80(System_Collections_Generic_Dictionary<Mesh,_Bounds[]>_TypeInfo);
				System_Collections_Generic_Dictionary<object,_object>.ctor(pSVar3,  Method_System_Collections_Generic_Dictionary<Mesh,_Bounds[]>__ctor__);
				this.touchMap = pSVar3;
				func_0x026009b8(ppSVar5,pSVar3);
				if (this.touchShapes == null) {
		LAB_028d33e0:
					ThrowNullReferenceException();
				}
				System_Collections_Generic_List<object>.GetEnumerator(&SStack_78,this.touchShapes,  Method_System_Collections_Generic_List<AttachmentLibrary_TouchShape>_GetEnumerator__);
				SStack_60._index = SStack_78._index;
				SStack_60._version = SStack_78._version;
				SStack_60._list = SStack_78._list;
				SStack_60._current = SStack_78._current;
				while (bVar2 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_60,  Method_System_Collections_Generic_List_Enumerator<AttachmentLibrary_TouchShape>_MoveNext__), pIVar1 = SStack_60._current, bVar2) {
					if (SStack_60._current != null) {
						x = SStack_60._current[1].klass;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar2 = UnityEngine_Object.op_Inequality(x,null);
						if ((bVar2) && (value = pIVar1[1].monitor, value != null)) {
							System_Collections_Generic_Dictionary<object,_object>.set_Item(*ppSVar5, pIVar1[1].klass,value,  Method_System_Collections_Generic_Dictionary<Mesh,_Bounds[]>_set_Item__);
						}
					}
				}
				System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_60,  Method_System_Collections_Generic_List_Enumerator<AttachmentLibrary_TouchShape>_Dispose__);
				pSVar3 = *ppSVar5;
				if (pSVar3 == null) goto LAB_028d33e0;
			}
			bVar2 = System_Collections_Generic_Dictionary<object,_object>.TryGetValue(pSVar3, m,(Il2CppObject **)&pUStack_48,  Method_System_Collections_Generic_Dictionary<Mesh,_Bounds[]>_TryGetValue__);
			pUVar4 = pUStack_48;
			if (!bVar2) {
				pUVar4 = 0x0;
			}
		}
		return pUVar4;
	}

	public void ResetTouchCache()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		System_Collections_Generic_Dictionary_Mesh__Bounds____o **ppSVar4;

		ppSVar4 = &this.touchMap;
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

	public static AttachmentLibrary Get()
	{
		bool bVar1;
		Wardraft_Weapons_Attachments_AttachmentLibrary_o *pWVar2;

		pWVar2 = Wardraft_Weapons_Attachments_AttachmentLibrary.cached;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(pWVar2,null);
		if (bVar1) {
			pWVar2 =  UnityEngine_Resources.Load<object>("AttachmentLibrary", Method_UnityEngine_Resources_Load<AttachmentLibrary>__);
			Wardraft_Weapons_Attachments_AttachmentLibrary.cached = pWVar2;
			func_0x026009b8(Wardraft_Weapons_Attachments_AttachmentLibrary_TypeInfo.static_fields,pWVar2);
		}
		return Wardraft_Weapons_Attachments_AttachmentLibrary.cached;
	}

	public GameObject Prefab(AttachmentId id, string variant)
	{
		System_String_o *a;
		System_String_o *b;
		Il2CppObject *pIVar1;
		bool bVar2;
		Il2CppClass *x;
		Il2CppClass *x_00;
		System_Collections_Generic_List_Enumerator_T__o SStack_88;
		System_Collections_Generic_List_Enumerator_T__o SStack_70;

		SStack_70._list = 0x0;
		SStack_70._index = 0;
		SStack_70._version = 0;
		SStack_70._current = 0x0;
		System_Collections_Generic_List<object>.GetEnumerator(&SStack_88,this.prefabs,  Method_System_Collections_Generic_List<AttachmentLibrary_Entry>_GetEnumerator__);
		x = 0x0;
		SStack_70._index = SStack_88._index;
		SStack_70._version = SStack_88._version;
		SStack_70._list = SStack_88._list;
		SStack_70._current = SStack_88._current;
		do {
			do {
				do {
					bVar2 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_70,  Method_System_Collections_Generic_List_Enumerator<AttachmentLibrary_Entry>_MoveNext__);
					pIVar1 = SStack_70._current;
					if (!bVar2) {
		LAB_028d36cc:
						System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_70,  Method_System_Collections_Generic_List_Enumerator<AttachmentLibrary_Entry>_Dispose__);
						return x;
					}
				} while ((SStack_70._current == null) || (*(byte *)&SStack_70._current[1].klass != id));
				x_00 = SStack_70._current[2].klass;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Object.op_Equality(x_00,null);
			} while (bVar2);
			a = "";
			if (pIVar1[1].monitor != null) {
				a = pIVar1[1].monitor;
			}
			b = "";
			if (variant != null) {
				b = variant;
			}
			bVar2 = System_String.Equals(a,b,5);
			if (bVar2) {
				x = pIVar1[2].klass;
				goto LAB_028d36cc;
			}
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Equality(x,null);
			if (bVar2) {
				x = pIVar1[2].klass;
			}
		} while( true );
	}

	public AudioClip[] SuppressedFor(string gunData, GunClass k)
	{
		Il2CppObject *pIVar1;
		bool bVar2;
		System_String_o *b;
		UnityEngine_AudioClip_array **ppUVar3;
		UnityEngine_AudioClip_array *pUVar4;
		System_Collections_Generic_List_Enumerator_T__o SStack_58;

		SStack_58._list = 0x0;
		SStack_58._index = 0;
		SStack_58._version = 0;
		SStack_58._current = 0x0;
		b = Wardraft_Weapons_GunData.BaseName(gunData);
		if (this.suppressedPerGun != null) {
			System_Collections_Generic_List<object>.GetEnumerator(&SStack_58,this.suppressedPerGun,  Method_System_Collections_Generic_List<AttachmentLibrary_SuppressedSet>_GetEnumerator__);
			do {
				bVar2 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_58,  Method_System_Collections_Generic_List_Enumerator<AttachmentLibrary_SuppressedSet>_MoveNext__);
				pIVar1 = SStack_58._current;
				if (!bVar2) {
					System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_58,  Method_System_Collections_Generic_List_Enumerator<AttachmentLibrary_SuppressedSet>_Dispose__);
					if (k - 2U < 3) {
						ppUVar3 = &this.suppressedRifle;
					}
					else if (k == 5) {
						ppUVar3 = &this.suppressedHeavy;
					}
					else {
						ppUVar3 = &this.suppressedPistol;
					}
					return *ppUVar3;
				}
			} while ((((SStack_58._current == null) || (bVar2 = System_String.op_Equality(SStack_58._current[1].klass,b), !bVar2)) || (pUVar4 = pIVar1[1].monitor, pUVar4 == null)) || (pUVar4.Length == 0));
			System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_58,  Method_System_Collections_Generic_List_Enumerator<AttachmentLibrary_SuppressedSet>_Dispose__);
			return pUVar4;
		}
		ThrowNullReferenceException();
	}

	public AudioClip[] SuppressedFor(GunClass k)
	{
		UnityEngine_AudioClip_array **ppUVar1;

		if (k - 2U < 3) {
			ppUVar1 = &this.suppressedRifle;
		}
		else if (k == 5) {
			ppUVar1 = &this.suppressedHeavy;
		}
		else {
			ppUVar1 = &this.suppressedPistol;
		}
		return *ppUVar1;
	}

	public void .ctor()
	{
		System_Collections_Generic_List_AttachmentLibrary_Entry__o *__this_00;
		System_Collections_Generic_List_AttachmentLibrary_StripEntry__o *__this_01;
		System_Collections_Generic_List_AttachmentLibrary_IronsEntry__o *__this_02;
		System_Collections_Generic_List_AttachmentLibrary_TouchShape__o *__this_03;
		System_Collections_Generic_List_AttachmentLibrary_SuppressedSet__o *__this_04;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(System_Collections_Generic_List<AttachmentLibrary_Entry>_TypeInfo, method);
		System_Collections_Generic_List<object>.ctor(__this_00,  Method_System_Collections_Generic_List<AttachmentLibrary_Entry>__ctor__);
		this.prefabs = __this_00;
		func_0x026009b8(&this.prefabs,__this_00);
		__this_01 =  func_0x02600c80(System_Collections_Generic_List<AttachmentLibrary_StripEntry>_TypeInfo);
		System_Collections_Generic_List<object>.ctor(__this_01,  Method_System_Collections_Generic_List<AttachmentLibrary_StripEntry>__ctor__);
		this.muzzleStripped = __this_01;
		func_0x026009b8(&this.muzzleStripped,__this_01);
		__this_02 =  func_0x02600c80(System_Collections_Generic_List<AttachmentLibrary_IronsEntry>_TypeInfo);
		System_Collections_Generic_List<object>.ctor(__this_02,  Method_System_Collections_Generic_List<AttachmentLibrary_IronsEntry>__ctor__);
		this.ironsFolded = __this_02;
		func_0x026009b8(&this.ironsFolded,__this_02);
		__this_03 =  func_0x02600c80(System_Collections_Generic_List<AttachmentLibrary_TouchShape>_TypeInfo);
		System_Collections_Generic_List<object>.ctor(__this_03,  Method_System_Collections_Generic_List<AttachmentLibrary_TouchShape>__ctor__);
		this.touchShapes = __this_03;
		func_0x026009b8(&this.touchShapes,__this_03);
		__this_04 =  func_0x02600c80(System_Collections_Generic_List<AttachmentLibrary_SuppressedSet>_TypeInfo);
		System_Collections_Generic_List<object>.ctor(__this_04,  Method_System_Collections_Generic_List<AttachmentLibrary_SuppressedSet>__ctor__);
		this.suppressedPerGun = __this_04;
		func_0x026009b8(&this.suppressedPerGun,__this_04);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		System_Object.ctor(this);
		if (pcRam0000000005e1af20 == (code *)0x0) {
			pcRam0000000005e1af20 = (code *)func_0x026009d0(&UNK_0118d55e /* constant table: int[] {1953066581, 1735279993, 778399337, 1769104211} */);
		}
		(*pcRam0000000005e1af20)(this);
		return;
	}
}

