// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Combat
public class Hitbox : MonoBehaviour // TypeDefIndex: 1683
{
	// Fields
	public const string LayerName = "Hitbox";
	[SerializeField]
	private HitZone zone; // 0x20
	[SerializeField]
	[Tooltip("Index of this hitbox's bone (wounds are sent relative to it).")]
	private int boneIndex; // 0x24
	private IHittable owner; // 0x28
	[CompilerGenerated]
	private static int <LimbHeadHits>k__BackingField; // 0x0
	public static float BulletRadius; // 0x4
	private static int hitboxMask; // 0x8
	private static readonly RaycastHit[] grazeHits; // 0x10
	[CompilerGenerated]
	private static int <Grazes>k__BackingField; // 0x18

	// Properties
	public HitZone Zone { get; }
	public int BoneIndex { get; }
	public IHittable Owner { get; }
	public static int Layer { get; }
	public static int LimbHeadHits { get; set; }
	public static int Grazes { get; set; }

	// Methods

	public HitZone get_Zone()
	{
		return this.zone;
	}

	public int get_BoneIndex()
	{
		return this.boneIndex;
	}

	public IHittable get_Owner()
	{
		return this.owner;
	}

	public void Setup(IHittable hittable, HitZone hitZone, int bone)
	{
		this.owner = hittable;
		func_0x026009b8(&this.owner);
		this.zone = hitZone;
		this.boneIndex = bone;
		return;
	}

	private void Awake()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Combat_IHittable_o *pWVar4;
		Wardraft_Combat_IHittable_o **ppWVar5;

		ppWVar5 = &this.owner;
		if (*ppWVar5 != null) {
			return;
		}
		pWVar4 =  UnityEngine_Component.GetComponentInParent<object>(this,  Method_UnityEngine_Component_GetComponentInParent<IHittable>__);
		this.owner = pWVar4;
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

	public static int get_Layer()
	{
		System_String_o *pSVar1;
		int iVar2;

		pSVar1 = "Hitbox";
		if (pcRam0000000005e1ae70 == (code *)0x0) {
			pcRam0000000005e1ae70 = (code *)func_0x026009d0(&UNK_01188904 /* constant table: int[] {1953066581, 1735279993, 778399337, 1702453580} */);
		}
		iVar2 = (*pcRam0000000005e1ae70)(pSVar1);
		return iVar2;
	}

	public static bool TryReport(RaycastHit raycast, Vector3 direction, in ShotContext shot, bool graze = False)
	{
		int iVar1;
		ushort uVar2;
		float fVar3;
		float fVar4;
		Wardraft_Combat_Hitbox_o *pWVar5;
		bool bVar6;
		UnityEngine_Object_o *x;
		UnityEngine_Collider_o *this;
		Wardraft_Combat_PlayerHitboxes_o *__this_00;
		VirtualInvokeData *pVVar7;
		Wardraft_Combat_IHittable_c *pWVar8;
		undefined4 uVar9;
		undefined4 uVar11;
		ulong uVar10;
		int *piVar12;
		Wardraft_Combat_Hitbox_o *x_00;
		Wardraft_Combat_IHittable_o *pWVar13;
		undefined1 uVar14;
		float fVar15;
		float fVar16;
		float fVar17;
		float fVar18;
		float fVar19;
		UnityEngine_Vector3_o UVar20;
		float fStack_104;
		Wardraft_Combat_Hitbox_o *pWStack_100;
		undefined8 uStack_f8;
		undefined8 uStack_f0;
		undefined8 uStack_e8;
		undefined8 uStack_e0;
		float fStack_d8;
		undefined4 uStack_d4;
		undefined4 uStack_d0;
		float fStack_cc;
		Wardraft_Weapons_GunData_o *pWStack_c8;
		undefined8 uStack_c0;
		Wardraft_Weapons_Gun_o *pWStack_b8;
		undefined8 uStack_b0;
		UnityEngine_Vector3_o UStack_a8;
		UnityEngine_Vector3_o UStack_98;
		Wardraft_Combat_Hitbox_o *pWStack_88;

		pWStack_88 = 0x0;
		UStack_98.z = 0.0;
		UStack_98.x = 0.0;
		UStack_98.y = 0.0;
		UStack_a8.z = 0.0;
		uStack_b0 = 0;
		UStack_a8.x = 0.0;
		UStack_a8.y = 0.0;
		pWStack_c8 = 0x0;
		uStack_d0 = 0;
		fStack_cc = 0.0;
		pWStack_b8 = 0x0;
		uStack_c0 = 0;
		uStack_e8 = 0;
		uStack_f0 = 0;
		fStack_d8 = 0.0;
		uStack_d4 = 0;
		uStack_e0 = 0;
		uStack_f8 = 0;
		pWStack_100 = 0x0;
		x = UnityEngine_RaycastHit.get_collider(raycast);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar6 = UnityEngine_Object.op_Inequality(x,null);
		x_00 = 0x0;
		if (bVar6) {
			this = UnityEngine_RaycastHit.get_collider(raycast);
			if (this == null) goto LAB_02c00278;
			x_00 =  UnityEngine_Component.GetComponent<object>(this, Method_UnityEngine_Component_GetComponent<Hitbox>__);
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar6 = UnityEngine_Object.op_Equality(x_00,null);
		if (bVar6) {
			return false;
		}
		if (shot.canDamage == false) {
			return true;
		}
		if (x_00 == null) goto LAB_02c00278;
		if (x_00.owner == null) {
			return true;
		}
		UVar20 = UnityEngine_RaycastHit.get_point(raycast);
		fVar18 = UVar20.z;
		fVar16 = UVar20.y;
		fStack_104 = UVar20.x;
		UVar20 = UnityEngine_RaycastHit.get_normal(raycast);
		fVar19 = UVar20.z;
		fVar17 = UVar20.y;
		fVar15 = UVar20.x;
		bVar6 = Wardraft_Combat_PlayerHitboxes.IsLimb(x_00.boneIndex);
		if (bVar6) {
			__this_00 =  UnityEngine_Component.GetComponentInParent<object>(x_00,  Method_UnityEngine_Component_GetComponentInParent<PlayerHitboxes>__);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar6 = UnityEngine_Object.op_Inequality(__this_00,null);
			if (!bVar6) goto LAB_02c00154;
			UVar20 = UnityEngine_RaycastHit.get_point(raycast);
			if (__this_00 == null) goto LAB_02c00278;
			bVar6 = Wardraft_Combat_PlayerHitboxes.HeadBehindLimb(__this_00,UVar20,direction,&pWStack_88,&UStack_98,&UStack_a8);
			pWVar5 = pWStack_88;
			fVar4 = UStack_98.z;
			fVar3 = UStack_a8.z;
			if (!bVar6) goto LAB_02c00154;
			fVar16 = UStack_98.y;
			fStack_104 = UStack_98.x;
			fVar15 = UStack_a8.x;
			fVar17 = UStack_a8.y;
			if ((Wardraft_Combat_Hitbox_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Combat_Hitbox_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iVar1 = Wardraft_Combat_Hitbox._LimbHeadHits_k__BackingField;
			if ((Wardraft_Combat_Hitbox_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Combat_Hitbox._LimbHeadHits_k__BackingField = iVar1 + 1;
			if (pWVar5 == null) goto LAB_02c00278;
			graze = false;
			uVar14 = 1;
			x_00 = pWVar5;
			fVar18 = fVar4;
			fVar19 = fVar3;
		}
		else {
		LAB_02c00154:
			uVar14 = 0;
		}
		pWVar13 = x_00.owner;
		uStack_b0 = 0;
		pWStack_b8 = 0x0;
		uStack_c0 = 0;
		pWStack_c8 = 0x0;
		uStack_d0 = 0;
		fStack_cc = 0.0;
		fStack_d8 = 0.0;
		uStack_d4 = 0;
		uStack_e0 = 0;
		uStack_e8 = 0;
		uStack_f0 = 0;
		uStack_f8 = 0;
		pWStack_100 = x_00;
		func_0x026009b8(&pWStack_100,x_00);
		uStack_f0 = CONCAT44(fVar15,fVar18);
		uStack_e8 = CONCAT44(fVar19,fVar17);
		uStack_e0 = direction._0_8_;
		uStack_f8 = CONCAT44(fVar16,fStack_104);
		fStack_cc = (shot.origin).z;
		uVar9 = (shot.origin).x;
		uVar11 = (shot.origin).y;
		pWStack_c8 = shot.data;
		fStack_d8 = direction.z;
		uStack_d4 = uVar9;
		uStack_d0 = uVar11;
		func_0x026009b8(&pWStack_c8);
		uStack_c0._0_6_ = CONCAT24(shot.sequence,(undefined4)uStack_c0);
		pWStack_b8 = shot.gun;
		func_0x026009b8(&pWStack_b8);
		uStack_b0._0_2_ = CONCAT11(uVar14,graze);
		if (pWVar13 != null) {
			pWVar8 = pWVar13.klass;
			uVar2._0_1_ = (pWVar8._2).rank;
			uVar2._1_1_ = (pWVar8._2).minimumAlignment;
			uVar10 = (ulong)uVar2;
			if (uVar10 != 0) {
				piVar12 = &((pWVar8._1).interfaceOffsets).offset;
				do {
					if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar12 + -2)).interfaceType == Wardraft_Combat_IHittable_TypeInfo) {
						pVVar7 = pWVar8.vtable + *piVar12;
						goto LAB_02c0023c;
					}
					uVar10 = uVar10 - 1;
					piVar12 = piVar12 + 4;
				} while (uVar10 != 0);
			}
			pVVar7 = (VirtualInvokeData *)func_0x025e35b8(pWVar13,Wardraft_Combat_IHittable_TypeInfo,0);
		LAB_02c0023c:
			(*pVVar7.methodPtr)(pWVar13,&pWStack_100,pVVar7.method);
			return true;
		}
		LAB_02c00278:
		ThrowNullReferenceException();
	}

	[CompilerGenerated]
	public static int get_LimbHeadHits()
	{
		if ((Wardraft_Combat_Hitbox_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Combat_Hitbox._LimbHeadHits_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_LimbHeadHits(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Combat_Hitbox_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_Hitbox_TypeInfo,method);
		}
		Wardraft_Combat_Hitbox._LimbHeadHits_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static int get_Grazes()
	{
		if ((Wardraft_Combat_Hitbox_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Combat_Hitbox._Grazes_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Grazes(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Combat_Hitbox_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_Hitbox_TypeInfo,method);
		}
		Wardraft_Combat_Hitbox._Grazes_k__BackingField = value;
		return;
	}

	public static bool TryGraze(Vector3 from, Vector3 dir, float maxDistance, out RaycastHit hit)
	{
		undefined8 *puVar1;
		bool bVar2;
		uint uVar3;
		Wardraft_Combat_Hitbox_c *pWVar4;
		UnityEngine_Object_o *pUVar5;
		UnityEngine_Collider_o *this;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		Wardraft_Combat_Hitbox_StaticFields *pWVar6;
		int iVar7;
		UnityEngine_RaycastHit_array *pUVar8;
		ulong uVar9;
		long lVar10;
		float fVar11;
		float fVar12;
		UnityEngine_RaycastHit_o UStack_c0;

		UStack_c0.m_UV.y = 0.0;
		UStack_c0.m_Collider = 0;
		UStack_c0.m_UV.x = 0.0;
		UStack_c0.m_Point.z = 0.0;
		UStack_c0.m_Normal.x = 0.0;
		UStack_c0.m_Point.x = 0.0;
		UStack_c0.m_Point.y = 0.0;
		UStack_c0.m_FaceID = 0;
		UStack_c0.m_Distance = 0.0;
		UStack_c0.m_Normal.y = 0.0;
		UStack_c0.m_Normal.z = 0.0;
		*(undefined8 *)&(hit.m_UV).y = 0;
		hit.m_Distance = 0.0;
		(hit.m_UV).x = 0.0;
		*(undefined8 *)&(hit.m_Point).z = 0;
		(hit.m_Point).x = 0.0;
		(hit.m_Point).y = 0.0;
		hit.m_FaceID = 0;
		hit.m_Distance = 0.0;
		(hit.m_Normal).y = 0.0;
		(hit.m_Normal).z = 0.0;
		if ((Wardraft_Combat_Hitbox_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_Hitbox_TypeInfo,method);
			method = extraout_x1_00;
		}
		if ((0.0 < maxDistance) && (pWVar6 = Wardraft_Combat_Hitbox_TypeInfo.static_fields, 0.0 < pWVar6.BulletRadius)) {
			if ((Wardraft_Combat_Hitbox_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Combat_Hitbox_TypeInfo,method);
				pWVar6 = Wardraft_Combat_Hitbox_TypeInfo.static_fields;
				method = extraout_x1_01;
			}
			pWVar4 = Wardraft_Combat_Hitbox_TypeInfo;
			if (pWVar6.hitboxMask == -1) {
				if ((Wardraft_Combat_Hitbox_TypeInfo._2).cctor_finished == 0) {
					pWVar4 = func_0x02600b6c(Wardraft_Combat_Hitbox_TypeInfo,method);
				}
				uVar3 = Wardraft_Combat_Hitbox.get_Layer(pWVar4);
				iVar7 = 0;
				if (-1 < (int)uVar3) {
					iVar7 = 1 << (ulong)(uVar3 & 0x1f);
				}
				if ((Wardraft_Combat_Hitbox_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar4 = Wardraft_Combat_Hitbox_TypeInfo;
				Wardraft_Combat_Hitbox.hitboxMask = iVar7;
			}
			if ((pWVar4._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar4 = Wardraft_Combat_Hitbox_TypeInfo;
			}
			pWVar6 = pWVar4.static_fields;
			iVar7 = pWVar6.hitboxMask;
			if (iVar7 != 0) {
				if ((pWVar4._2).cctor_finished == 0) {
					func_0x02600b6c();
					pWVar6 = Wardraft_Combat_Hitbox_TypeInfo.static_fields;
					iVar7 = pWVar6.hitboxMask;
				}
				fVar12 = pWVar6.BulletRadius;
				pUVar8 = pWVar6.grazeHits;
				if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				uVar3 = UnityEngine_Physics.SphereCastNonAlloc(from,fVar12,dir,pUVar8,maxDistance,iVar7,2);
				if (0 < (int)uVar3) {
					uVar9 = 0;
					lVar10 = 0x20;
					fVar12 = 3.4028235e+38;
					do {
						if ((Wardraft_Combat_Hitbox_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pUVar8 = Wardraft_Combat_Hitbox.grazeHits;
						if (pUVar8 == null) {
		LAB_02c007c0:
							ThrowNullReferenceException();
						}
						puVar1 = (undefined8 *)((long)pUVar8.m_Items + lVar10 + -0x20);
						UStack_c0.m_Collider = *(int *)(puVar1 + 5);
						UStack_c0._8_8_ = puVar1[1];
						UStack_c0.m_Point._0_8_ = *puVar1;
						UStack_c0.m_Normal._4_8_ = puVar1[2];
						UStack_c0.m_UV.x = (float)puVar1[4];
						UStack_c0.m_UV.y = (float)((ulong)puVar1[4] >> 0x20);
						UStack_c0.m_FaceID = (uint)puVar1[3];
						UStack_c0.m_Distance = (float)((ulong)puVar1[3] >> 0x20);
						pUVar5 =  UnityEngine_RaycastHit.get_collider(&UStack_c0);
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Object_TypeInfo);
						}
						bVar2 = UnityEngine_Object.op_Equality(pUVar5,null);
						if (((!bVar2) && (fVar11 = UnityEngine_RaycastHit.get_distance(&UStack_c0), 0.0 < fVar11)) && (fVar11 = UnityEngine_RaycastHit.get_distance(&UStack_c0), fVar11 < fVar12)) {
							this = UnityEngine_RaycastHit.get_collider(&UStack_c0);
							if (this == null) goto LAB_02c007c0;
							pUVar5 =  UnityEngine_Component.GetComponent<object>(this,  Method_UnityEngine_Component_GetComponent<Hitbox>__);
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(UnityEngine_Object_TypeInfo);
							}
							bVar2 = UnityEngine_Object.op_Equality(pUVar5,null);
							if (!bVar2) {
								fVar12 = UnityEngine_RaycastHit.get_distance(&UStack_c0);
								*(undefined8 *)&(hit.m_Point).z = UStack_c0._8_8_;
								(hit.m_Point).x = UStack_c0.m_Point.x;
								(hit.m_Point).y = UStack_c0.m_Point.y;
								hit.m_FaceID = UStack_c0.m_FaceID;
								hit.m_Distance = UStack_c0.m_Distance;
								(hit.m_Normal).y = UStack_c0.m_Normal.y;
								(hit.m_Normal).z = UStack_c0.m_Normal.z;
								*(ulong *)&(hit.m_UV).y = CONCAT44(UStack_c0.m_Collider,UStack_c0.m_UV.y);
								hit.m_Distance = UStack_c0.m_Distance;
								(hit.m_UV).x = UStack_c0.m_UV.x;
							}
						}
						uVar9 = uVar9 + 1;
						lVar10 = lVar10 + 0x2c;
					} while (uVar3 != uVar9);
					if (fVar12 != 3.4028235e+38) {
						if ((Wardraft_Combat_Hitbox_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						if ((Wardraft_Combat_Hitbox_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						iVar7 = Wardraft_Combat_Hitbox._Grazes_k__BackingField;
						if ((Wardraft_Combat_Hitbox_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						Wardraft_Combat_Hitbox._Grazes_k__BackingField = iVar7 + 1;
						return true;
					}
				}
			}
		}
		return false;
	}

	public void .ctor()
	{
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
		UnityEngine_RaycastHit_array *pUVar4;
		Wardraft_Combat_Hitbox_StaticFields *pWVar5;
		UnityEngine_RaycastHit_array **ppUVar6;

		pWVar5 = Wardraft_Combat_Hitbox_TypeInfo.static_fields;
		pWVar5.BulletRadius = 0.02;
		pWVar5.hitboxMask = -1;
		pUVar4 = func_0x02600adc(UnityEngine_RaycastHit___TypeInfo,8);
		ppUVar6 = &Wardraft_Combat_Hitbox.grazeHits;
		*ppUVar6 = pUVar4;
		if (iRam0000000006032b30 != 0) {
			puVar1 = (ulong *)(((ulong)ppUVar6 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
			do {
				cVar2 = '\x01';
				bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
				if (bVar3) {
					*puVar1 = *puVar1 | 1L << ((ulong)ppUVar6 >> 0xc & 0x3f);
					cVar2 = ExclusiveMonitorsStatus();
				}
			} while (cVar2 != '\0');
		}
		return;
	}
}

