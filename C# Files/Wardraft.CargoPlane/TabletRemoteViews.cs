// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
private sealed class TabletRemoteViews.View // TypeDefIndex: 360
{
	// Fields
	public GameObject go; // 0x10
	public MeshRenderer body; // 0x18
	public MeshRenderer screen; // 0x20
	public Transform hand; // 0x28
	public TabletState shown; // 0x30
	public float fxStart; // 0x34
	public bool fading; // 0x38
	public byte lastFx; // 0x39

	// Methods

	public void .ctor()
	{
		this.shown = 0xff;
		this.fxStart = -10.0;
		return;
	}
}

// Namespace: Wardraft.CargoPlane
public sealed class TabletRemoteViews : MonoBehaviour // TypeDefIndex: 361
{
	// Fields
	public Mesh bodyMesh; // 0x20
	public Mesh screenMesh; // 0x28
	public Material bodyMaterial; // 0x30
	public Material screenMaterial; // 0x38
	public Material dissolveMaterial; // 0x40
	[Tooltip("The Grabbable's snap frames in tablet space (right hand / left hand).")]
	public Vector3 rightSnapPos; // 0x48
	[Tooltip("The Grabbable's snap frames in tablet space (right hand / left hand).")]
	public Vector3 leftSnapPos; // 0x54
	public Quaternion rightSnapRot; // 0x60
	public Quaternion leftSnapRot; // 0x70
	public float dissolveSeconds; // 0x80
	private readonly Dictionary<int, TabletRemoteViews.View> views; // 0x88
	private readonly List<int> gone; // 0x90
	private MaterialPropertyBlock mpb; // 0x98
	private int shownVersion; // 0xA0
	private float nextHandCheck; // 0xA4
	private static readonly int ProgressId; // 0x0

	// Methods

	private void Awake()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		UnityEngine_MaterialPropertyBlock_o *__this_00;
		MethodInfo *extraout_x1;
		UnityEngine_MaterialPropertyBlock_o **ppUVar4;

		__this_00 =  func_0x02600c80(UnityEngine_MaterialPropertyBlock_TypeInfo,method);
		UnityEngine_MaterialPropertyBlock.ctor(__this_00);
		ppUVar4 = &this.mpb;
		*ppUVar4 = __this_00;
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

	private void OnDisable()
	{
		Il2CppObject *pIVar1;
		bool bVar2;
		System_Collections_Generic_Dictionary_ValueCollection_TKey__TValue__o *__this_00;
		Il2CppClass *pIVar3;
		System_Collections_Generic_Dictionary_ValueCollection_Enumerator_TKey__TValue__o SStack_78;
		System_Collections_Generic_Dictionary_ValueCollection_Enumerator_TKey__TValue__o SStack_60;

		SStack_60._dictionary = 0x0;
		SStack_60._index = 0;
		SStack_60._version = 0;
		SStack_60._currentValue = 0x0;
		if ((this.views != null) && (__this_00 = System_Collections_Generic_Dictionary<int,_object>.get_Values( this.views,  Method_System_Collections_Generic_Dictionary<int,_TabletRemoteViews_View>_get_Values__), __this_00 != null))
		{
			System_Collections_Generic_Dictionary_ValueCollection<int,_object>.GetEnumerator(&SStack_78,__this_00,  Method_System_Collections_Generic_Dictionary_ValueCollection<int,_TabletRemoteViews_View>_GetEnumerator__);
			SStack_60._index = SStack_78._index;
			SStack_60._version = SStack_78._version;
			SStack_60._dictionary = SStack_78._dictionary;
			SStack_60._currentValue = SStack_78._currentValue;
			while( true ) {
				bVar2 = System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_object>.MoveNext(&SStack_60,  Method_System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_TabletRemoteViews_View>_MoveNext__);
				pIVar1 = SStack_60._currentValue;
				if (!bVar2) break;
				pIVar3 = SStack_60._currentValue[1].klass;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Object.op_Inequality(pIVar3,null);
				if (bVar2) {
					pIVar3 = pIVar1[1].klass;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					UnityEngine_Object.Destroy(pIVar3);
				}
			}
			System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_object>.Dispose(&SStack_60,  Method_System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_TabletRemoteViews_View>_Dispose__);
			if (this.views != null) {
				System_Collections_Generic_Dictionary<int,_object>.Clear(this.views,  Method_System_Collections_Generic_Dictionary<int,_TabletRemoteViews_View>_Clear__);
				this.shownVersion = -1;
				return;
			}
		}
		ThrowNullReferenceException();
	}

	private void Update()
	{
		long lVar1;
		long lVar2;
		long lVar3;
		uint uVar4;
		undefined1 uVar5;
		undefined8 uVar6;
		undefined8 uVar7;
		int iVar8;
		UnityEngine_MeshRenderer_o *pUVar9;
		byte bVar10;
		UnityEngine_MeshRenderer_o *pUVar11;
		float fVar12;
		float fVar13;
		float fVar14;
		undefined8 uVar15;
		bool bVar16;
		System_Collections_Generic_Dictionary_int__TabletSync_Remote__o *pSVar17;
		Il2CppObject *pIVar18;
		Wardraft_CargoPlane_TabletRemoteViews_View_c *__this_00;
		UnityEngine_GameObject_o *pUVar19;
		UnityEngine_Transform_o *pUVar20;
		UnityEngine_Transform_o *pUVar21;
		UnityEngine_Transform_o **ppUVar22;
		undefined8 *puVar23;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *pMVar24;
		System_Collections_Generic_List_int__o *pSVar25;
		System_Int32_array *pSVar26;
		long lVar27;
		ulong uVar28;
		int *piVar29;
		Wardraft_CargoPlane_IPlaneTransport_o *pWVar30;
		Il2CppClass *pIVar31;
		UnityEngine_Object_o *x;
		uint uVar32;
		float fVar33;
		float fVar34;
		float fVar35;
		float fVar36;
		float fVar37;
		UnityEngine_Vector3_o position;
		UnityEngine_Vector3_o UVar38;
		UnityEngine_Vector3_o value;
		UnityEngine_Quaternion_o UVar39;
		UnityEngine_Quaternion_o rotation;
		UnityEngine_Quaternion_o b;
		System_Collections_Generic_Dictionary_Enumerator_TKey__TValue__o aSStack_1b8 [2];
		undefined1 auStack_158 [16];
		UnityEngine_GameObject_o *pUStack_148;
		undefined8 uStack_140;
		UnityEngine_MeshRenderer_o *pUStack_138;
		float fStack_130;
		float fStack_12c;
		float fStack_128;
		float fStack_124;
		undefined8 uStack_120;
		undefined8 uStack_118;
		undefined8 uStack_110;
		undefined8 uStack_108;
		undefined8 uStack_100;
		undefined8 uStack_f8;
		undefined1 auStack_f0 [16];
		Il2CppObject *pIStack_e0;
		System_Collections_Generic_Dictionary_Enumerator_TKey__TValue__o SStack_d0;

		SStack_d0._getEnumeratorRetType = 0;
		SStack_d0._36_4_ = 0;
		auStack_f0._0_8_ = 0x0;
		auStack_f0._8_4_ = 0;
		auStack_f0._12_4_ = 0;
		pIStack_e0 = 0x0;
		SStack_d0._version = 0;
		SStack_d0._index = 0;
		SStack_d0._dictionary = 0x0;
		SStack_d0._current.value = 0x0;
		SStack_d0._current.key = 0x0;
		uStack_108 = 0;
		uStack_110 = 0;
		uStack_f8 = 0;
		uStack_100 = 0;
		fStack_128 = 0.0;
		fStack_124 = 0.0;
		fStack_130 = 0.0;
		fStack_12c = 0.0;
		uStack_118 = 0;
		uStack_120._0_1_ = false;
		uStack_120._1_1_ = 0;
		uStack_120._2_6_ = 0;
		pUStack_148 = 0x0;
		auStack_158._8_8_ = (void *)0x0;
		pUStack_138 = 0x0;
		uStack_140 = 0x0;
		auStack_158._0_8_ = 0x0;
		pWVar30 = Wardraft_CargoPlane_PlaneEvents.Transport;
		if ((Wardraft_CargoPlane_TabletSync_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_TabletSync_TypeInfo,method);
			method = extraout_x1_00;
		}
		if ((Wardraft_CargoPlane_TabletSync_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_TabletSync_TypeInfo,method);
			method = extraout_x1_02;
		}
		if (Wardraft_CargoPlane_TabletSync._Version_k__BackingField != this.shownVersion) {
			if ((Wardraft_CargoPlane_TabletSync_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_CargoPlane_TabletSync_TypeInfo,method);
			}
			if ((Wardraft_CargoPlane_TabletSync_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar25 = this.gone;
			this.shownVersion = Wardraft_CargoPlane_TabletSync._Version_k__BackingField;
			if (pSVar25 == null) goto LAB_027031f4;
			pSVar25._size = 0;
			pSVar25._version = pSVar25._version + 1;
			if (this.views == null) goto LAB_027031f4;
			System_Collections_Generic_Dictionary<int,_object>.GetEnumerator(aSStack_1b8,this.views,  Method_System_Collections_Generic_Dictionary<int,_TabletRemoteViews_View>_GetEnumerator__);
			SStack_d0._version = aSStack_1b8[0]._version;
			SStack_d0._index = aSStack_1b8[0]._index;
			SStack_d0._dictionary = aSStack_1b8[0]._dictionary;
			SStack_d0._current.value = aSStack_1b8[0]._current.value;
			SStack_d0._current.key = aSStack_1b8[0]._current.key;
			SStack_d0._getEnumeratorRetType = aSStack_1b8[0]._getEnumeratorRetType;
			SStack_d0._36_4_ = aSStack_1b8[0]._36_4_;
			while (bVar16 = System_Collections_Generic_Dictionary_Enumerator<int,_object>.MoveNext(&SStack_d0,  Method_System_Collections_Generic_Dictionary_Enumerator<int,_TabletRemoteViews_View>_MoveNext__), bVar16) {
				iVar8 = (int)SStack_d0._current.key;
				if ((Wardraft_CargoPlane_TabletSync_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar17 = Wardraft_CargoPlane_TabletSync.Remotes;
				bVar16 = System_Collections_Generic_Dictionary<int,_TabletSync_Remote>.ContainsKey(pSVar17,iVar8,  Method_System_Collections_Generic_Dictionary<int,_TabletSync_Remote>_ContainsKey__);
				pMVar24 = Method_System_Collections_Generic_List<int>_Add__;
				if (!bVar16) {
					pSVar25 = this.gone;
					pSVar26 = pSVar25._items;
					pSVar25._version = pSVar25._version + 1;
					uVar4 = pSVar25._size;
					if (uVar4 < (uint)pSVar26.Length) {
						pSVar25._size = uVar4 + 1;
						pSVar26[(int)uVar4] = iVar8;
					}
					else {
						System_Collections_Generic_List<int>.AddWithResize(pSVar25,iVar8, *(MethodInfo_34F3304 **)(*(long *)(*(long *)(pMVar24 + 0x20) + 0xc0) + 0x70));
					}
				}
			}
			System_Collections_Generic_Dictionary_Enumerator<int,_object>.Dispose(&SStack_d0,  Method_System_Collections_Generic_Dictionary_Enumerator<int,_TabletRemoteViews_View>_Dispose__);
			if (this.gone == null) goto LAB_027031f4;
			System_Collections_Generic_List<int>.GetEnumerator(aSStack_1b8,this.gone, Method_System_Collections_Generic_List<int>_GetEnumerator__);
			auStack_f0._8_4_ = aSStack_1b8[0]._version;
			auStack_f0._12_4_ = aSStack_1b8[0]._index;
			auStack_f0._0_8_ = aSStack_1b8[0]._dictionary;
			pIStack_e0 = aSStack_1b8[0]._current.key;
			while (bVar16 = System_Collections_Generic_List_Enumerator<int>.MoveNext(auStack_f0,  Method_System_Collections_Generic_List_Enumerator<int>_MoveNext__), bVar16) {
				iVar8 = (int)pIStack_e0;
				pIVar18 = System_Collections_Generic_Dictionary<int,_object>.get_Item(this.views, (int)pIStack_e0,  Method_System_Collections_Generic_Dictionary<int,_TabletRemoteViews_View>_get_Item__);
				pIVar31 = pIVar18[1].klass;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar16 = UnityEngine_Object.op_Inequality(pIVar31,null);
				if (bVar16) {
					pIVar18 = System_Collections_Generic_Dictionary<int,_object>.get_Item(this.views, iVar8, Method_System_Collections_Generic_Dictionary<int,_TabletRemoteViews_View>_get_Item__);
					pIVar31 = pIVar18[1].klass;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					UnityEngine_Object.Destroy(pIVar31);
				}
				System_Collections_Generic_Dictionary<int,_object>.Remove(this.views,iVar8,  Method_System_Collections_Generic_Dictionary<int,_TabletRemoteViews_View>_Remove__);
			}
			System_Collections_Generic_List_Enumerator<int>.Dispose(auStack_f0,  Method_System_Collections_Generic_List_Enumerator<int>_Dispose__);
		}
		fVar33 = UnityEngine_Time.get_unscaledTime();
		fVar37 = this.nextHandCheck;
		if (fVar37 <= fVar33) {
			fVar34 = UnityEngine_Time.get_unscaledTime();
			this.nextHandCheck = fVar34 + 0.5;
		}
		if ((Wardraft_CargoPlane_TabletSync_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar17 = Wardraft_CargoPlane_TabletSync.Remotes;
		if (pSVar17 != null) {
			System_Collections_Generic_Dictionary<int,_TabletSync_Remote>.GetEnumerator(aSStack_1b8,pSVar17,  Method_System_Collections_Generic_Dictionary<int,_TabletSync_Remote>_GetEnumerator__);
			func_0x05699ae0(auStack_158 + 8,aSStack_1b8,0x60);
		LAB_02702ab0:
			bVar16 = System_Collections_Generic_Dictionary_Enumerator<int,_TabletSync_Remote>.MoveNext( (auStack_158 + 8),  Method_System_Collections_Generic_Dictionary_Enumerator<int,_TabletSync_Remote>_MoveNext__);
			uVar6 = uStack_100;
			uVar15 = uStack_118;
			uVar7 = uStack_120;
			fVar14 = fStack_124;
			fVar13 = fStack_128;
			fVar12 = fStack_12c;
			fVar34 = fStack_130;
			pUVar11 = pUStack_138;
			pUVar9 = uStack_140;
			if (!bVar16) {
				System_Collections_Generic_Dictionary_Enumerator<int,_TabletSync_Remote>.Dispose( (auStack_158 + 8),  Method_System_Collections_Generic_Dictionary_Enumerator<int,_TabletSync_Remote>_Dispose__);
				return;
			}
			iVar8 = (int)uStack_140;
			bVar10 = uStack_140._4_1_;
			UVar39.z = (float)(undefined4)uStack_108;
			UVar39.w = (float)uStack_108._4_4_;
			UVar39.x = (float)(undefined4)uStack_110;
			UVar39.y = (float)uStack_110._4_4_;
			fVar36 = (float)uStack_100;
			uVar4 = uStack_100._4_4_;
			__this_00 = auStack_158;
			bVar16 = System_Collections_Generic_Dictionary<int,_object>.TryGetValue(this.views, (int)uStack_140,(Il2CppObject **)__this_00,  Method_System_Collections_Generic_Dictionary<int,_TabletRemoteViews_View>_TryGetValue__);
			uVar32 = (uint)bVar10;
			uVar5 = (undefined1)((ulong)uVar6 >> 0x20);
			if (!bVar16) goto code_r0x02702b1c;
			goto LAB_02702b6c;
		}
		LAB_027031f4:
		ThrowNullReferenceException();
		code_r0x02702b1c:
		if (uVar32 == 0) goto LAB_02702ab0;
		__this_00 =  func_0x02600c80(Wardraft_CargoPlane_TabletRemoteViews_View_TypeInfo);
		*(undefined1 *)&(__this_00._1).this_arg.data = 0xff;
		*(undefined4 *)((long)&(__this_00._1).this_arg.data + 4) = 0xc1200000;
		System_Object.ctor(__this_00);
		*(undefined1 *)((long)&(__this_00._1).this_arg.bits + 1) = uVar5;
		auStack_158._0_8_ = __this_00;
		if (this.views == null)
		{
			ThrowNullReferenceException();
		}
		System_Collections_Generic_Dictionary<int,_object>.set_Item(this.views,iVar8, __this_00,  Method_System_Collections_Generic_Dictionary<int,_TabletRemoteViews_View>_set_Item__);
		LAB_02702b6c:
		if ((uint)*(byte *)((long)&(((Il2CppClass_1 *)auStack_158._0_8_).this_arg).bits + 1) == (uVar4 & 0xff)) {
		LAB_02702bf0:
		}
		else {
			*(undefined1 *)((long)&(((Il2CppClass_1 *)auStack_158._0_8_).this_arg).bits + 1) = uVar5;
			x = ((Il2CppClass_1 *)auStack_158._0_8_).name;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			__this_00 = 0x0;
			bVar16 = UnityEngine_Object.op_Inequality(x,null);
			if (!bVar16) goto LAB_02702bf0;
			pUVar19 = ((Il2CppClass_1 *)auStack_158._0_8_).name;
			bVar16 = UnityEngine_GameObject.get_activeSelf(pUVar19);
			uVar6 = auStack_158._0_8_;
			if (!bVar16) goto LAB_02702bf0;
			fVar35 = UnityEngine_Time.get_time();
			*(float *)((long)&(((Il2CppClass_1 *)uVar6).this_arg).data + 4) = fVar35;
			*(undefined1 *)&(((Il2CppClass_1 *)auStack_158._0_8_).this_arg).bits = 1;
		}
		uVar6 = auStack_158._0_8_;
		if (*(bool *)&(((Il2CppClass_1 *)auStack_158._0_8_).this_arg).bits != false) {
			Wardraft_CargoPlane_TabletRemoteViews.Fade(this,auStack_158._0_8_, __this_00);
			goto LAB_02702ab0;
		}
		if (uVar32 - 1 < 2) {
			if (*(byte *)&(((Il2CppClass_1 *)auStack_158._0_8_).this_arg).data == uVar32) {
				pUVar20 = *(UnityEngine_Transform_o **)&(((Il2CppClass_1 *)auStack_158._0_8_).byval_arg).bits;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar16 = UnityEngine_Object.op_Equality(pUVar20,null);
			}
			else {
				bVar16 = true;
			}
			if (bVar16 == false && fVar33 < fVar37) goto LAB_02702ab0;
			if (pWVar30 == null) {
				pUVar20 = 0x0;
			}
			else {
				lVar27 = *(long *)pWVar30;
				uVar28 = (ulong)*(ushort *)(lVar27 + 0x12e);
				if (uVar28 != 0) {
					piVar29 = (int *)(*(long *)(lVar27 + 0xb0) + 8);
					do {
						if (*(Wardraft_CargoPlane_IPlaneTransport_c **)(piVar29 + -2) == Wardraft_CargoPlane_IPlaneTransport_TypeInfo) {
							puVar23 = (undefined8 *)(lVar27 + (long)(*piVar29 + 6) * 0x10 + 0x138);
							goto LAB_02702ee0;
						}
						uVar28 = uVar28 - 1;
						piVar29 = piVar29 + 4;
					} while (uVar28 != 0);
				}
				puVar23 = (undefined8 *) func_0x025e35b8(pWVar30,Wardraft_CargoPlane_IPlaneTransport_TypeInfo,6);
		LAB_02702ee0:
				pUVar20 =  (*(code *)*puVar23)(pWVar30,(ulong)pUVar9 & 0xffffffff,uVar32 == 1,puVar23[1]);
			}
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pMVar24 = 0x0;
			bVar16 = UnityEngine_Object.op_Equality(pUVar20,null);
			uVar7 = auStack_158._0_8_;
			if (bVar16) {
				if ((Wardraft_CargoPlane_TabletRemoteViews_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_CargoPlane_TabletRemoteViews.Show(uVar7,false,pMVar24);
				goto LAB_02702ab0;
			}
			Wardraft_CargoPlane_TabletRemoteViews.Ensure(this,auStack_158._0_8_,pMVar24);
			pUVar21 = *(UnityEngine_Transform_o **)&(((Il2CppClass_1 *)auStack_158._0_8_).byval_arg).bits;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar16 = UnityEngine_Object.op_Inequality(pUVar21,pUVar20);
			if (!bVar16) {
				pUVar19 = ((Il2CppClass_1 *)auStack_158._0_8_).name;
				pUVar21 = UnityEngine_GameObject.get_transform(pUVar19);
				pUVar21 = UnityEngine_Transform.get_parent(pUVar21);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pMVar24 = 0x0;
				bVar16 = UnityEngine_Object.op_Inequality(pUVar21,pUVar20);
				if (!bVar16) {
					if (*(byte *)&(((Il2CppClass_1 *)auStack_158._0_8_).this_arg).data == uVar32) goto LAB_02703144;
				}
			}
			ppUVar22 = (UnityEngine_Transform_o **)&(((Il2CppClass_1 *)auStack_158._0_8_).byval_arg).bits;
			*ppUVar22 = pUVar20;
			func_0x026009b8(ppUVar22,pUVar20);
			pUVar19 = ((Il2CppClass_1 *)auStack_158._0_8_).name;
			pUVar21 = UnityEngine_GameObject.get_transform(pUVar19);
			pMVar24 = 0x0;
			UnityEngine_Transform.SetParent(pUVar21,pUVar20,false);
			bVar16 = uVar32 != 1;
			lVar27 = 0x7c;
			if (bVar16) {
				lVar27 = 0x6c;
			}
			lVar1 = 0x78;
			if (bVar16) {
				lVar1 = 0x68;
			}
			lVar2 = 0x74;
			if (bVar16) {
				lVar2 = 100;
			}
			lVar3 = 0x70;
			if (bVar16) {
				lVar3 = 0x60;
			}
			rotation.x = *(undefined4 *)((long)&this.klass + lVar3);
			rotation.y = *(undefined4 *)((long)&this.klass + lVar2);
			rotation.z = *(undefined4 *)((long)&this.klass + lVar1);
			rotation.w = *(undefined4 *)((long)&this.klass + lVar27);
			UVar39 = UnityEngine_Quaternion.Inverse(rotation);
			pUVar19 = ((Il2CppClass_1 *)auStack_158._0_8_).name;
			pUVar20 = UnityEngine_GameObject.get_transform(pUVar19);
			UnityEngine_Transform.set_localRotation(pUVar20,UVar39);
			pUVar19 = ((Il2CppClass_1 *)auStack_158._0_8_).name;
			pUVar20 = UnityEngine_GameObject.get_transform(pUVar19);
			bVar16 = uVar32 != 1;
			lVar27 = 0x5c;
			if (bVar16) {
				lVar27 = 0x50;
			}
			lVar1 = 0x58;
			if (bVar16) {
				lVar1 = 0x4c;
			}
			lVar2 = 0x54;
			if (bVar16) {
				lVar2 = 0x48;
			}
			UVar38.x = *(undefined4 *)((long)&this.klass + lVar2);
			UVar38.y = *(undefined4 *)((long)&this.klass + lVar1);
			UVar38.z = *(float *)((long)&this.klass + lVar27);
			UVar38 = UnityEngine_Quaternion.op_Multiply(UVar39,UVar38);
			value.z = -UVar38.z;
			value.y = -UVar38.y;
			value.x = -UVar38.x;
			UnityEngine_Transform.set_localPosition(pUVar20,value);
		LAB_02703144:
			uVar7 = auStack_158._0_8_;
			*(byte *)&(((Il2CppClass_1 *)auStack_158._0_8_).this_arg).data = bVar10;
			if ((Wardraft_CargoPlane_TabletRemoteViews_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_CargoPlane_TabletRemoteViews.Show(uVar7,true,pMVar24);
			goto LAB_02702ab0;
		}
		if (uVar32 != 3) {
			if (uVar32 == 0) {
				if ((Wardraft_CargoPlane_TabletRemoteViews_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_CargoPlane_TabletRemoteViews.Show(uVar6,false,__this_00);
				*(undefined1 *)&(((Il2CppClass_1 *)auStack_158._0_8_).this_arg).data = 0;
			}
			goto LAB_02702ab0;
		}
		Wardraft_CargoPlane_TabletRemoteViews.Ensure(this,auStack_158._0_8_, __this_00);
		if (*(byte *)&(((Il2CppClass_1 *)auStack_158._0_8_).this_arg).data == 3) {
			pUVar19 = ((Il2CppClass_1 *)auStack_158._0_8_).name;
			pUVar20 = UnityEngine_GameObject.get_transform(pUVar19);
			pUVar20 = UnityEngine_Transform.get_parent(pUVar20);
			pUVar21 = UnityEngine_Component.get_transform(this);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pMVar24 = 0x0;
			bVar16 = UnityEngine_Object.op_Inequality(pUVar20,pUVar21);
			if (!bVar16) goto LAB_02702d6c;
		}
		pUVar19 = ((Il2CppClass_1 *)auStack_158._0_8_).name;
		pUVar20 = UnityEngine_GameObject.get_transform(pUVar19);
		pUVar21 = UnityEngine_Component.get_transform(this);
		pMVar24 = 0x1;
		UnityEngine_Transform.SetParent(pUVar20,pUVar21,true);
		ppUVar22 = (UnityEngine_Transform_o **)&(((Il2CppClass_1 *)auStack_158._0_8_).byval_arg).bits;
		*ppUVar22 = 0x0;
		func_0x026009b8(ppUVar22,0);
		*(byte *)&(((Il2CppClass_1 *)auStack_158._0_8_).this_arg).data = 3;
		LAB_02702d6c:
		fVar35 = UnityEngine_Time.get_time();
		fVar36 = (fVar35 - fVar36) / 0.1;
		if (fVar36 < 0.0) {
			fVar36 = 0.0;
		}
		pUVar19 = ((Il2CppClass_1 *)auStack_158._0_8_).name;
		pUVar20 = UnityEngine_GameObject.get_transform(pUVar19);
		uVar6 = uStack_118;
		uStack_118._0_4_ = (undefined4)uVar15;
		uStack_118._4_4_ = SUB84(uVar15,4);
		b.z = (float)(undefined4)uStack_118;
		b.w = (float)uStack_118._4_4_;
		b._0_8_ = uVar7;
		uStack_118 = uVar6;
		UVar39 = UnityEngine_Quaternion.Slerp(UVar39,b,fVar36);
		position.x = fVar12 + (SUB84(pUVar11,0) - fVar12) * fVar36;
		position.z = fVar14 + (fVar34 - fVar14) * fVar36;
		position.y = fVar13 + ((float)((ulong)pUVar11 >> 0x20) - fVar13) * fVar36;
		UnityEngine_Transform.SetPositionAndRotation(pUVar20,position,UVar39);
		uVar7 = auStack_158._0_8_;
		if ((Wardraft_CargoPlane_TabletRemoteViews_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_CargoPlane_TabletRemoteViews.Show(uVar7,true,pMVar24);
		goto LAB_02702ab0;
	}

	private void Fade(TabletRemoteViews.View v)
	{
		bool bVar1;
		MethodInfo *method_00;
		UnityEngine_Object_o *pUVar2;
		UnityEngine_Object_o *y;
		UnityEngine_MaterialPropertyBlock_o *__this_00;
		float fVar3;
		float fVar4;

		fVar3 = UnityEngine_Time.get_time();
		if (v == null) goto LAB_027037a4;
		pUVar2 = this.dissolveMaterial;
		fVar4 = this.dissolveSeconds;
		if (this.dissolveSeconds <= 0.05) {
			fVar4 = 0.05;
		}
		fVar4 = (fVar3 - v.fxStart) / fVar4;
		if (fVar4 < 0.0) {
			fVar4 = 0.0;
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pUVar2,null);
		if (bVar1) {
			pUVar2 = v.body;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(pUVar2,null);
			if (bVar1) {
				if (v.body == null) goto LAB_027037a4;
				pUVar2 =  UnityEngine_Renderer.get_sharedMaterial(v.body);
				y = this.dissolveMaterial;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar1 = UnityEngine_Object.op_Inequality(pUVar2,y);
				if (bVar1) {
					if (v.body == null) goto LAB_027037a4;
					UnityEngine_Renderer.set_sharedMaterial(v.body,this.dissolveMaterial);
					if (v.screen == null) goto LAB_027037a4;
					UnityEngine_Renderer.set_sharedMaterial(v.screen,this.dissolveMaterial);
				}
				__this_00 = this.mpb;
				if ((Wardraft_CargoPlane_TabletRemoteViews_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if (__this_00 == null) goto LAB_027037a4;
				UnityEngine_MaterialPropertyBlock.SetFloat(__this_00,Wardraft_CargoPlane_TabletRemoteViews.ProgressId,fVar4);
				if (v.body == null) goto LAB_027037a4;
				UnityEngine_Renderer.SetPropertyBlock(v.body,this.mpb);
				if (v.screen == null) goto LAB_027037a4;
				UnityEngine_Renderer.SetPropertyBlock(v.screen,this.mpb);
			}
		}
		if (1.0 <= fVar4) {
			v.fading = false;
			pUVar2 = v.body;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			method_00 = 0x0;
			bVar1 = UnityEngine_Object.op_Inequality(pUVar2,null);
			if (bVar1) {
				if (v.body == null) {
		LAB_027037a4:
					ThrowNullReferenceException();
				}
				UnityEngine_Renderer.set_sharedMaterial(v.body,this.bodyMaterial);
				if (v.screen == null) goto LAB_027037a4;
				UnityEngine_Renderer.set_sharedMaterial(v.screen,this.screenMaterial);
				if (v.body == null) goto LAB_027037a4;
				UnityEngine_Renderer.SetPropertyBlock(v.body,null);
				if (v.screen == null) goto LAB_027037a4;
				method_00 = 0x0;
				UnityEngine_Renderer.SetPropertyBlock(v.screen,null);
			}
			if ((Wardraft_CargoPlane_TabletRemoteViews_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_CargoPlane_TabletRemoteViews.Show(v,false,method_00);
			v.shown = 0;
		}
		return;
	}

	private static void Show(TabletRemoteViews.View v, bool on)
	{
		bool bVar1;
		UnityEngine_GameObject_o *pUVar2;
		UnityEngine_Object_o *x;

		if (v != null) {
			x = v.go;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(x,null);
			if (!bVar1) {
				return;
			}
			if (v.go != null) {
				bVar1 = UnityEngine_GameObject.get_activeSelf(v.go);
				if (bVar1 == on) {
					return;
				}
				pUVar2 = v.go;
				if (pUVar2 != null) {
					if (pcRam0000000005e1ae08 == (code *)0x0) {
						pcRam0000000005e1ae08 = (code *)func_0x026009d0(&UNK_01187218 /* constant table: int[] {1953066581, 1735279993, 778399337, 1701667143} */);
					}
					(*pcRam0000000005e1ae08)(pUVar2,on);
					return;
				}
			}
		}
		ThrowNullReferenceException();
	}

	private void Ensure(TabletRemoteViews.View v)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		UnityEngine_GameObject_o *__this_00;
		UnityEngine_GameObject_o **ppUVar4;
		UnityEngine_Object_o *x;

		if (v == null) {
			ThrowNullReferenceException(this);
		}
		ppUVar4 = &v.go;
		x = *ppUVar4;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar3) {
			return;
		}
		__this_00 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
		UnityEngine_GameObject.ctor(__this_00,"RemoteTablet");
		*ppUVar4 = __this_00;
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

	private static MeshRenderer Part(Transform parent, string name, Mesh mesh, Material m, bool probes)
	{
		UnityEngine_GameObject_o *this;
		UnityEngine_Transform_o *__this_00;
		UnityEngine_MeshFilter_o *__this_01;
		UnityEngine_Renderer_o *__this_02;

		this = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
		UnityEngine_GameObject.ctor(this,name);
		if ((this != null) && (__this_00 = UnityEngine_GameObject.get_transform(this), __this_00 != null)) {
			UnityEngine_Transform.SetParent(__this_00,parent,false);
			__this_01 =  UnityEngine_GameObject.AddComponent<object>(this, Method_UnityEngine_GameObject_AddComponent<MeshFilter>__);
			if (__this_01 != null) {
				UnityEngine_MeshFilter.set_sharedMesh(__this_01,mesh);
				__this_02 =  UnityEngine_GameObject.AddComponent<object>(this, Method_UnityEngine_GameObject_AddComponent<MeshRenderer>__);
				if (__this_02 != null) {
					UnityEngine_Renderer.set_sharedMaterial(__this_02,m);
					UnityEngine_Renderer.set_shadowCastingMode(__this_02,0);
					UnityEngine_Renderer.set_receiveShadows(__this_02,false);
					UnityEngine_Renderer.set_lightProbeUsage(__this_02,(uint)probes);
					UnityEngine_Renderer.set_reflectionProbeUsage(__this_02,0);
					return __this_02;
				}
			}
		}
		ThrowNullReferenceException();
	}

	public void .ctor()
	{
		float fVar1;
		float fVar2;
		float fVar3;
		float fVar4;
		UnityEngine_Quaternion_c *pUVar5;
		System_Collections_Generic_Dictionary_int__TabletRemoteViews_View__o *__this_00;
		System_Collections_Generic_List_int__o *__this_01;
		MethodInfo *extraout_x1;
		UnityEngine_Quaternion_StaticFields *pUVar6;

		pUVar5 = UnityEngine_Quaternion_TypeInfo;
		pUVar6 = UnityEngine_Quaternion_TypeInfo.static_fields;
		fVar1 = (pUVar6.identityQuaternion).w;
		fVar2 = (pUVar6.identityQuaternion).x;
		fVar3 = (pUVar6.identityQuaternion).y;
		(this.rightSnapRot).z = (pUVar6.identityQuaternion).z;
		(this.rightSnapRot).w = fVar1;
		(this.rightSnapRot).x = fVar2;
		(this.rightSnapRot).y = fVar3;
		pUVar6 = pUVar5.static_fields;
		fVar1 = (pUVar6.identityQuaternion).z;
		fVar2 = (pUVar6.identityQuaternion).w;
		fVar3 = (pUVar6.identityQuaternion).x;
		fVar4 = (pUVar6.identityQuaternion).y;
		this.dissolveSeconds = 0.3;
		(this.leftSnapRot).z = fVar1;
		(this.leftSnapRot).w = fVar2;
		(this.leftSnapRot).x = fVar3;
		(this.leftSnapRot).y = fVar4;
		__this_00 =  func_0x02600c80(System_Collections_Generic_Dictionary<int,_TabletRemoteViews_View>_TypeInfo);
		System_Collections_Generic_Dictionary<int,_object>.ctor(__this_00,  Method_System_Collections_Generic_Dictionary<int,_TabletRemoteViews_View>__ctor__);
		this.views = __this_00;
		func_0x026009b8(&this.views,__this_00);
		__this_01 =  func_0x02600c80(System_Collections_Generic_List<int>_TypeInfo);
		System_Collections_Generic_List<int>.ctor(__this_01,8,Method_System_Collections_Generic_List<int>__ctor__);
		this.gone = __this_01;
		func_0x026009b8(&this.gone,__this_01);
		this.shownVersion = -1;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}

	private static void .cctor()
	{
		int iVar1;

		iVar1 = UnityEngine_Shader.PropertyToID("_Progress");
		Wardraft_CargoPlane_TabletRemoteViews.ProgressId = iVar1;
		return;
	}
}

