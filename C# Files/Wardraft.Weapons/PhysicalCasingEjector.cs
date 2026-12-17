// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Weapons
public class PhysicalCasingEjector : MonoBehaviour // TypeDefIndex: 140
{
	// Fields
	[SerializeField]
	[Tooltip("Where the case comes out. Its forward (blue) axis = the throw direction.")]
	private Transform ejectionPort; // 0x20
	[Tooltip("Throw speed out of the port (m/s) and its random +/- fraction.")]
	[SerializeField]
	private float ejectSpeed; // 0x28
	[SerializeField]
	[Range(0, 0.5)]
	private float ejectSpeedRandom; // 0x2C
	[SerializeField]
	[Tooltip("Random cone around the port direction (degrees).")]
	private float ejectSpread; // 0x30
	[Tooltip("Tumble (rad/s) at launch.")]
	[SerializeField]
	private float ejectSpin; // 0x34
	[SerializeField]
	[Header("Physics (a .50 BMG case: ~99 mm, ~55 g of brass)")]
	private float mass; // 0x38
	[SerializeField]
	private float drag; // 0x3C
	[Tooltip("Also stands in for rolling resistance (PhysX has none): a round case on a flat floor would roll forever. MEASURED (OspreyBoltSelfTest): 0.1 = still rolling 0.46 m/s after 2.5 s.")]
	[SerializeField]
	private float angularDrag; // 0x40
	[SerializeField]
	[Range(0, 1)]
	private float bounciness; // 0x44
	[SerializeField]
	[Range(0, 1)]
	private float dynamicFriction; // 0x48
	[SerializeField]
	[Range(0, 1)]
	private float staticFriction; // 0x4C
	[SerializeField]
	[Header("Life")]
	private float lifetime; // 0x50
	[SerializeField]
	private int poolSize; // 0x54
	[Header("Clink")]
	public SoundSet clink; // 0x58
	[Tooltip("Impact speeds (m/s): quietest audible clink / full volume.")]
	[SerializeField]
	private Vector2 clinkSpeed; // 0x60
	[SerializeField]
	private float clinkCooldown; // 0x68
	[CompilerGenerated]
	private int <Ejected>k__BackingField; // 0x6C
	[CompilerGenerated]
	private static int <ClinksPlayed>k__BackingField; // 0x0
	private readonly List<Rigidbody> pool; // 0x70
	private readonly List<Rigidbody> active; // 0x78
	private PhysicMaterial material; // 0x80
	private Casing visualSource; // 0x88

	// Properties
	public int Ejected { get; set; }
	public static int ClinksPlayed { get; set; }
	public IReadOnlyList<Rigidbody> Active { get; }
	public Transform EjectionPort { get; }
	internal float ClinkCooldown { get; }

	// Methods

	[CompilerGenerated]
	public int get_Ejected()
	{
		return this._Ejected_k__BackingField;
	}

	[CompilerGenerated]
	private void set_Ejected(int value)
	{
		this._Ejected_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static int get_ClinksPlayed()
	{
		return Wardraft_Weapons_PhysicalCasingEjector. _ClinksPlayed_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_ClinksPlayed(int value)
	{
		Wardraft_Weapons_PhysicalCasingEjector._ClinksPlayed_k__BackingField = value;
		return;
	}

	public IReadOnlyList<Rigidbody> get_Active()
	{
		return this.active;
	}

	public Transform get_EjectionPort()
	{
		return this.ejectionPort;
	}

	public void Setup(Transform port)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		UnityEngine_Transform_o **ppUVar4;

		ppUVar4 = &this.ejectionPort;
		*ppUVar4 = port;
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

	public void Prewarm(GunData data)
	{
		uint uVar1;
		bool bVar2;
		UnityEngine_Rigidbody_o *item;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *pMVar3;
		UnityEngine_Rigidbody_array *pUVar4;
		System_Collections_Generic_List_Rigidbody__o *__this_00;
		Wardraft_Weapons_AmmoType_o *x;
		Wardraft_Weapons_Casing_o *x_00;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Equality(data,null);
		if (bVar2) {
			return;
		}
		if (data != null) {
			x = data.ammo;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Equality(x,null);
			if (bVar2) {
				return;
			}
			if (data.ammo != null) {
				x_00 = data.ammo.spentCasingPrefab;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Object.op_Equality(x_00,null);
				if (bVar2) {
					return;
				}
				if (data.ammo != null) {
					this.visualSource = data.ammo.spentCasingPrefab;
					func_0x026009b8(&this.visualSource);
					__this_00 = this.pool;
					pMVar3 = extraout_x1;
					while ((__this_00 != 0x0 && (this.active != null))) {
						if (this.poolSize <= this.active._size + __this_00._size) {
							return;
						}
						item = Wardraft_Weapons_PhysicalCasingEjector.Create(this,pMVar3);
						pMVar3 = Method_System_Collections_Generic_List<Rigidbody>_Add__;
						pUVar4 = __this_00._items;
						__this_00._version = __this_00._version + 1;
						if (pUVar4 == null) break;
						uVar1 = __this_00._size;
						if (uVar1 < (uint)pUVar4.Length) {
							__this_00._size = uVar1 + 1;
							pUVar4[(int)uVar1] = item;
							func_0x026009b8();
							pMVar3 = extraout_x1_00;
						}
						else {
							System_Collections_Generic_List<object>.AddWithResize(__this_00,item, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x70));
							pMVar3 = extraout_x1_01;
						}
						__this_00 = this.pool;
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	private Rigidbody Create()
	{
		int value;
		float fVar1;
		undefined8 uVar2;
		float fVar3;
		bool bVar4;
		bool bVar5;
		int iVar6;
		UnityEngine_PhysicMaterial_o *__this_00;
		UnityEngine_GameObject_o *__this_01;
		UnityEngine_GameObject_o *pUVar7;
		UnityEngine_Transform_o *pUVar8;
		System_Object_array *pSVar9;
		UnityEngine_GameObject_o *__this_02;
		UnityEngine_Mesh_o *__this_03;
		UnityEngine_Transform_o *__this_04;
		UnityEngine_CapsuleCollider_o *__this_05;
		System_IndexOutOfRangeException_o *__this_06;
		System_String_o *message;
		undefined8 uVar10;
		UnityEngine_Rigidbody_o *__this_07;
		Il2CppObject *pIVar11;
		MethodInfo *extraout_x1;
		ulong uVar12;
		UnityEngine_Vector3_StaticFields *pUVar13;
		uint uVar14;
		ulong uVar15;
		UnityEngine_Object_o *pUVar16;
		UnityEngine_MeshFilter_o *__this_08;
		uint uVar17;
		UnityEngine_PhysicMaterial_o **ppUVar18;
		float fVar19;
		float fVar20;
		float fVar21;
		float fVar22;
		float fVar23;
		float fVar24;
		float fVar25;
		float fVar26;
		float fVar27;
		float fVar28;
		float fVar29;
		float fVar30;
		float fVar31;
		float fVar32;
		float fVar33;
		float fVar34;
		UnityEngine_Vector3_o UVar35;
		UnityEngine_Bounds_o UStack_b8;

		ppUVar18 = &this.material;
		pUVar16 = *ppUVar18;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar4 = UnityEngine_Object.op_Equality(pUVar16,null);
		if (bVar4) {
			__this_00 = func_0x02600c80(UnityEngine_PhysicMaterial_TypeInfo);
			UnityEngine_PhysicMaterial.ctor(__this_00,"CasingBrass");
			if (__this_00 == null) goto LAB_028c722c;
			UnityEngine_PhysicMaterial.set_bounciness(__this_00,this.bounciness);
			UnityEngine_PhysicMaterial.set_dynamicFriction(__this_00,this.dynamicFriction);
			UnityEngine_PhysicMaterial.set_staticFriction(__this_00,this.staticFriction);
			UnityEngine_PhysicMaterial.set_bounceCombine(__this_00,0);
			UnityEngine_PhysicMaterial.set_frictionCombine(__this_00,0);
			this.material = __this_00;
			func_0x026009b8(ppUVar18,__this_00);
		}
		iVar6 = UnityEngine_LayerMask.NameToLayer("Debris");
		__this_01 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
		UnityEngine_GameObject.ctor(__this_01,"BoltCasing");
		if (__this_01 == null) goto LAB_028c722c;
		UnityEngine_GameObject.SetActive(__this_01,false);
		if (this.visualSource == null) goto LAB_028c722c;
		pUVar7 = UnityEngine_Component.get_gameObject(this.visualSource);
		pUVar8 = UnityEngine_GameObject.get_transform(__this_01);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		pUVar7 =  UnityEngine_Object.Instantiate<object>(pUVar7,pUVar8,false, Method_UnityEngine_Object_Instantiate<GameObject>__);
		if (pUVar7 == null) goto LAB_028c722c;
		pUVar8 = UnityEngine_GameObject.get_transform(pUVar7);
		if (pUVar8 == null) goto LAB_028c722c;
		UnityEngine_Transform.set_localPosition(pUVar8,UnityEngine_Vector3.zeroVector);
		pUVar8 = UnityEngine_GameObject.get_transform(pUVar7);
		if (pUVar8 == null) goto LAB_028c722c;
		UnityEngine_Transform.set_localRotation(pUVar8,UnityEngine_Quaternion.identityQuaternion);
		pSVar9 = UnityEngine_GameObject.GetComponentsInChildren<object>(pUVar7,true,  Method_UnityEngine_GameObject_GetComponentsInChildren<Casing>__);
		if (pSVar9 == null) goto LAB_028c722c;
		if (0 < (int)pSVar9.Length) {
			uVar15 = 0;
			uVar12 = pSVar9.Length & 0xffffffff;
			do {
				if (uVar12 <= uVar15) goto LAB_028c7230;
				pUVar16 = pSVar9[uVar15];
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				UnityEngine_Object.Destroy(pUVar16);
				uVar17 = (uint)pSVar9.Length;
				uVar12 = (ulong)uVar17;
				uVar15 = uVar15 + 1;
			} while ((long)uVar15 < (long)(int)uVar17);
		}
		pSVar9 = UnityEngine_GameObject.GetComponentsInChildren<object>(pUVar7,true,  Method_UnityEngine_GameObject_GetComponentsInChildren<Collider>__);
		if (pSVar9 == null) goto LAB_028c722c;
		if (0 < (int)pSVar9.Length) {
			uVar15 = 0;
			uVar12 = pSVar9.Length & 0xffffffff;
			do {
				if (uVar12 <= uVar15) goto LAB_028c7230;
				pUVar16 = pSVar9[uVar15];
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				UnityEngine_Object.Destroy(pUVar16);
				uVar17 = (uint)pSVar9.Length;
				uVar12 = (ulong)uVar17;
				uVar15 = uVar15 + 1;
			} while ((long)uVar15 < (long)(int)uVar17);
		}
		pSVar9 = UnityEngine_GameObject.GetComponentsInChildren<object>(__this_01,true,  Method_UnityEngine_GameObject_GetComponentsInChildren<Transform>__);
		if (pSVar9 == null) goto LAB_028c722c;
		uVar17 = (uint)pSVar9.Length;
		value = 2;
		if (-1 < iVar6) {
			value = iVar6;
		}
		if (0 < (int)uVar17) {
			uVar14 = 0;
			do {
				if (uVar17 <= uVar14) goto LAB_028c7230;
				if ((pSVar9[(int)uVar14] == null) || (__this_02 = UnityEngine_Component.get_gameObject(pSVar9[(int)uVar14]), __this_02 == null)) goto LAB_028c722c;
				UnityEngine_GameObject.set_layer(__this_02,value);
				uVar17 = (uint)pSVar9.Length;
				uVar14 = uVar14 + 1;
			} while ((int)uVar14 < (int)uVar17);
		}
		pUVar13 = UnityEngine_Vector3_TypeInfo.static_fields;
		fVar31 = (pUVar13.zeroVector).x;
		fVar32 = (pUVar13.zeroVector).y;
		fVar34 = (pUVar13.zeroVector).z;
		pSVar9 = UnityEngine_GameObject.GetComponentsInChildren<object>(pUVar7,true,  Method_UnityEngine_GameObject_GetComponentsInChildren<MeshFilter>__);
		if (pSVar9 == null) goto LAB_028c722c;
		uVar17 = (uint)pSVar9.Length;
		fVar30 = fVar34 * 0.5;
		fVar33 = fVar32 * 0.5;
		fVar29 = fVar31 * 0.5;
		if ((int)uVar17 < 1) {
			bVar4 = false;
		}
		else {
			uVar14 = 0;
			bVar4 = false;
			do {
				if (uVar17 <= uVar14) {
		LAB_028c7230:
					ThrowIndexOutOfRangeException();
				}
				__this_08 = pSVar9[(int)uVar14];
				if (__this_08 == null) goto LAB_028c722c;
				pUVar16 =  UnityEngine_MeshFilter.get_sharedMesh(__this_08);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar5 = UnityEngine_Object.op_Equality(pUVar16,null);
				if (!bVar5) {
					__this_03 = UnityEngine_MeshFilter.get_sharedMesh(__this_08);
					if (__this_03 == null) goto LAB_028c722c;
					UnityEngine_Mesh.get_bounds(&UStack_b8,__this_03);
					fVar3 = UStack_b8.m_Extents.z;
					uVar2 = UStack_b8.m_Extents._0_8_;
					fVar1 = UStack_b8.m_Center.z;
					uVar10 = UStack_b8.m_Center._0_8_;
					uVar17 = 0;
					fVar19 = -UStack_b8.m_Extents.z;
					fVar22 = UStack_b8.m_Extents.x;
					fVar25 = UStack_b8.m_Extents.y;
					do {
						pUVar8 = UnityEngine_GameObject.get_transform(__this_01);
						__this_04 = UnityEngine_Component.get_transform(__this_08);
						if (__this_04 == null) goto LAB_028c722c;
						uVar15 = CONCAT44(uVar17,uVar17) & 0x200000001;
						fVar20 = fVar19;
						if ((uVar17 & 4) != 0) {
							fVar20 = fVar3;
						}
						uVar15 = uVar2 ^ (uVar2 ^ CONCAT44(-fVar25,-fVar22)) & CONCAT44(-(uint)((int)(uVar15 >> 0x20) == 0),-(uint)((int)uVar15 == 0));
						UVar35 = UnityEngine_Transform.TransformPoint(__this_04,(float)uVar10 + (float)uVar15, SUB84(uVar10,4) + (float)(uVar15 >> 0x20),fVar1 + fVar20);
						if (pUVar8 == null) goto LAB_028c722c;
						UVar35 = UnityEngine_Transform.InverseTransformPoint(pUVar8,UVar35);
						fVar26 = UVar35.z;
						fVar23 = UVar35.y;
						fVar20 = UVar35.x;
						if (bVar4) {
							fVar21 = fVar31 - fVar29;
							if (fVar20 <= fVar31 - fVar29) {
								fVar21 = fVar20;
							}
							fVar24 = fVar32 - fVar33;
							if (fVar23 <= fVar32 - fVar33) {
								fVar24 = fVar23;
							}
							fVar27 = fVar34 - fVar30;
							if (fVar26 <= fVar34 - fVar30) {
								fVar27 = fVar26;
							}
							fVar28 = fVar29 + fVar31;
							if (fVar29 + fVar31 <= fVar20) {
								fVar28 = fVar20;
							}
							fVar31 = fVar33 + fVar32;
							if (fVar33 + fVar32 <= fVar23) {
								fVar31 = fVar23;
							}
							fVar32 = fVar30 + fVar34;
							if (fVar30 + fVar34 <= fVar26) {
								fVar32 = fVar26;
							}
							fVar29 = (fVar28 - fVar21) * 0.5;
							fVar33 = (fVar31 - fVar24) * 0.5;
							fVar30 = (fVar32 - fVar27) * 0.5;
							fVar31 = fVar21 + fVar29;
							fVar32 = fVar24 + fVar33;
							fVar34 = fVar27 + fVar30;
						}
						else {
							pUVar13 = UnityEngine_Vector3_TypeInfo.static_fields;
							fVar29 = (pUVar13.zeroVector).x * 0.5;
							fVar33 = (pUVar13.zeroVector).y * 0.5;
							fVar30 = (pUVar13.zeroVector).z * 0.5;
							fVar31 = fVar20;
							fVar32 = fVar23;
							fVar34 = fVar26;
						}
						uVar17 = uVar17 + 1;
						bVar4 = true;
					} while (uVar17 != 8);
				}
				uVar17 = (uint)pSVar9.Length;
				uVar14 = uVar14 + 1;
			} while ((int)uVar14 < (int)uVar17);
		}
		__this_05 =  UnityEngine_GameObject.AddComponent<object>(__this_01,  Method_UnityEngine_GameObject_AddComponent<CapsuleCollider>__);
		if (bVar4) {
			fVar29 = fVar29 + fVar29;
			fVar33 = fVar33 + fVar33;
			fVar30 = fVar30 + fVar30;
			if ((fVar29 < fVar33) || (fVar29 < fVar30)) {
				if (fVar30 <= fVar33) {
					iVar6 = 1;
				}
				else {
					iVar6 = 2;
				}
			}
			else {
				iVar6 = 0;
			}
			if (__this_05 == null) goto LAB_028c722c;
			UnityEngine_CapsuleCollider.set_direction(__this_05,iVar6);
			if (!bVar4) goto code_r0x028c7038;
		}
		else {
			if (__this_05 == null) goto LAB_028c722c;
			iVar6 = 2;
			UnityEngine_CapsuleCollider.set_direction(__this_05,2);
			fVar29 = 0.02;
			fVar30 = 0.1;
			fVar33 = fVar29;
		code_r0x028c7038:
			pUVar13 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar31 = (pUVar13.zeroVector).x;
			fVar32 = (pUVar13.zeroVector).y;
			fVar34 = (pUVar13.zeroVector).z;
		}
		UVar35.y = fVar32;
		UVar35.x = fVar31;
		UVar35.z = fVar34;
		UnityEngine_CapsuleCollider.set_center(__this_05,UVar35);
		fVar31 = fVar29;
		fVar32 = fVar33;
		fVar34 = fVar30;
		if (((iVar6 != 0) && (fVar31 = fVar33, fVar32 = fVar30, fVar34 = fVar29, iVar6 != 1)) && (fVar31 = fVar30, fVar32 = fVar29, fVar34 = fVar33, iVar6 != 2)) {
			func_0x02600a20(&System_IndexOutOfRangeException_TypeInfo);
			__this_06 = func_0x02600c80();
			message = func_0x02600a20(&"Invalid Vector3 index!");
			System_IndexOutOfRangeException.ctor(__this_06,message);
			uVar10 = func_0x02600a20(&Method_UnityEngine_Vector3_get_Item__);
			FUN_02600b5c(__this_06,uVar10);
		}
		if (fVar32 <= fVar34) {
			fVar32 = fVar34;
		}
		fVar34 = fVar32 * 0.5;
		if (fVar32 * 0.5 <= 0.004) {
			fVar34 = 0.004;
		}
		UnityEngine_CapsuleCollider.set_radius(__this_05,fVar34);
		fVar32 = UnityEngine_CapsuleCollider.get_radius(__this_05);
		if (fVar31 <= fVar32 + fVar32) {
			fVar31 = fVar32 + fVar32;
		}
		UnityEngine_CapsuleCollider.set_height(__this_05,fVar31);
		UnityEngine_Collider.set_sharedMaterial(__this_05,*ppUVar18);
		__this_07 =  UnityEngine_GameObject.AddComponent<object>(__this_01,  Method_UnityEngine_GameObject_AddComponent<Rigidbody>__);
		if (__this_07 != null) {
			UnityEngine_Rigidbody.set_mass(__this_07,this.mass);
			UnityEngine_Rigidbody.set_drag(__this_07,this.drag);
			UnityEngine_Rigidbody.set_angularDrag(__this_07,this.angularDrag);
			UnityEngine_Rigidbody.set_interpolation(__this_07,1);
			UnityEngine_Rigidbody.set_collisionDetectionMode(__this_07,3);
			UnityEngine_Rigidbody.set_maxAngularVelocity(__this_07,50.0);
			pIVar11 = UnityEngine_GameObject.AddComponent<object>(__this_01,  Method_UnityEngine_GameObject_AddComponent<CasingClink>__);
			if (pIVar11 != null) {
				pIVar11[2].klass = this;
				func_0x026009b8(pIVar11 + 2,this);
				return __this_07;
			}
		}
		LAB_028c722c:
		ThrowNullReferenceException();
	}

	public void EjectSpent(GunData data, Vector3 inheritedVelocity)
	{
		uint uVar1;
		bool bVar2;
		System_Collections_Generic_List_Rigidbody__o *pSVar3;
		UnityEngine_Component_o *__this_00;
		UnityEngine_Transform_o *pUVar4;
		UnityEngine_GameObject_o *__this_01;
		Wardraft_Weapons_CasingClink_o *__this_02;
		int index;
		MethodInfo *pMVar5;
		UnityEngine_Rigidbody_array *pUVar6;
		UnityEngine_Transform_o *pUVar7;
		Wardraft_Weapons_Casing_o *pWVar8;
		float fVar9;
		float fVar11;
		float fVar12;
		float fVar14;
		float fVar16;
		UnityEngine_Vector3_o UVar17;
		UnityEngine_Vector3_o UVar18;
		UnityEngine_Vector3_o UVar19;
		UnityEngine_Vector3_o upwards;
		UnityEngine_Quaternion_o UVar20;
		UnityEngine_Vector2_o UVar21;
		float fVar10;
		float fVar13;
		float fVar15;

		pUVar7 = this.ejectionPort;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Equality(pUVar7,null);
		if (bVar2) {
			return;
		}
		pWVar8 = this.visualSource;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pMVar5 = 0x0;
		bVar2 = UnityEngine_Object.op_Equality(pWVar8,null);
		if (bVar2) {
			Wardraft_Weapons_PhysicalCasingEjector.Prewarm(this,data,pMVar5);
		}
		pWVar8 = this.visualSource;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Equality(pWVar8,null);
		if (bVar2) {
			return;
		}
		pSVar3 = this.pool;
		if (pSVar3 == null) goto LAB_028c77e0;
		uVar1 = pSVar3._size - 1;
		if (pSVar3._size < 1) {
			pSVar3 = this.active;
			if (pSVar3 == null) goto LAB_028c77e0;
			if (this.poolSize <= pSVar3._size) {
				__this_00 =  System_Collections_Generic_List<object>.get_Item(pSVar3,0,  Method_System_Collections_Generic_List<Rigidbody>_get_Item__);
				pSVar3 = this.active;
				if (pSVar3 == null) goto LAB_028c77e0;
				index = 0;
				goto LAB_028c73f8;
			}
			__this_00 =  Wardraft_Weapons_PhysicalCasingEjector.Create(this,(ulong)uVar1);
		}
		else {
			__this_00 =  System_Collections_Generic_List<object>.get_Item(pSVar3,uVar1,  Method_System_Collections_Generic_List<Rigidbody>_get_Item__);
			pSVar3 = this.pool;
			if (pSVar3 == null) goto LAB_028c77e0;
			index = pSVar3._size + -1;
		LAB_028c73f8:
			System_Collections_Generic_List<object>.RemoveAt(pSVar3,index, Method_System_Collections_Generic_List<Rigidbody>_RemoveAt__);
		}
		UVar21 = UnityEngine_Random.get_insideUnitCircle();
		if (this.ejectionPort != null) {
			fVar12 = this.ejectSpread;
			UVar20 = UnityEngine_Transform.get_rotation(this.ejectionPort);
			fVar15 = UVar20.w;
			fVar13 = UVar20.z;
			fVar10 = UVar20.y;
			fVar9 = UVar20.x;
			UVar17.x = UVar21.x * fVar12 * 0.017453292;
			UVar17.y = UVar21.y * fVar12 * 0.017453292;
			UVar17.z = 0.0;
			UVar20 = UnityEngine_Quaternion.Internal_FromEulerRad(UVar17);
			fVar16 = UVar20.w;
			fVar14 = UVar20.z;
			fVar11 = UVar20.y;
			fVar12 = UVar20.x;
			UVar20.y = (fVar13 * fVar12 + fVar15 * fVar11 + fVar10 * fVar16) - fVar9 * fVar14;
			UVar20.x = (fVar10 * fVar14 + fVar15 * fVar12 + fVar9 * fVar16) - fVar13 * fVar11;
			UVar20.w = ((fVar15 * fVar16 - fVar9 * fVar12) - fVar10 * fVar11) - fVar13 * fVar14;
			UVar20.z = (fVar9 * fVar11 + fVar15 * fVar14 + fVar13 * fVar16) - fVar10 * fVar12;
			UVar17 = UnityEngine_Quaternion.op_Multiply(UVar20,UnityEngine_Vector3.forwardVector);
			fVar12 = this.ejectSpeed;
			fVar9 = UnityEngine_Random.Range(1.0 - this.ejectSpeedRandom,this.ejectSpeedRandom + 1.0);
			if ((__this_00 != null) && (pUVar7 = UnityEngine_Component.get_transform(__this_00), pUVar7 != null)) {
				UnityEngine_Transform.SetParent(pUVar7,0x0,false);
				if (this.ejectionPort != null) {
					UVar18 = UnityEngine_Transform.get_position(this.ejectionPort);
					pUVar4 = UnityEngine_Component.get_transform(this);
					if (pUVar4 != null) {
						UVar19 = UnityEngine_Transform.get_forward(pUVar4);
						pUVar4 = UnityEngine_Component.get_transform(this);
						if (pUVar4 != null) {
							upwards = UnityEngine_Transform.get_up(pUVar4);
							UVar20 = UnityEngine_Quaternion.LookRotation(UVar19,upwards);
							UnityEngine_Transform.SetPositionAndRotation(pUVar7,UVar18,UVar20);
							__this_01 = UnityEngine_Component.get_gameObject(__this_00);
							if (__this_01 != null) {
								fVar12 = fVar12 * fVar9;
								UnityEngine_GameObject.SetActive(__this_01,true);
								UnityEngine_Rigidbody.set_isKinematic(__this_00,false);
								UVar18.x = inheritedVelocity.x + UVar17.x * fVar12;
								UVar18.y = inheritedVelocity.y + UVar17.y * fVar12;
								UVar18.z = inheritedVelocity.z + UVar17.z * fVar12;
								UnityEngine_Rigidbody.set_velocity(__this_00,UVar18);
								pUVar7 = UnityEngine_Component.get_transform(this);
								if (pUVar7 != null) {
									UVar17 = UnityEngine_Transform.get_up(pUVar7);
									fVar9 = UnityEngine_Random.Range(0.6,1.0);
									UVar18 = UnityEngine_Random.get_insideUnitSphere();
									fVar12 = this.ejectSpin;
									UVar19.x = fVar12 * (UVar17.x * fVar9 + UVar18.x * 0.4);
									UVar19.y = fVar12 * (UVar17.y * fVar9 + UVar18.y * 0.4);
									UVar19.z = fVar12 * (UVar17.z * fVar9 + UVar18.z * 0.4);
									UnityEngine_Rigidbody.set_angularVelocity(__this_00,UVar19);
									__this_02 =  UnityEngine_Component.GetComponent<object>(__this_00,  Method_UnityEngine_Component_GetComponent<CasingClink>__);
									fVar9 = UnityEngine_Time.get_time();
									if (__this_02 != null) {
										Wardraft_Weapons_CasingClink.Launch(__this_02,fVar9 + this.lifetime);
										pMVar5 = Method_System_Collections_Generic_List<Rigidbody>_Add__;
										pSVar3 = this.active;
										if (pSVar3 != null) {
											pUVar6 = pSVar3._items;
											pSVar3._version = pSVar3._version + 1;
											if (pUVar6 != null) {
												uVar1 = pSVar3._size;
												if (uVar1 < (uint)pUVar6.Length) {
													pSVar3._size = uVar1 + 1;
													pUVar6[(int)uVar1] = __this_00;
													func_0x026009b8(pUVar6.m_Items + (int)uVar1,__this_00);
												}
												else {
													System_Collections_Generic_List<object>.AddWithResize(pSVar3, __this_00, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar5 + 0x20) + 0xc0) + 0x70));
												}
												this._Ejected_k__BackingField = this._Ejected_k__BackingField + 1;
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
		}
		LAB_028c77e0:
		ThrowNullReferenceException();
	}

	private void Update()
	{
		bool bVar1;
		System_Collections_Generic_List_Rigidbody__o *__this_00;
		UnityEngine_Object_o *x;
		Il2CppObject *pIVar2;
		MethodInfo *method_00;
		int index;
		float fVar3;

		__this_00 = this.active;
		if (__this_00 != null) {
			index = __this_00._size + -1;
			if (index < 0) {
				return;
			}
			do {
				x =  System_Collections_Generic_List<object>.get_Item(__this_00,index,  Method_System_Collections_Generic_List<Rigidbody>_get_Item__);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				method_00 = 0x0;
				bVar1 = UnityEngine_Object.op_Equality(x,null);
				if (bVar1) {
		LAB_028c78f0:
					if (this.active == null) break;
					System_Collections_Generic_List<object>.RemoveAt(this.active,index,  Method_System_Collections_Generic_List<Rigidbody>_RemoveAt__);
				}
				else {
					fVar3 = UnityEngine_Time.get_time();
					if ((x == null) || (pIVar2 = UnityEngine_Component.GetComponent<object>(x,  Method_UnityEngine_Component_GetComponent<CasingClink>__), pIVar2 == null)) break;
					if (*(float *)&pIVar2[2].monitor <= fVar3) {
						Wardraft_Weapons_PhysicalCasingEjector.Recycle(this,x,method_00);
						goto LAB_028c78f0;
					}
				}
				index = index + -1;
				if (index < 0) {
					return;
				}
				__this_00 = this.active;
			} while (__this_00 != null);
		}
		ThrowNullReferenceException();
	}

	private void Recycle(Rigidbody b)
	{
		ulong *puVar1;
		uint uVar2;
		char cVar3;
		bool bVar4;
		MethodInfo *pMVar5;
		UnityEngine_Rigidbody_o **ppUVar6;
		UnityEngine_GameObject_o *__this_00;
		System_Collections_Generic_List_Rigidbody__o *pSVar7;
		UnityEngine_Rigidbody_array *pUVar8;

		if (b != null) {
			UnityEngine_Rigidbody.set_velocity(b,UnityEngine_Vector3.zeroVector);
			UnityEngine_Rigidbody.set_angularVelocity(b,UnityEngine_Vector3.zeroVector);
			__this_00 = UnityEngine_Component.get_gameObject(b);
			if (__this_00 != null) {
				UnityEngine_GameObject.SetActive(__this_00,false);
				pMVar5 = Method_System_Collections_Generic_List<Rigidbody>_Add__;
				pSVar7 = this.pool;
				if (pSVar7 != null) {
					pUVar8 = pSVar7._items;
					pSVar7._version = pSVar7._version + 1;
					if (pUVar8 != null) {
						uVar2 = pSVar7._size;
						if (uVar2 < (uint)pUVar8.Length) {
							pSVar7._size = uVar2 + 1;
							ppUVar6 = pUVar8.m_Items + (int)uVar2;
							*ppUVar6 = b;
						}
						else {
							uVar2 = pSVar7._size;
							FUN_03655e08(pSVar7,uVar2 + 1, *(undefined8 *) (*(long *)(*(long *)(*(long *)(*(long *)(*(long *)(pMVar5 + 0x20) + 0xc0) + 0x70) + 0x20) + 0xc0) + 0x78));
							pUVar8 = pSVar7._items;
							pSVar7._size = uVar2 + 1;
							ppUVar6 = pUVar8.m_Items + (int)uVar2;
							*ppUVar6 = b;
						}
						if (iRam0000000006032b30 != 0) {
							puVar1 = (ulong *)(((ulong)ppUVar6 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
							do {
								cVar3 = '\x01';
								bVar4 = (bool)ExclusiveMonitorPass(puVar1,0x10);
								if (bVar4) {
									*puVar1 = *puVar1 | 1L << ((ulong)ppUVar6 >> 0xc & 0x3f);
									cVar3 = ExclusiveMonitorsStatus();
								}
							} while (cVar3 != '\0');
						}
						return;
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	private void OnDestroy()
	{
		Il2CppObject *pIVar1;
		bool bVar2;
		UnityEngine_Object_o *pUVar3;
		System_Collections_Generic_List_Enumerator_T__o SStack_78;
		System_Collections_Generic_List_Enumerator_T__o SStack_60;

		SStack_60._list = 0x0;
		SStack_60._index = 0;
		SStack_60._version = 0;
		SStack_60._current = 0x0;
		if (this.pool != null) {
			System_Collections_Generic_List<object>.GetEnumerator(&SStack_78,this.pool,  Method_System_Collections_Generic_List<Rigidbody>_GetEnumerator__);
			SStack_60._index = SStack_78._index;
			SStack_60._version = SStack_78._version;
			SStack_60._list = SStack_78._list;
			SStack_60._current = SStack_78._current;
			while (bVar2 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_60,  Method_System_Collections_Generic_List_Enumerator<Rigidbody>_MoveNext__), pIVar1 = SStack_60._current, bVar2) {
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Object.op_Inequality(pIVar1,null);
				if (bVar2) {
					pUVar3 =  UnityEngine_Component.get_gameObject(pIVar1);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					UnityEngine_Object.Destroy(pUVar3);
				}
			}
			System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_60,  Method_System_Collections_Generic_List_Enumerator<Rigidbody>_Dispose__);
			if (this.active != null) {
				System_Collections_Generic_List<object>.GetEnumerator(&SStack_78,this.active,  Method_System_Collections_Generic_List<Rigidbody>_GetEnumerator__);
				SStack_60._index = SStack_78._index;
				SStack_60._version = SStack_78._version;
				SStack_60._list = SStack_78._list;
				SStack_60._current = SStack_78._current;
				while( true ) {
					do {
						bVar2 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_60,  Method_System_Collections_Generic_List_Enumerator<Rigidbody>_MoveNext__);
						pIVar1 = SStack_60._current;
						if (!bVar2) {
							System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_60,  Method_System_Collections_Generic_List_Enumerator<Rigidbody>_Dispose__);
							return;
						}
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar2 = UnityEngine_Object.op_Inequality(pIVar1,null);
					} while (!bVar2);
					if (pIVar1 == null) break;
					pUVar3 =  UnityEngine_Component.get_gameObject(pIVar1);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					UnityEngine_Object.Destroy(pUVar3);
				}
				ThrowNullReferenceException();
			}
		}
		ThrowNullReferenceException();
	}

	internal void Clink(Vector3 at, float speed)
	{
		int iVar1;
		bool bVar2;
		Wardraft_Audio_SoundSet_o *set;
		Wardraft_Weapons_PhysicalCasingEjector_StaticFields *pWVar3;
		float fVar4;
		float fVar5;
		float fVar6;

		set = this.clink;
		if ((((set != null) && (set.clips != null)) && (set.clips.Length != 0)) && (fVar4 = (this.clinkSpeed).x, fVar4 <= speed)) {
			fVar6 = (this.clinkSpeed).y;
			fVar5 = 0.0;
			if (fVar4 != fVar6) {
				fVar4 = (speed - fVar4) / (fVar6 - fVar4);
				fVar5 = 0.0;
				if ((0.0 <= fVar4) && (fVar5 = fVar4, 1.0 < fVar4)) {
					fVar5 = 1.0;
				}
			}
			if (fVar5 <= 0.0) {
				fVar5 = 0.0;
			}
			bVar2 = Wardraft_Audio_SfxPool.Play(set,at,fVar5 * 0.75 + 0.25,1);
			if (bVar2) {
				pWVar3 = Wardraft_Weapons_PhysicalCasingEjector_TypeInfo.static_fields;
				iVar1 = pWVar3._ClinksPlayed_k__BackingField;
				if (cRam0000000005e09f55 == '\0') {
					func_0x02600a0c(&Wardraft_Weapons_PhysicalCasingEjector_TypeInfo);
					cRam0000000005e09f55 = '\x01';
					pWVar3 = Wardraft_Weapons_PhysicalCasingEjector_TypeInfo.static_fields;
				}
				pWVar3._ClinksPlayed_k__BackingField = iVar1 + 1;
			}
		}
		return;
	}

	internal float get_ClinkCooldown()
	{
		return this.clinkCooldown;
	}

	public void .ctor()
	{
		Wardraft_Audio_SoundSet_o *__this_00;
		System_Collections_Generic_List_Rigidbody__o *pSVar1;
		MethodInfo *extraout_x1;

		this.ejectSpread = 10.0;
		this.ejectSpin = 14.0;
		this.ejectSpeed = 2.2;
		this.ejectSpeedRandom = 0.2;
		this.angularDrag = 1.0;
		this.bounciness = 0.35;
		this.mass = 0.055;
		this.drag = 0.05;
		this.dynamicFriction = 0.35;
		this.staticFriction = 0.45;
		this.lifetime = 10.0;
		this.poolSize = 6;
		__this_00 = func_0x02600c80(Wardraft_Audio_SoundSet_TypeInfo,method);
		Wardraft_Audio_SoundSet.ctor(__this_00);
		if (__this_00 != null) {
			__this_00.pitch = 1.0;
			__this_00.pitchRandom = 0.06;
			__this_00.volume = 0.55;
			__this_00.volumeRandom = 0.15;
			__this_00.minDistance = 0.4;
			__this_00.maxDistance = 14.0;
			this.clink = __this_00;
			func_0x026009b8(&this.clink,__this_00);
			this.clinkCooldown = 0.06;
			(this.clinkSpeed).x = 0.35;
			(this.clinkSpeed).y = 2.5;
			pSVar1 =  func_0x02600c80(System_Collections_Generic_List<Rigidbody>_TypeInfo);
			System_Collections_Generic_List<object>.ctor(pSVar1, Method_System_Collections_Generic_List<Rigidbody>__ctor__);
			this.pool = pSVar1;
			func_0x026009b8(&this.pool,pSVar1);
			pSVar1 =  func_0x02600c80(System_Collections_Generic_List<Rigidbody>_TypeInfo);
			System_Collections_Generic_List<object>.ctor(pSVar1, Method_System_Collections_Generic_List<Rigidbody>__ctor__);
			this.active = pSVar1;
			func_0x026009b8(&this.active,pSVar1);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			return;
		}
		ThrowNullReferenceException();
	}
}

