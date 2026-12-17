// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Weapons
public class Bullet : MonoBehaviour // TypeDefIndex: 90
{
	// Fields
	private Vector3 velocity; // 0x20
	private float despawnTime; // 0x2C
	private LayerMask hitMask; // 0x30
	private ShotContext shot; // 0x38
	private bool whizzed; // 0x60
	public static Action<Vector3, float> PassedLocalHead; // 0x0
	public static Action<Vector3, Vector3, float> PassedLocalHeadPath; // 0x8
	public static float WhizDistance; // 0x10
	[CompilerGenerated]
	private static Action EnemyPassedNear; // 0x18
	public static float FightNearDistance; // 0x20
	public static bool WhizSkipsHits; // 0x24
	public static int WhizSkippedHits; // 0x28
	public static Action<Bullet, Vector3> DevHit; // 0x30
	private int steps; // 0x64
	public static float RemoteCopyMaxMeters; // 0x38
	private bool resolved; // 0x68
	private bool resolvedHasHit; // 0x69
	private bool resolvedHitbox; // 0x6A
	private bool selfPending; // 0x6B
	private int selfPart; // 0x6C
	private Vector3 selfPointW; // 0x70
	private Vector3 selfNormalW; // 0x7C
	private RaycastHit resolvedHit; // 0x88
	private Vector3 resolvedDir; // 0xB4
	private Vector3 startPos; // 0xC0
	private Vector3 startVel; // 0xCC
	private Vector3 resolvedLocalPoint; // 0xD8
	private Transform resolvedT; // 0xE8
	private float resolvedTime; // 0xF0
	private float flown; // 0xF4
	private static int lastSyncFrame; // 0x3C
	private static readonly RaycastHit[] corpseHits; // 0x40
	public static int CorpseHeadHits; // 0x48
	private bool lastGraze; // 0xF8
	private static int grabbableLayer; // 0x4C
	public static Action<Bullet, RaycastHit> DevRaycastHit; // 0x50
	public static Action<Bullet, RaycastHit> DevResolvedHit; // 0x58

	// Properties
	public bool CanDamage { get; }
	public ShotContext Shot { get; }
	private Vector3 Gravity { get; }
	private static int GrabbableLayer { get; }

	// Methods

	public bool get_CanDamage()
	{
		return (this.shot).canDamage;
	}

	[CompilerGenerated]
	public static void add_EnemyPassedNear(Action value)
	{
		bool bVar1;
		System_Delegate_o *pSVar2;
		System_Action_o *pSVar3;
		MethodInfo *extraout_x1;
		System_Action_o *a;

		if ((Wardraft_Weapons_Bullet_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Weapons_Bullet_TypeInfo,method);
		}
		a = Wardraft_Weapons_Bullet.EnemyPassedNear;
		do {
			pSVar2 = System_Delegate.Combine(a,value);
			if (pSVar2 != null) {
				if (pSVar2.klass != System_Action_TypeInfo) {
					ThrowInvalidCastException(pSVar2);
				}
			}
			if ((Wardraft_Weapons_Bullet_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar3 =  func_0x025c3720(&Wardraft_Weapons_Bullet.EnemyPassedNear, pSVar2,a);
			bVar1 = a != pSVar3;
			a = pSVar3;
		} while (bVar1);
		return;
	}

	[CompilerGenerated]
	public static void remove_EnemyPassedNear(Action value)
	{
		bool bVar1;
		System_Delegate_o *pSVar2;
		System_Action_o *pSVar3;
		MethodInfo *extraout_x1;
		System_Action_o *source;

		if ((Wardraft_Weapons_Bullet_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Weapons_Bullet_TypeInfo,method);
		}
		source = Wardraft_Weapons_Bullet.EnemyPassedNear;
		do {
			pSVar2 = System_Delegate.Remove(source,value);
			if (pSVar2 != null) {
				if (pSVar2.klass != System_Action_TypeInfo) {
					ThrowInvalidCastException(pSVar2);
				}
			}
			if ((Wardraft_Weapons_Bullet_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar3 =  func_0x025c3720(&Wardraft_Weapons_Bullet.EnemyPassedNear, pSVar2,source);
			bVar1 = source != pSVar3;
			source = pSVar3;
		} while (bVar1);
		return;
	}

	public ShotContext get_Shot()
	{
		undefined7 uVar1;
		float fVar2;
		float fVar3;
		ushort uVar4;
		undefined2 uVar5;
		float fVar6;
		Wardraft_Weapons_GunData_o *pWVar7;
		Wardraft_Weapons_Gun_o *pWVar8;

		uVar1 = *(undefined7 *)&(this.shot).field_0x21;
		fVar2 = (this.shot).origin.y;
		fVar3 = (this.shot).origin.z;
		uVar4 = (this.shot).sequence;
		uVar5 = *(undefined2 *)&(this.shot).field_0x12;
		fVar6 = (this.shot).origin.x;
		pWVar8 = (this.shot).gun;
		pWVar7 = (this.shot).data;
		__return_storage_ptr__.canDamage = (this.shot).canDamage;
		*(undefined7 *)&__return_storage_ptr__.field_0x21 = uVar1;
		__return_storage_ptr__.gun = pWVar8;
		__return_storage_ptr__.data = pWVar7;
		(__return_storage_ptr__.origin).y = fVar2;
		(__return_storage_ptr__.origin).z = fVar3;
		__return_storage_ptr__.sequence = uVar4;
		*(undefined2 *)&__return_storage_ptr__.field_0x12 = uVar5;
		(__return_storage_ptr__.origin).x = fVar6;
		return;
	}

	public void Launch(Vector3 initialVelocity, float lifetime, LayerMask mask, in ShotContext context)
	{
		undefined7 uVar1;
		ushort uVar2;
		undefined2 uVar3;
		bool bVar4;
		int iVar5;
		int iVar6;
		UnityEngine_Transform_o *pUVar7;
		UnityEngine_Object_o *x;
		UnityEngine_Collider_o *__this_00;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *method_00;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *extraout_x1_05;
		MethodInfo *method_01;
		MethodInfo *extraout_x1_06;
		MethodInfo *pMVar8;
		MethodInfo *method_02;
		System_Action_Bullet__RaycastHit__o *pSVar9;
		UnityEngine_Transform_o **ppUVar10;
		float fVar11;
		float fVar12;
		float fVar13;
		Wardraft_Weapons_GunData_o *pWVar14;
		Wardraft_Weapons_Gun_o *pWVar15;
		float fVar16;
		float fVar17;
		float fVar18;
		float length;
		UnityEngine_Vector3_o UVar19;
		UnityEngine_Vector3_o UVar20;
		UnityEngine_Vector3_o UVar21;
		UnityEngine_Vector3_o dir;
		UnityEngine_RaycastHit_o UStack_150;
		bool abStack_124 [4];
		UnityEngine_RaycastHit_o UStack_120;
		UnityEngine_Vector3_o aUStack_f0 [2];
		uint uStack_d8;
		float fStack_d4;
		float fStack_d0;
		float fStack_cc;
		int iStack_c8;
		UnityEngine_Vector3_o aUStack_c0 [2];
		uint uStack_a8;
		float fStack_a4;
		float fStack_a0;
		float fStack_9c;
		int iStack_98;

		fVar12 = initialVelocity.z;
		fVar18 = initialVelocity.y;
		fVar17 = initialVelocity.x;
		(this.velocity).x = fVar17;
		(this.velocity).y = fVar18;
		(this.velocity).z = fVar12;
		fVar11 = UnityEngine_Time.get_time();
		this.despawnTime = fVar11 + lifetime;
		if (context.canDamage == false) {
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar17 = SQRT(fVar12 * fVar12 + fVar17 * fVar17 + fVar18 * fVar18);
			if (1.0 < fVar17) {
				fVar18 = this.despawnTime;
				fVar12 = UnityEngine_Time.get_time();
				if ((Wardraft_Weapons_Bullet_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar12 = fVar12 + Wardraft_Weapons_Bullet.RemoteCopyMaxMeters / fVar17;
				if (fVar12 <= fVar18) {
					fVar18 = fVar12;
				}
				this.despawnTime = fVar18;
			}
		}
		(this.hitMask).m_Mask = mask.m_Mask;
		uVar1 = *(undefined7 *)&context.field_0x21;
		pWVar15 = context.gun;
		pWVar14 = context.data;
		fVar17 = (context.origin).y;
		fVar18 = (context.origin).z;
		uVar2 = context.sequence;
		uVar3 = *(undefined2 *)&context.field_0x12;
		fVar12 = (context.origin).x;
		(this.shot).canDamage = context.canDamage;
		*(undefined7 *)&(this.shot).field_0x21 = uVar1;
		(this.shot).origin.y = fVar17;
		(this.shot).origin.z = fVar18;
		(this.shot).sequence = uVar2;
		*(undefined2 *)&(this.shot).field_0x12 = uVar3;
		(this.shot).origin.x = fVar12;
		(this.shot).gun = pWVar15;
		(this.shot).data = pWVar14;
		func_0x026009b8(&this.shot,0);
		bVar4 = context.canDamage;
		this.steps = 0;
		this.resolved = false;
		this.whizzed = bVar4;
		if (bVar4 == false) {
			return;
		}
		abStack_124[0] = false;
		UStack_120.m_UV.y = 0.0;
		UStack_120.m_Collider = 0;
		UStack_120.m_UV.x = 0.0;
		UStack_120.m_Point.z = 0.0;
		UStack_120.m_Normal.x = 0.0;
		UStack_120.m_Point.x = 0.0;
		UStack_120.m_Point.y = 0.0;
		UStack_120.m_FaceID = 0;
		UStack_120.m_Distance = 0.0;
		UStack_120.m_Normal.y = 0.0;
		UStack_120.m_Normal.z = 0.0;
		this.resolved = true;
		this.resolvedHasHit = false;
		this.resolvedHitbox = false;
		ppUVar10 = &this.resolvedT;
		*ppUVar10 = 0x0;
		func_0x026009b8(ppUVar10,0);
		this.selfPending = false;
		pUVar7 = UnityEngine_Component.get_transform(this);
		if (pUVar7 != null) {
			UVar19 = UnityEngine_Transform.get_position(pUVar7);
			fVar18 = (this.velocity).x;
			fVar12 = (this.velocity).y;
			fVar17 = (this.velocity).z;
			(this.startPos).x = UVar19.x;
			(this.startPos).y = UVar19.y;
			(this.startPos).z = UVar19.z;
			(this.startVel).x = fVar18;
			(this.startVel).y = fVar12;
			(this.startVel).z = fVar17;
			this.flown = 0.0;
			if ((Wardraft_Weapons_Bullet_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iVar6 = Wardraft_Weapons_Bullet.lastSyncFrame;
			iVar5 = UnityEngine_Time.get_frameCount();
			pMVar8 = extraout_x1;
			if (iVar6 != iVar5) {
				if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				UnityEngine_Physics.SyncTransforms();
				iVar6 = UnityEngine_Time.get_frameCount();
				pMVar8 = extraout_x1_00;
				if ((Wardraft_Weapons_Bullet_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Weapons_Bullet_TypeInfo);
					pMVar8 = extraout_x1_01;
				}
				Wardraft_Weapons_Bullet.lastSyncFrame = iVar6;
			}
			UVar19 = Wardraft_Weapons_Bullet.get_Gravity(this,pMVar8);
			fVar17 = lifetime;
			if (1e-08 <= UVar19.z * UVar19.z + UVar19.x * UVar19.x + UVar19.y * UVar19.y) {
				fVar17 = 0.011111111;
			}
			if (0.0 < lifetime) {
				pMVar8 = extraout_x1_02;
				fVar18 = 0.0;
				do {
					fVar12 = lifetime;
					if (fVar17 + fVar18 <= lifetime) {
						fVar12 = fVar17 + fVar18;
					}
					UVar20 = Wardraft_Weapons_Bullet.PosAt(this,fVar18,UVar19,pMVar8);
					UVar21 = Wardraft_Weapons_Bullet.PosAt(this,fVar12,UVar19,method_00);
					pMVar8 = extraout_x1_03;
					if ((System_Math_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						pMVar8 = extraout_x1_05;
					}
					fVar11 = UVar21.x - UVar20.x;
					fVar13 = UVar21.y - UVar20.y;
					fVar16 = UVar21.z - UVar20.z;
					length = SQRT(fVar16 * fVar16 + fVar11 * fVar11 + fVar13 * fVar13);
					if (1e-06 < length) {
						fVar11 = fVar11 / length;
						fVar13 = fVar13 / length;
						fVar16 = fVar16 / length;
						UVar21.y = fVar13;
						UVar21.x = fVar11;
						UVar21.z = fVar16;
						bVar4 = Wardraft_Weapons_Bullet.CastSegment(this,UVar20,UVar21,length,&UStack_120,abStack_124,method);
						if (abStack_124[0] == false) {
							if (bVar4) {
								fVar17 = UnityEngine_RaycastHit.get_distance(&UStack_120);
								UVar19.y = fVar13;
								UVar19.x = fVar11;
								UVar19.z = fVar16;
								Wardraft_Weapons_Bullet.CorpseHeadCheck(this,UVar20,UVar19,fVar17,method_02);
								this.resolvedHasHit = true;
								(this.resolvedDir).x = fVar11;
								(this.resolvedDir).y = fVar13;
								*(undefined8 *)&(this.resolvedHit).m_UV.y = UStack_120._36_8_;
								(this.resolvedHit).m_Distance = UStack_120.m_Distance;
								(this.resolvedHit).m_UV.x = UStack_120.m_UV.x;
								(this.resolvedHit).m_FaceID = UStack_120.m_FaceID;
								(this.resolvedHit).m_Distance = UStack_120.m_Distance;
								(this.resolvedHit).m_Normal.y = UStack_120.m_Normal.y;
								(this.resolvedHit).m_Normal.z = UStack_120.m_Normal.z;
								*(undefined8 *)&(this.resolvedHit).m_Point.z = UStack_120._8_8_;
								(this.resolvedHit).m_Point.x = UStack_120.m_Point.x;
								(this.resolvedHit).m_Point.y = UStack_120.m_Point.y;
								(this.resolvedDir).z = fVar16;
								fVar17 = UnityEngine_RaycastHit.get_distance(&UStack_120);
								this.resolvedTime = fVar18 + (fVar12 - fVar18) * (fVar17 / length);
								aUStack_c0[0].z = UStack_120.m_Point.z;
								aUStack_c0[1].x = UStack_120.m_Normal.x;
								aUStack_c0[0].x = UStack_120.m_Point.x;
								aUStack_c0[0].y = UStack_120.m_Point.y;
								uStack_a8 = UStack_120.m_FaceID;
								aUStack_c0[1].y = UStack_120.m_Normal.y;
								aUStack_c0[1].z = UStack_120.m_Normal.z;
								fStack_9c = UStack_120.m_UV.y;
								iStack_98 = UStack_120.m_Collider;
								fStack_a4 = UStack_120.m_Distance;
								fStack_a0 = UStack_120.m_UV.x;
								bVar4 = this.lastGraze;
								if ((Wardraft_Combat_Hitbox_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								UStack_150.m_Point.z = aUStack_c0[0].z;
								UStack_150.m_Normal.x = aUStack_c0[1].x;
								UStack_150.m_Point.x = aUStack_c0[0].x;
								UStack_150.m_Point.y = aUStack_c0[0].y;
								UStack_150.m_FaceID = uStack_a8;
								UStack_150.m_Normal.y = aUStack_c0[1].y;
								UStack_150.m_Normal.z = aUStack_c0[1].z;
								UStack_150.m_UV.y = fStack_9c;
								UStack_150.m_Collider = iStack_98;
								UStack_150.m_Distance = fStack_a4;
								UStack_150.m_UV.x = fStack_a0;
								UVar20.y = fVar13;
								UVar20.x = fVar11;
								UVar20.z = fVar16;
								bVar4 = Wardraft_Combat_Hitbox.TryReport(&UStack_150,UVar20,&this.shot,bVar4 != false);
								this.resolvedHitbox = bVar4;
								if ((Wardraft_Weapons_Bullet_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								pSVar9 = Wardraft_Weapons_Bullet.DevResolvedHit;
								if (pSVar9 != null) {
									fStack_cc = UStack_120.m_UV.y;
									iStack_c8 = UStack_120.m_Collider;
									fStack_d0 = UStack_120.m_UV.x;
									aUStack_f0[0].z = UStack_120.m_Point.z;
									aUStack_f0[1].x = UStack_120.m_Normal.x;
									aUStack_f0[0].x = UStack_120.m_Point.x;
									aUStack_f0[0].y = UStack_120.m_Point.y;
									uStack_d8 = UStack_120.m_FaceID;
									fStack_d4 = UStack_120.m_Distance;
									aUStack_f0[1].y = UStack_120.m_Normal.y;
									aUStack_f0[1].z = UStack_120.m_Normal.z;
									aUStack_c0[0].z = UStack_120.m_Point.z;
									aUStack_c0[1].x = UStack_120.m_Normal.x;
									aUStack_c0[0].x = UStack_120.m_Point.x;
									aUStack_c0[0].y = UStack_120.m_Point.y;
									uStack_a8 = UStack_120.m_FaceID;
									aUStack_c0[1].y = UStack_120.m_Normal.y;
									aUStack_c0[1].z = UStack_120.m_Normal.z;
									fStack_9c = UStack_120.m_UV.y;
									iStack_98 = UStack_120.m_Collider;
									fStack_a4 = UStack_120.m_Distance;
									fStack_a0 = UStack_120.m_UV.x;
									(*(code *)pSVar9.invoke_impl)(pSVar9.method_code,this,aUStack_c0,pSVar9.method);
								}
								x =  UnityEngine_RaycastHit.get_collider(&UStack_120);
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c(UnityEngine_Object_TypeInfo);
								}
								bVar4 = UnityEngine_Object.op_Inequality(x,null);
								pUVar7 = 0x0;
								if (bVar4) {
									__this_00 = UnityEngine_RaycastHit.get_collider(&UStack_120);
									if (__this_00 == null) goto LAB_026c68ac;
									pUVar7 = UnityEngine_Component.get_transform(__this_00);
								}
								*ppUVar10 = pUVar7;
								func_0x026009b8(ppUVar10);
								pUVar7 = *ppUVar10;
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar4 = UnityEngine_Object.op_Inequality(pUVar7,null);
								if (!bVar4) {
									return;
								}
								pUVar7 = *ppUVar10;
								UVar19 = UnityEngine_RaycastHit.get_point(&UStack_120);
								if (pUVar7 != null) {
									UVar19 = UnityEngine_Transform.InverseTransformPoint(pUVar7,UVar19);
									(this.resolvedLocalPoint).x = UVar19.x;
									(this.resolvedLocalPoint).y = UVar19.y;
									(this.resolvedLocalPoint).z = UVar19.z;
									return;
								}
								goto LAB_026c68ac;
							}
							dir.y = fVar13;
							dir.x = fVar11;
							dir.z = fVar16;
							Wardraft_Weapons_Bullet.CorpseHeadCheck(this,UVar20,dir,length,method_01);
							pMVar8 = extraout_x1_06;
						}
						else {
							pMVar8 = method_01;
							if (bVar4) {
								this.selfPending = true;
								return;
							}
						}
					}
					fVar18 = fVar12;
				} while (fVar12 < lifetime);
			}
			return;
		}
		LAB_026c68ac:
		ThrowNullReferenceException();
	}

	private void Resolve(float lifetime)
	{
		float fVar1;
		bool bVar2;
		int iVar3;
		int iVar4;
		UnityEngine_Transform_o *pUVar5;
		UnityEngine_Object_o *x;
		UnityEngine_Collider_o *__this_00;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *method_00;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *extraout_x1_05;
		MethodInfo *method_01;
		MethodInfo *extraout_x1_06;
		MethodInfo *pMVar6;
		MethodInfo *method_02;
		MethodInfo *in_x3;
		System_Action_Bullet__RaycastHit__o *pSVar7;
		UnityEngine_Transform_o **ppUVar8;
		float fVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		float fVar13;
		float length;
		UnityEngine_Vector3_o UVar14;
		UnityEngine_Vector3_o UVar15;
		UnityEngine_Vector3_o UVar16;
		UnityEngine_Vector3_o dir;
		UnityEngine_RaycastHit_o UStack_150;
		bool abStack_124 [4];
		UnityEngine_RaycastHit_o UStack_120;
		UnityEngine_Vector3_o aUStack_f0 [2];
		uint uStack_d8;
		float fStack_d4;
		float fStack_d0;
		float fStack_cc;
		int iStack_c8;
		UnityEngine_Vector3_o aUStack_c0 [2];
		uint uStack_a8;
		float fStack_a4;
		float fStack_a0;
		float fStack_9c;
		int iStack_98;

		abStack_124[0] = false;
		UStack_120.m_UV.y = 0.0;
		UStack_120.m_Collider = 0;
		UStack_120.m_UV.x = 0.0;
		UStack_120.m_Point.z = 0.0;
		UStack_120.m_Normal.x = 0.0;
		UStack_120.m_Point.x = 0.0;
		UStack_120.m_Point.y = 0.0;
		UStack_120.m_FaceID = 0;
		UStack_120.m_Distance = 0.0;
		UStack_120.m_Normal.y = 0.0;
		UStack_120.m_Normal.z = 0.0;
		this.resolved = true;
		this.resolvedHasHit = false;
		this.resolvedHitbox = false;
		ppUVar8 = &this.resolvedT;
		*ppUVar8 = 0x0;
		func_0x026009b8(ppUVar8,0);
		this.selfPending = false;
		pUVar5 = UnityEngine_Component.get_transform(this);
		if (pUVar5 != null) {
			UVar14 = UnityEngine_Transform.get_position(pUVar5);
			fVar13 = (this.velocity).x;
			fVar1 = (this.velocity).y;
			fVar10 = (this.velocity).z;
			(this.startPos).x = UVar14.x;
			(this.startPos).y = UVar14.y;
			(this.startPos).z = UVar14.z;
			(this.startVel).x = fVar13;
			(this.startVel).y = fVar1;
			(this.startVel).z = fVar10;
			this.flown = 0.0;
			if ((Wardraft_Weapons_Bullet_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iVar4 = Wardraft_Weapons_Bullet.lastSyncFrame;
			iVar3 = UnityEngine_Time.get_frameCount();
			pMVar6 = extraout_x1;
			if (iVar4 != iVar3) {
				if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				UnityEngine_Physics.SyncTransforms();
				iVar4 = UnityEngine_Time.get_frameCount();
				pMVar6 = extraout_x1_00;
				if ((Wardraft_Weapons_Bullet_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Weapons_Bullet_TypeInfo);
					pMVar6 = extraout_x1_01;
				}
				Wardraft_Weapons_Bullet.lastSyncFrame = iVar4;
			}
			UVar14 = Wardraft_Weapons_Bullet.get_Gravity(this,pMVar6);
			fVar10 = lifetime;
			if (1e-08 <= UVar14.z * UVar14.z + UVar14.x * UVar14.x + UVar14.y * UVar14.y) {
				fVar10 = 0.011111111;
			}
			if (0.0 < lifetime) {
				pMVar6 = extraout_x1_02;
				fVar13 = 0.0;
				do {
					fVar1 = lifetime;
					if (fVar10 + fVar13 <= lifetime) {
						fVar1 = fVar10 + fVar13;
					}
					UVar15 = Wardraft_Weapons_Bullet.PosAt(this,fVar13,UVar14,pMVar6);
					UVar16 = Wardraft_Weapons_Bullet.PosAt(this,fVar1,UVar14,method_00);
					pMVar6 = extraout_x1_03;
					if ((System_Math_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						pMVar6 = extraout_x1_05;
					}
					fVar9 = UVar16.x - UVar15.x;
					fVar11 = UVar16.y - UVar15.y;
					fVar12 = UVar16.z - UVar15.z;
					length = SQRT(fVar12 * fVar12 + fVar9 * fVar9 + fVar11 * fVar11);
					if (1e-06 < length) {
						fVar9 = fVar9 / length;
						fVar11 = fVar11 / length;
						fVar12 = fVar12 / length;
						UVar16.y = fVar11;
						UVar16.x = fVar9;
						UVar16.z = fVar12;
						bVar2 = Wardraft_Weapons_Bullet.CastSegment(this,UVar15,UVar16,length,&UStack_120,abStack_124,in_x3);
						if (abStack_124[0] == false) {
							if (bVar2) {
								fVar10 = UnityEngine_RaycastHit.get_distance(&UStack_120);
								UVar14.y = fVar11;
								UVar14.x = fVar9;
								UVar14.z = fVar12;
								Wardraft_Weapons_Bullet.CorpseHeadCheck(this,UVar15,UVar14,fVar10,method_02);
								this.resolvedHasHit = true;
								(this.resolvedDir).x = fVar9;
								(this.resolvedDir).y = fVar11;
								*(undefined8 *)&(this.resolvedHit).m_UV.y = UStack_120._36_8_;
								(this.resolvedHit).m_Distance = UStack_120.m_Distance;
								(this.resolvedHit).m_UV.x = UStack_120.m_UV.x;
								(this.resolvedHit).m_FaceID = UStack_120.m_FaceID;
								(this.resolvedHit).m_Distance = UStack_120.m_Distance;
								(this.resolvedHit).m_Normal.y = UStack_120.m_Normal.y;
								(this.resolvedHit).m_Normal.z = UStack_120.m_Normal.z;
								*(undefined8 *)&(this.resolvedHit).m_Point.z = UStack_120._8_8_;
								(this.resolvedHit).m_Point.x = UStack_120.m_Point.x;
								(this.resolvedHit).m_Point.y = UStack_120.m_Point.y;
								(this.resolvedDir).z = fVar12;
								fVar10 = UnityEngine_RaycastHit.get_distance(&UStack_120);
								this.resolvedTime = fVar13 + (fVar1 - fVar13) * (fVar10 / length);
								aUStack_c0[0].z = UStack_120.m_Point.z;
								aUStack_c0[1].x = UStack_120.m_Normal.x;
								aUStack_c0[0].x = UStack_120.m_Point.x;
								aUStack_c0[0].y = UStack_120.m_Point.y;
								uStack_a8 = UStack_120.m_FaceID;
								aUStack_c0[1].y = UStack_120.m_Normal.y;
								aUStack_c0[1].z = UStack_120.m_Normal.z;
								fStack_9c = UStack_120.m_UV.y;
								iStack_98 = UStack_120.m_Collider;
								fStack_a4 = UStack_120.m_Distance;
								fStack_a0 = UStack_120.m_UV.x;
								bVar2 = this.lastGraze;
								if ((Wardraft_Combat_Hitbox_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								UStack_150.m_Point.z = aUStack_c0[0].z;
								UStack_150.m_Normal.x = aUStack_c0[1].x;
								UStack_150.m_Point.x = aUStack_c0[0].x;
								UStack_150.m_Point.y = aUStack_c0[0].y;
								UStack_150.m_FaceID = uStack_a8;
								UStack_150.m_Normal.y = aUStack_c0[1].y;
								UStack_150.m_Normal.z = aUStack_c0[1].z;
								UStack_150.m_UV.y = fStack_9c;
								UStack_150.m_Collider = iStack_98;
								UStack_150.m_Distance = fStack_a4;
								UStack_150.m_UV.x = fStack_a0;
								UVar15.y = fVar11;
								UVar15.x = fVar9;
								UVar15.z = fVar12;
								bVar2 = Wardraft_Combat_Hitbox.TryReport(&UStack_150,UVar15,&this.shot,bVar2 != false);
								this.resolvedHitbox = bVar2;
								if ((Wardraft_Weapons_Bullet_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								pSVar7 = Wardraft_Weapons_Bullet.DevResolvedHit;
								if (pSVar7 != null) {
									fStack_cc = UStack_120.m_UV.y;
									iStack_c8 = UStack_120.m_Collider;
									fStack_d0 = UStack_120.m_UV.x;
									aUStack_f0[0].z = UStack_120.m_Point.z;
									aUStack_f0[1].x = UStack_120.m_Normal.x;
									aUStack_f0[0].x = UStack_120.m_Point.x;
									aUStack_f0[0].y = UStack_120.m_Point.y;
									uStack_d8 = UStack_120.m_FaceID;
									fStack_d4 = UStack_120.m_Distance;
									aUStack_f0[1].y = UStack_120.m_Normal.y;
									aUStack_f0[1].z = UStack_120.m_Normal.z;
									aUStack_c0[0].z = UStack_120.m_Point.z;
									aUStack_c0[1].x = UStack_120.m_Normal.x;
									aUStack_c0[0].x = UStack_120.m_Point.x;
									aUStack_c0[0].y = UStack_120.m_Point.y;
									uStack_a8 = UStack_120.m_FaceID;
									aUStack_c0[1].y = UStack_120.m_Normal.y;
									aUStack_c0[1].z = UStack_120.m_Normal.z;
									fStack_9c = UStack_120.m_UV.y;
									iStack_98 = UStack_120.m_Collider;
									fStack_a4 = UStack_120.m_Distance;
									fStack_a0 = UStack_120.m_UV.x;
									(*(code *)pSVar7.invoke_impl)(pSVar7.method_code,this,aUStack_c0,pSVar7.method);
								}
								x =  UnityEngine_RaycastHit.get_collider(&UStack_120);
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c(UnityEngine_Object_TypeInfo);
								}
								bVar2 = UnityEngine_Object.op_Inequality(x,null);
								pUVar5 = 0x0;
								if (bVar2) {
									__this_00 = UnityEngine_RaycastHit.get_collider(&UStack_120);
									if (__this_00 == null) goto LAB_026c68ac;
									pUVar5 = UnityEngine_Component.get_transform(__this_00);
								}
								*ppUVar8 = pUVar5;
								func_0x026009b8(ppUVar8);
								pUVar5 = *ppUVar8;
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar2 = UnityEngine_Object.op_Inequality(pUVar5,null);
								if (!bVar2) {
									return;
								}
								pUVar5 = *ppUVar8;
								UVar14 = UnityEngine_RaycastHit.get_point(&UStack_120);
								if (pUVar5 != null) {
									UVar14 = UnityEngine_Transform.InverseTransformPoint(pUVar5,UVar14);
									(this.resolvedLocalPoint).x = UVar14.x;
									(this.resolvedLocalPoint).y = UVar14.y;
									(this.resolvedLocalPoint).z = UVar14.z;
									return;
								}
								goto LAB_026c68ac;
							}
							dir.y = fVar11;
							dir.x = fVar9;
							dir.z = fVar12;
							Wardraft_Weapons_Bullet.CorpseHeadCheck(this,UVar15,dir,length,method_01);
							pMVar6 = extraout_x1_06;
						}
						else {
							pMVar6 = method_01;
							if (bVar2) {
								this.selfPending = true;
								return;
							}
						}
					}
					fVar13 = fVar1;
				} while (fVar1 < lifetime);
			}
			return;
		}
		LAB_026c68ac:
		ThrowNullReferenceException();
	}

	private void CorpseHeadCheck(Vector3 from, Vector3 dir, float length)
	{
		bool bVar1;
		uint uVar2;
		UnityEngine_Collider_o *c;
		Wardraft_Combat_CorpseView_o *__this_00;
		Wardraft_Combat_Gore_GoreHeadView_o *pWVar3;
		UnityEngine_Object_o *pUVar4;
		UnityEngine_Transform_o *pUVar5;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;
		Wardraft_Combat_Gore_HeadGore_StaticFields *pWVar6;
		UnityEngine_RaycastHit_array *pUVar7;
		Wardraft_Combat_PlayerCombatState_o *pWVar8;
		System_Collections_Generic_List_object__o *__this_01;
		int index;
		Wardraft_Combat_PlayerHitboxes_o *x;
		ulong uVar9;
		long lVar10;
		float fVar11;
		float fVar12;
		float fVar13;
		float fVar14;
		UnityEngine_Vector3_o UVar15;

		if ((length <= 0.0) || ((this.shot).canDamage == false)) {
			return;
		}
		if ((Wardraft_Weapons_Bullet_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Weapons_Bullet_TypeInfo,method);
			method = extraout_x1_00;
		}
		pUVar7 = Wardraft_Weapons_Bullet.corpseHits;
		if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Physics_TypeInfo,method);
		}
		method_00 = 0x0;
		uVar2 = UnityEngine_Physics.RaycastNonAlloc(from,dir,pUVar7,length,0x4000,1);
		if (0 < (int)uVar2) {
			uVar9 = 0;
			lVar10 = 0x20;
			do {
				if ((Wardraft_Weapons_Bullet_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pUVar7 = Wardraft_Weapons_Bullet.corpseHits;
				if (pUVar7 == null) goto LAB_026c72ec;
				if ((uint)pUVar7.Length <= uVar9) goto LAB_026c72f0;
				c = UnityEngine_RaycastHit.get_collider(((long)pUVar7.m_Items + lVar10 + -0x20));
				if ((Wardraft_Combat_CorpseView_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Combat_CorpseView_TypeInfo);
				}
				__this_00 = Wardraft_Combat_CorpseView.OfHeadCollider(c);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar1 = UnityEngine_Object.op_Inequality(__this_00,null);
				pWVar8 = 0x0;
				if (bVar1) {
					if (__this_00 == null) goto LAB_026c72ec;
					pWVar8 = __this_00._Owner_k__BackingField;
				}
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Equality(pWVar8,null);
				if (!bVar1) {
					if (pWVar8 == null) goto LAB_026c72ec;
					if (((pWVar8._IsDead_k__BackingField != false) && (pWVar8._IsLocal_k__BackingField == false)) && (pWVar8._Network_k__BackingField != null)) {
						x = pWVar8.hitboxes;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar1 = UnityEngine_Object.op_Equality(x,null);
						if (!bVar1) {
							if (__this_00 == null) goto LAB_026c72ec;
							pWVar3 =  UnityEngine_Component.GetComponent<object>(__this_00,  Method_UnityEngine_Component_GetComponent<GoreHeadView>__);
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(UnityEngine_Object_TypeInfo);
							}
							bVar1 = UnityEngine_Object.op_Inequality(pWVar3,null);
							if (bVar1) {
								if (pWVar3 == null) goto LAB_026c72ec;
								pUVar4 =  Wardraft_Combat_Gore_GoreHeadView.get_LooseHead(pWVar3);
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c(UnityEngine_Object_TypeInfo);
								}
								bVar1 = UnityEngine_Object.op_Inequality(pUVar4,null);
								if (bVar1) goto LAB_026c7110;
							}
							if (pWVar8.hitboxes == null) {
		LAB_026c72ec:
								ThrowNullReferenceException();
							}
							pUVar5 = Wardraft_Combat_PlayerHitboxes.Bone(pWVar8.hitboxes,0);
							pUVar5 = Wardraft_Combat_CorpseView.MapBone(__this_00,pUVar5);
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(UnityEngine_Object_TypeInfo);
							}
							bVar1 = UnityEngine_Object.op_Equality(pUVar5,null);
							if (!bVar1) {
								if ((Wardraft_Weapons_Bullet_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								pUVar7 = Wardraft_Weapons_Bullet.corpseHits;
								if (pUVar7 == null) goto LAB_026c72ec;
								if ((uint)pUVar7.Length <= uVar9) {
		LAB_026c72f0:
									ThrowIndexOutOfRangeException();
								}
								UVar15 = UnityEngine_RaycastHit.get_point( ((long)pUVar7.m_Items + lVar10 + -0x20));
								Wardraft_Weapons_Bullet.ReportCorpseHead(this,pWVar8,pUVar5,UVar15,dir,method_00);
							}
						}
					}
				}
		LAB_026c7110:
				uVar9 = uVar9 + 1;
				lVar10 = lVar10 + 0x2c;
			} while (uVar2 != uVar9);
		}
		if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		__this_01 =  Wardraft_Combat_Gore_GoreHeadView.Active;
		if (__this_01 != null) {
			if (0 < __this_01._size) {
				index = 0;
				do {
					pWVar3 =  System_Collections_Generic_List<object>.get_Item(__this_01,index,  Method_System_Collections_Generic_List<GoreHeadView>_get_Item__);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					bVar1 = UnityEngine_Object.op_Equality(pWVar3,null);
					if (!bVar1) {
						if (pWVar3 == null) goto LAB_026c78a8;
						pUVar4 =  Wardraft_Combat_Gore_GoreHeadView.get_LooseHead(pWVar3);
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Object_TypeInfo);
						}
						bVar1 = UnityEngine_Object.op_Equality(pUVar4,null);
						if (!bVar1) {
							pUVar5 = Wardraft_Combat_Gore_GoreHeadView.get_CurrentHeadFrame(pWVar3);
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(UnityEngine_Object_TypeInfo);
							}
							bVar1 = UnityEngine_Object.op_Equality(pUVar5,null);
							if (!bVar1) {
								if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								if (pUVar5 == null) goto LAB_026c78a8;
								pWVar6 = Wardraft_Combat_Gore_HeadGore_TypeInfo.static_fields;
								UVar15 = UnityEngine_Transform.TransformPoint(pUVar5,(pWVar6.Center).x,(pWVar6.Center).y,(pWVar6.Center).z);
								fVar13 = from.x - UVar15.x;
								fVar14 = from.y - UVar15.y;
								fVar12 = from.z - UVar15.z;
								fVar11 = dir.z * fVar12 + dir.x * fVar13 + dir.y * fVar14;
								if (((fVar11 < 0.0) && (fVar12 = fVar12 * fVar12 + fVar13 * fVar13 + fVar14 * fVar14 + -0.009025, 0.0 < fVar12)) && ((fVar12 = fVar11 * fVar11 - fVar12, 0.0 <= fVar12 && (fVar11 = -fVar11 - SQRT(fVar12), fVar11 <= length)))) {
									pUVar4 =  UnityEngine_Component.GetComponentInParent<object>(pWVar3,  Method_UnityEngine_Component_GetComponentInParent<CorpseView>__);
									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c(UnityEngine_Object_TypeInfo);
									}
									bVar1 = UnityEngine_Object.op_Inequality(pUVar4,null);
									pWVar8 = 0x0;
									if (bVar1) {
										if (pUVar4 == null) goto LAB_026c78a8;
										pWVar8 = pUVar4[5].monitor;
									}
									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									bVar1 = UnityEngine_Object.op_Equality(pWVar8,null);
									if (!bVar1) {
										if (pWVar8 == null) goto LAB_026c78a8;
										if (((pWVar8._IsDead_k__BackingField != false) && (pWVar8._IsLocal_k__BackingField == false)) && (pWVar8._Network_k__BackingField != null)) {
											UVar15.x = from.x + dir.x * fVar11;
											UVar15.y = from.y + dir.y * fVar11;
											UVar15.z = from.z + dir.z * fVar11;
											Wardraft_Weapons_Bullet.ReportCorpseHead(this,pWVar8,pUVar5,UVar15,dir,method_00);
										}
									}
								}
							}
						}
					}
					index = index + 1;
				} while (index < __this_01._size);
			}
			return;
		}
		LAB_026c78a8:
		ThrowNullReferenceException();
	}

	private void ReportCorpseHead(PlayerCombatState owner, Transform frame, Vector3 p, Vector3 dir)
	{
		bool bVar1;
		byte kind;
		Wardraft_Combat_Gore_GoreSettings_o *s;
		Wardraft_Weapons_GunData_o *pWVar2;
		Wardraft_Weapons_GunData_o *pWVar3;
		float fVar4;
		float fVar5;
		float fVar6;
		Wardraft_Combat_Gore_GoreHit_o WStack_88;

		WStack_88.kind = 0;
		WStack_88.energy = 0;
		WStack_88.px = 0;
		WStack_88.py = 0;
		WStack_88.pz = 0;
		WStack_88.dx = 0;
		WStack_88.dy = 0;
		WStack_88.dz = 0;
		pWVar2 = (this.shot).data;
		fVar4 = (this.shot).origin.x;
		fVar5 = (this.shot).origin.y;
		fVar6 = (this.shot).origin.z;
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		s = Wardraft_Combat_Gore_GoreSettings.Get();
		pWVar3 = (this.shot).data;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar3,null);
		if (bVar1) {
			pWVar3 = (this.shot).data;
			if (pWVar3 == null) goto LAB_026c7554;
			bVar1 = 1 < pWVar3.pelletsPerShot;
		}
		else {
			bVar1 = false;
		}
		fVar4 = fVar4 - p.x;
		fVar5 = fVar5 - p.y;
		fVar6 = fVar6 - p.z;
		if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		fVar4 = Wardraft_Combat_Gore_HeadGore.GunEnergy(pWVar2,SQRT(fVar6 * fVar6 + fVar4 * fVar4 + fVar5 * fVar5),s,bVar1);
		pWVar2 = (this.shot).data;
		if ((Wardraft_Combat_Gore_GoreSystem_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		kind = Wardraft_Combat_Gore_GoreSystem.KindOf(pWVar2);
		WStack_88 = Wardraft_Combat_Gore_GoreSystem.BulletHitOnFrame(frame,p,dir,fVar4,kind);
		if ((owner != null) && (owner._Network_k__BackingField != null)) {
			Wardraft_Combat_CombatNetwork.ReportCorpseHit(owner._Network_k__BackingField,owner,&WStack_88,p,true);
			if ((Wardraft_Weapons_Bullet_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Weapons_Bullet.CorpseHeadHits = Wardraft_Weapons_Bullet.CorpseHeadHits + 1;
			return;
		}
		LAB_026c7554:
		ThrowNullReferenceException();
	}

	private void LooseHeadCheck(Vector3 from, Vector3 dir, float length)
	{
		bool bVar1;
		Wardraft_Combat_Gore_GoreHeadView_o *__this_00;
		UnityEngine_Object_o *pUVar2;
		UnityEngine_Transform_o *__this_01;
		MethodInfo *extraout_x1;
		MethodInfo *in_x3;
		Wardraft_Combat_Gore_HeadGore_StaticFields *pWVar3;
		System_Collections_Generic_List_object__o *__this_02;
		int index;
		Wardraft_Combat_PlayerCombatState_o *owner;
		float fVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		UnityEngine_Vector3_o UVar8;

		if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_Gore_GoreHeadView_TypeInfo,method);
		}
		__this_02 =  Wardraft_Combat_Gore_GoreHeadView.Active;
		if (__this_02 != null) {
			if (0 < __this_02._size) {
				index = 0;
				do {
					__this_00 =  System_Collections_Generic_List<object>.get_Item(__this_02,index,  Method_System_Collections_Generic_List<GoreHeadView>_get_Item__);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					bVar1 = UnityEngine_Object.op_Equality(__this_00,null);
					if (!bVar1) {
						if (__this_00 == null) goto LAB_026c78a8;
						pUVar2 =  Wardraft_Combat_Gore_GoreHeadView.get_LooseHead(__this_00);
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Object_TypeInfo);
						}
						bVar1 = UnityEngine_Object.op_Equality(pUVar2,null);
						if (!bVar1) {
							__this_01 = Wardraft_Combat_Gore_GoreHeadView.get_CurrentHeadFrame(__this_00);
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(UnityEngine_Object_TypeInfo);
							}
							bVar1 = UnityEngine_Object.op_Equality(__this_01,null);
							if (!bVar1) {
								if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								if (__this_01 == null) goto LAB_026c78a8;
								pWVar3 = Wardraft_Combat_Gore_HeadGore_TypeInfo.static_fields;
								UVar8 = UnityEngine_Transform.TransformPoint(__this_01,(pWVar3.Center).x,(pWVar3.Center).y,(pWVar3.Center).z);
								fVar6 = from.x - UVar8.x;
								fVar7 = from.y - UVar8.y;
								fVar5 = from.z - UVar8.z;
								fVar4 = dir.z * fVar5 + dir.x * fVar6 + dir.y * fVar7;
								if ((((fVar4 < 0.0) && (fVar5 = fVar5 * fVar5 + fVar6 * fVar6 + fVar7 * fVar7 + -0.009025, 0.0 < fVar5)) && (fVar5 = fVar4 * fVar4 - fVar5, 0.0 <= fVar5)) && (fVar4 = -fVar4 - SQRT(fVar5), fVar4 <= length)) {
									pUVar2 =  UnityEngine_Component.GetComponentInParent<object>(__this_00,  Method_UnityEngine_Component_GetComponentInParent<CorpseView>__);
									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c(UnityEngine_Object_TypeInfo);
									}
									bVar1 = UnityEngine_Object.op_Inequality(pUVar2,null);
									owner = 0x0;
									if (bVar1) {
										if (pUVar2 == null) goto LAB_026c78a8;
										owner = pUVar2[5].monitor;
									}
									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									bVar1 = UnityEngine_Object.op_Equality(owner,null);
									if (!bVar1) {
										if (owner == null) goto LAB_026c78a8;
										if (((owner._IsDead_k__BackingField != false) && (owner._IsLocal_k__BackingField == false)) && (owner._Network_k__BackingField != null)) {
											UVar8.x = from.x + dir.x * fVar4;
											UVar8.y = from.y + dir.y * fVar4;
											UVar8.z = from.z + dir.z * fVar4;
											Wardraft_Weapons_Bullet.ReportCorpseHead(this,owner,__this_01,UVar8,dir,in_x3);
										}
									}
								}
							}
						}
					}
					index = index + 1;
				} while (index < __this_02._size);
			}
			return;
		}
		LAB_026c78a8:
		ThrowNullReferenceException();
	}

	private Vector3 get_Gravity()
	{
		bool bVar1;
		MethodInfo *extraout_x1;
		Wardraft_Weapons_GunData_o *pWVar2;
		float fVar3;
		float fVar4;
		float fVar5;
		float fVar6;
		UnityEngine_Vector3_o UVar7;

		pWVar2 = (this.shot).data;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar2,null);
		if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Physics_TypeInfo);
		}
		UVar7 = UnityEngine_Physics.get_gravity();
		fVar5 = UVar7.z;
		fVar4 = UVar7.y;
		fVar3 = UVar7.x;
		if (bVar1) {
			pWVar2 = (this.shot).data;
			fVar6 = pWVar2.bulletGravity;
			fVar3 = fVar3 * fVar6;
			fVar4 = fVar4 * fVar6;
			fVar5 = fVar5 * fVar6;
		}
		UVar7.y = fVar4;
		UVar7.x = fVar3;
		UVar7.z = fVar5;
		return UVar7;
	}

	private Vector3 PosAt(float t, Vector3 g)
	{
		float fVar1;
		undefined4 uVar2;
		undefined4 uVar3;
		undefined4 uVar4;
		undefined4 uVar5;
		UnityEngine_Vector3_o UVar6;

		uVar4 = (this.startVel).x;
		uVar5 = (this.startVel).y;
		uVar2 = (this.startPos).x;
		uVar3 = (this.startPos).y;
		fVar1 = t * 0.5 * t;
		UVar6.x = g.x * fVar1 + (float)uVar2 + (float)uVar4 * t;
		UVar6.z = g.z * fVar1 + (this.startPos).z + (this.startVel).z * t;
		UVar6.y = g.y * fVar1 + (float)uVar3 + (float)uVar5 * t;
		return UVar6;
	}

	private static bool TryGrazeBefore(Vector3 cur, Vector3 dir, bool worldHit, RaycastHit exact, float left, out RaycastHit graze)
	{
		undefined8 *puVar1;
		bool bVar2;
		uint uVar3;
		UnityEngine_Object_o *pUVar4;
		UnityEngine_Collider_o *pUVar5;
		Wardraft_Combat_Hitbox_c *pWVar6;
		Wardraft_Combat_Hitbox_StaticFields *pWVar7;
		int iVar8;
		UnityEngine_RaycastHit_array *pUVar9;
		ulong uVar10;
		long lVar11;
		float fVar12;
		float fVar13;
		UnityEngine_RaycastHit_o UStack_c0;

		*(undefined8 *)&(graze.m_UV).y = 0;
		graze.m_Distance = 0.0;
		(graze.m_UV).x = 0.0;
		*(undefined8 *)&(graze.m_Point).z = 0;
		(graze.m_Point).x = 0.0;
		(graze.m_Point).y = 0.0;
		graze.m_FaceID = 0;
		graze.m_Distance = 0.0;
		(graze.m_Normal).y = 0.0;
		(graze.m_Normal).z = 0.0;
		if (worldHit) {
			pUVar4 = UnityEngine_RaycastHit.get_collider(exact);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar2 = UnityEngine_Object.op_Inequality(pUVar4,null);
			if (bVar2) {
				pUVar5 = UnityEngine_RaycastHit.get_collider(exact);
				pUVar4 =  UnityEngine_Component.GetComponent<object>(pUVar5, Method_UnityEngine_Component_GetComponent<Hitbox>__);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar2 = UnityEngine_Object.op_Inequality(pUVar4,null);
				if (bVar2) {
					return false;
				}
			}
			left = UnityEngine_RaycastHit.get_distance(exact);
		}
		if ((Wardraft_Combat_Hitbox_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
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
		*(undefined8 *)&(graze.m_UV).y = 0;
		graze.m_Distance = 0.0;
		(graze.m_UV).x = 0.0;
		*(undefined8 *)&(graze.m_Point).z = 0;
		(graze.m_Point).x = 0.0;
		(graze.m_Point).y = 0.0;
		graze.m_FaceID = 0;
		graze.m_Distance = 0.0;
		(graze.m_Normal).y = 0.0;
		(graze.m_Normal).z = 0.0;
		if ((Wardraft_Combat_Hitbox_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((0.0 < left) && (pWVar7 = Wardraft_Combat_Hitbox_TypeInfo.static_fields, 0.0 < pWVar7.BulletRadius)) {
			if ((Wardraft_Combat_Hitbox_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar7 = Wardraft_Combat_Hitbox_TypeInfo.static_fields;
			}
			pWVar6 = Wardraft_Combat_Hitbox_TypeInfo;
			if (pWVar7.hitboxMask == -1) {
				if ((Wardraft_Combat_Hitbox_TypeInfo._2).cctor_finished == 0) {
					pWVar6 = func_0x02600b6c();
				}
				uVar3 = Wardraft_Combat_Hitbox.get_Layer(pWVar6);
				iVar8 = 0;
				if (-1 < (int)uVar3) {
					iVar8 = 1 << (ulong)(uVar3 & 0x1f);
				}
				if ((Wardraft_Combat_Hitbox_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar6 = Wardraft_Combat_Hitbox_TypeInfo;
				Wardraft_Combat_Hitbox.hitboxMask = iVar8;
			}
			if ((pWVar6._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar6 = Wardraft_Combat_Hitbox_TypeInfo;
			}
			pWVar7 = pWVar6.static_fields;
			iVar8 = pWVar7.hitboxMask;
			if (iVar8 != 0) {
				if ((pWVar6._2).cctor_finished == 0) {
					func_0x02600b6c();
					pWVar7 = Wardraft_Combat_Hitbox_TypeInfo.static_fields;
					iVar8 = pWVar7.hitboxMask;
				}
				fVar13 = pWVar7.BulletRadius;
				pUVar9 = pWVar7.grazeHits;
				if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				uVar3 = UnityEngine_Physics.SphereCastNonAlloc(cur,fVar13,dir,pUVar9,left,iVar8,2);
				if (0 < (int)uVar3) {
					uVar10 = 0;
					lVar11 = 0x20;
					fVar13 = 3.4028235e+38;
					do {
						if ((Wardraft_Combat_Hitbox_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pUVar9 = Wardraft_Combat_Hitbox.grazeHits;
						if (pUVar9 == null) {
		LAB_02c007c0:
							ThrowNullReferenceException();
						}
						puVar1 = (undefined8 *)((long)pUVar9.m_Items + lVar11 + -0x20);
						UStack_c0.m_Collider = *(int *)(puVar1 + 5);
						UStack_c0._8_8_ = puVar1[1];
						UStack_c0.m_Point._0_8_ = *puVar1;
						UStack_c0.m_Normal._4_8_ = puVar1[2];
						UStack_c0.m_UV.x = (float)puVar1[4];
						UStack_c0.m_UV.y = (float)((ulong)puVar1[4] >> 0x20);
						UStack_c0.m_FaceID = (uint)puVar1[3];
						UStack_c0.m_Distance = (float)((ulong)puVar1[3] >> 0x20);
						pUVar4 =  UnityEngine_RaycastHit.get_collider(&UStack_c0);
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Object_TypeInfo);
						}
						bVar2 = UnityEngine_Object.op_Equality(pUVar4,null);
						if (((!bVar2) && (fVar12 = UnityEngine_RaycastHit.get_distance(&UStack_c0), 0.0 < fVar12)) && (fVar12 = UnityEngine_RaycastHit.get_distance(&UStack_c0), fVar12 < fVar13)) {
							pUVar5 = UnityEngine_RaycastHit.get_collider(&UStack_c0);
							if (pUVar5 == null) goto LAB_02c007c0;
							pUVar4 =  UnityEngine_Component.GetComponent<object>(pUVar5,  Method_UnityEngine_Component_GetComponent<Hitbox>__);
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(UnityEngine_Object_TypeInfo);
							}
							bVar2 = UnityEngine_Object.op_Equality(pUVar4,null);
							if (!bVar2) {
								fVar13 = UnityEngine_RaycastHit.get_distance(&UStack_c0);
								*(undefined8 *)&(graze.m_Point).z = UStack_c0._8_8_;
								(graze.m_Point).x = UStack_c0.m_Point.x;
								(graze.m_Point).y = UStack_c0.m_Point.y;
								graze.m_FaceID = UStack_c0.m_FaceID;
								graze.m_Distance = UStack_c0.m_Distance;
								(graze.m_Normal).y = UStack_c0.m_Normal.y;
								(graze.m_Normal).z = UStack_c0.m_Normal.z;
								*(ulong *)&(graze.m_UV).y = CONCAT44(UStack_c0.m_Collider,UStack_c0.m_UV.y);
								graze.m_Distance = UStack_c0.m_Distance;
								(graze.m_UV).x = UStack_c0.m_UV.x;
							}
						}
						uVar10 = uVar10 + 1;
						lVar11 = lVar11 + 0x2c;
					} while (uVar3 != uVar10);
					if (fVar13 != 3.4028235e+38) {
						if ((Wardraft_Combat_Hitbox_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						if ((Wardraft_Combat_Hitbox_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						iVar8 = Wardraft_Combat_Hitbox._Grazes_k__BackingField;
						if ((Wardraft_Combat_Hitbox_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						Wardraft_Combat_Hitbox._Grazes_k__BackingField = iVar8 + 1;
						return true;
					}
				}
			}
		}
		return false;
	}

	private bool CastSegment(Vector3 from, Vector3 dir, float length, out RaycastHit hit, out bool self)
	{
		ushort uVar1;
		bool bVar2;
		bool bVar3;
		int iVar4;
		UnityEngine_Collider_o *pUVar5;
		Il2CppObject *pIVar6;
		VirtualInvokeData *pVVar7;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;
		Il2CppClass *pIVar8;
		ulong uVar9;
		int *piVar10;
		Wardraft_Weapons_Gun_o *gun;
		uint uVar11;
		float fVar12;
		undefined4 uVar13;
		undefined4 uVar14;
		undefined4 uVar15;
		float fVar16;
		float fVar17;
		float fVar18;
		float fVar19;
		float fVar20;
		float fVar21;
		float fVar22;
		float fVar23;
		float fVar24;
		UnityEngine_Vector3_o UVar25;
		UnityEngine_Vector3_o a;
		UnityEngine_Vector3_o cur;
		UnityEngine_Vector3_o b;
		float fStack_158;
		float fStack_154;
		UnityEngine_RaycastHit_o UStack_150;
		UnityEngine_Vector3_o aUStack_120 [2];
		uint uStack_108;
		float fStack_104;
		float fStack_100;
		float fStack_fc;
		int iStack_f8;
		UnityEngine_RaycastHit_o UStack_f0;
		UnityEngine_Vector3_o UStack_c0;
		undefined1 auStack_b0 [12];
		int iStack_a4;

		fVar18 = dir.z;
		fVar17 = dir.y;
		fVar16 = dir.x;
		fVar20 = from.z;
		fVar22 = from.y;
		fVar23 = from.x;
		uVar11 = 0;
		auStack_b0._0_4_ = 0.0;
		auStack_b0._4_4_ = 0.0;
		stack0xffffffffffffff58 = 0;
		UStack_c0.z = 0.0;
		UStack_c0.x = 0.0;
		UStack_c0.y = 0.0;
		UStack_f0.m_UV.y = 0.0;
		UStack_f0.m_Collider = 0;
		UStack_f0.m_UV.x = 0.0;
		UStack_f0.m_Point.z = 0.0;
		UStack_f0.m_Normal.x = 0.0;
		UStack_f0.m_Point.x = 0.0;
		UStack_f0.m_Point.y = 0.0;
		UStack_f0.m_FaceID = 0;
		UStack_f0.m_Distance = 0.0;
		UStack_f0.m_Normal.y = 0.0;
		UStack_f0.m_Normal.z = 0.0;
		*self = false;
		this.lastGraze = false;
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
		fVar24 = fVar23;
		fVar21 = fVar22;
		fVar19 = fVar20;
		do {
			if (length <= 0.0) {
				bVar2 = false;
			}
			else {
				iVar4 = UnityEngine_LayerMask.op_Implicit((UnityEngine_LayerMask_o)(this.hitMask).m_Mask);
				if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Physics_TypeInfo);
				}
				method = 0x0;
				UVar25.y = fVar21;
				UVar25.x = fVar24;
				UVar25.z = fVar19;
				bVar2 = UnityEngine_Physics.Raycast(UVar25,dir,hit,length,iVar4,1);
				if ((this.shot).canDamage != false) {
					if (bVar2) {
						UVar25 = UnityEngine_RaycastHit.get_point(hit);
						fVar12 = UVar25.z;
						fStack_158 = UVar25.y;
						fStack_154 = UVar25.x;
					}
					else {
						fStack_154 = fVar16 * length + fVar24;
						fStack_158 = fVar17 * length + fVar21;
						fVar12 = fVar19 + fVar18 * length;
					}
					gun = (this.shot).gun;
					if ((Wardraft_Combat_MuzzleBodyHit_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					iVar4 = Wardraft_Combat_MuzzleBodyHit.HoldingHandMask(gun);
					if ((Wardraft_Combat_SelfHit_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_Combat_SelfHit_TypeInfo);
					}
					method = &UStack_c0;
					a.y = fVar21;
					a.x = fVar24;
					a.z = fVar19;
					b.y = fStack_158;
					b.x = fStack_154;
					b.z = fVar12;
					bVar3 = Wardraft_Combat_SelfHit.TryHit(a,b,iVar4,&iStack_a4,auStack_b0, method);
					if (bVar3) {
						this.selfPart = iStack_a4;
						(this.selfPointW).z = (float)auStack_b0._8_4_;
						(this.selfPointW).x = (float)auStack_b0._0_4_;
						(this.selfPointW).y = (float)auStack_b0._4_4_;
						(this.selfNormalW).z = UStack_c0.z;
						(this.selfNormalW).x = UStack_c0.x;
						(this.selfNormalW).y = UStack_c0.y;
						*self = true;
						return true;
					}
				}
			}
			_fStack_fc = *(undefined8 *)&(hit.m_UV).y;
			uVar13 = (hit.m_UV).x;
			aUStack_120._8_8_ = *(undefined8 *)&(hit.m_Point).z;
			aUStack_120[0].x = (hit.m_Point).x;
			aUStack_120[0].y = (hit.m_Point).y;
			uVar14 = hit.m_FaceID;
			uVar15 = hit.m_Distance;
			aUStack_120[1].y = (hit.m_Normal).y;
			aUStack_120[1].z = (hit.m_Normal).z;
			uStack_108 = uVar14;
			fStack_104 = (float)uVar15;
			fStack_100 = (float)uVar13;
			if ((Wardraft_Weapons_Bullet_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UStack_150.m_Point.z = aUStack_120[0].z;
			UStack_150.m_Normal.x = aUStack_120[1].x;
			UStack_150.m_Point.x = aUStack_120[0].x;
			UStack_150.m_Point.y = aUStack_120[0].y;
			UStack_150.m_FaceID = uStack_108;
			UStack_150.m_Normal.y = aUStack_120[1].y;
			UStack_150.m_Normal.z = aUStack_120[1].z;
			UStack_150.m_UV.y = fStack_fc;
			UStack_150.m_Collider = iStack_f8;
			UStack_150.m_Distance = fStack_104;
			UStack_150.m_UV.x = fStack_100;
			cur.y = fVar21;
			cur.x = fVar24;
			cur.z = fVar19;
			bVar3 = Wardraft_Weapons_Bullet.TryGrazeBefore(cur,dir,bVar2,&UStack_150,length,&UStack_f0,method);
			if (bVar3) {
				*(undefined8 *)&(hit.m_UV).y = UStack_f0._36_8_;
				hit.m_Distance = UStack_f0.m_Distance;
				(hit.m_UV).x = UStack_f0.m_UV.x;
				*(undefined8 *)&(hit.m_Point).z = UStack_f0._8_8_;
				(hit.m_Point).x = UStack_f0.m_Point.x;
				(hit.m_Point).y = UStack_f0.m_Point.y;
				hit.m_FaceID = UStack_f0.m_FaceID;
				hit.m_Distance = UStack_f0.m_Distance;
				(hit.m_Normal).y = UStack_f0.m_Normal.y;
				(hit.m_Normal).z = UStack_f0.m_Normal.z;
				UVar25 = UnityEngine_RaycastHit.get_point(&UStack_f0);
				fVar23 = fVar23 - UVar25.x;
				fVar22 = fVar22 - UVar25.y;
				fVar20 = fVar20 - UVar25.z;
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				UnityEngine_RaycastHit.set_distance(hit,SQRT(fVar20 * fVar20 + fVar23 * fVar23 + fVar22 * fVar22));
				this.lastGraze = true;
				return true;
			}
			if (bVar2 == false) {
				return false;
			}
			pUVar5 = UnityEngine_RaycastHit.get_collider(hit);
			method_00 = extraout_x1;
			if ((Wardraft_Weapons_Bullet_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Weapons_Bullet_TypeInfo);
				method_00 = extraout_x1_00;
			}
			bVar2 = Wardraft_Weapons_Bullet.PassesThrough(pUVar5,method_00);
			if (!bVar2) {
				if (3 < uVar11) {
		LAB_026c6d60:
					UVar25 = UnityEngine_RaycastHit.get_point(hit);
					fVar23 = fVar23 - UVar25.x;
					fVar22 = fVar22 - UVar25.y;
					fVar20 = fVar20 - UVar25.z;
					if ((System_Math_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					UnityEngine_RaycastHit.set_distance(hit,SQRT(fVar20 * fVar20 + fVar23 * fVar23 + fVar22 * fVar22));
					return true;
				}
				pUVar5 = UnityEngine_RaycastHit.get_collider(hit);
				pIVar6 = UnityEngine_Component.GetComponent<object>(pUVar5,  Method_UnityEngine_Component_GetComponent<IShotReactive>__);
				if (pIVar6 == null) goto LAB_026c6d60;
				pIVar8 = pIVar6.klass;
				bVar2 = (this.shot).canDamage;
				uVar1._0_1_ = (pIVar8._2).rank;
				uVar1._1_1_ = (pIVar8._2).minimumAlignment;
				uVar9 = (ulong)uVar1;
				if (uVar9 != 0) {
					piVar10 = &((pIVar8._1).interfaceOffsets).offset;
					do {
						if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar10 + -2)).interfaceType == Wardraft_Effects_IShotReactive_TypeInfo) {
							pVVar7 = pIVar8.vtable + *piVar10;
							goto LAB_026c6cec;
						}
						uVar9 = uVar9 - 1;
						piVar10 = piVar10 + 4;
					} while (uVar9 != 0);
				}
				pVVar7 = (VirtualInvokeData *) func_0x025e35b8(pIVar6,Wardraft_Effects_IShotReactive_TypeInfo,0);
		LAB_026c6cec:
				method = pVVar7.method;
				uVar9 = (*pVVar7.methodPtr)(fVar16,fVar17,fVar18,pIVar6,hit,bVar2 != false);
				if ((uVar9 & 1) == 0) goto LAB_026c6d60;
			}
			fVar12 = UnityEngine_RaycastHit.get_distance(hit);
			fVar12 = fVar12 + 0.002;
			uVar11 = uVar11 + 1;
			length = length - fVar12;
			fVar24 = fVar24 + fVar16 * fVar12;
			fVar21 = fVar21 + fVar17 * fVar12;
			fVar19 = fVar19 + fVar18 * fVar12;
			*(undefined8 *)&(hit.m_Point).z = 0;
			(hit.m_Point).x = 0.0;
			(hit.m_Point).y = 0.0;
			hit.m_FaceID = 0;
			hit.m_Distance = 0.0;
			(hit.m_Normal).y = 0.0;
			(hit.m_Normal).z = 0.0;
			*(undefined8 *)&(hit.m_UV).y = 0;
			hit.m_Distance = 0.0;
			(hit.m_UV).x = 0.0;
			if (uVar11 == 0xc) {
				return false;
			}
		} while( true );
	}

	private static bool PassesThrough(Collider c)
	{
		bool bVar1;
		uint uVar2;
		uint uVar3;
		UnityEngine_GameObject_o *this;
		MethodInfo *method_00;
		Wardraft_Interaction_Grabbable_o *__this_00;
		MethodInfo *extraout_x1;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Equality(c,null);
		if (!bVar1) {
			if ((c == null) || (this = UnityEngine_Component.get_gameObject(c), this == null)) {
		LAB_026c7b94:
				ThrowNullReferenceException();
			}
			uVar2 = UnityEngine_GameObject.get_layer(this);
			method_00 = (ulong)uVar2;
			if ((Wardraft_Weapons_Bullet_TypeInfo._2).cctor_finished == 0) {
				method_00 = func_0x02600b6c(Wardraft_Weapons_Bullet_TypeInfo);
			}
			uVar3 = Wardraft_Weapons_Bullet.get_GrabbableLayer(method_00);
			if (uVar2 == uVar3) {
				__this_00 =  UnityEngine_Component.GetComponentInParent<object>(c,  Method_UnityEngine_Component_GetComponentInParent<Grabbable>__);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar1 = UnityEngine_Object.op_Inequality(__this_00,null);
				if (bVar1) {
					if (__this_00 != null) {
						bVar1 = Wardraft_Interaction_Grabbable.get_IsHeld(__this_00);
						if ((!bVar1) && (__this_00._HeldElsewhere_k__BackingField == false)) {
							return __this_00._IsAttached_k__BackingField != false;
						}
						return true;
					}
					goto LAB_026c7b94;
				}
			}
		}
		return false;
	}

	private static int get_GrabbableLayer()
	{
		int iVar1;
		Wardraft_Weapons_Bullet_c *pWVar2;

		if ((Wardraft_Weapons_Bullet_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Weapons_Bullet_TypeInfo);
		}
		pWVar2 = Wardraft_Weapons_Bullet_TypeInfo;
		if (Wardraft_Weapons_Bullet.grabbableLayer == -2) {
			iVar1 = UnityEngine_LayerMask.NameToLayer("Grabbable");
			if ((Wardraft_Weapons_Bullet_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Weapons_Bullet_TypeInfo);
			}
			pWVar2 = Wardraft_Weapons_Bullet_TypeInfo;
			Wardraft_Weapons_Bullet.grabbableLayer = iVar1;
		}
		if ((pWVar2._2).cctor_finished == 0) {
			func_0x02600b6c(pWVar2);
			pWVar2 = Wardraft_Weapons_Bullet_TypeInfo;
		}
		return pWVar2.static_fields.grabbableLayer;
	}

	private void FlyResolved()
	{
		UnityEngine_RaycastHit_o *__this_00;
		bool bVar1;
		int iVar2;
		UnityEngine_Transform_o *pUVar3;
		UnityEngine_Collider_o *c;
		UnityEngine_Object_o *x;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		MethodInfo *method_01;
		System_Action_Bullet__RaycastHit__o *pSVar4;
		System_Action_Bullet__Vector3__o *pSVar5;
		float fVar6;
		undefined4 uVar7;
		undefined4 uVar8;
		undefined8 uVar9;
		undefined4 uVar10;
		undefined4 uVar11;
		undefined4 uVar12;
		undefined4 uVar13;
		undefined8 in_d2;
		undefined8 uVar14;
		undefined4 uVar16;
		UnityEngine_Vector3_o UVar17;
		UnityEngine_Vector3_o UVar18;
		UnityEngine_Vector3_o normal;
		UnityEngine_Vector3_o point;
		UnityEngine_RaycastHit_o UStack_140;
		UnityEngine_RaycastHit_o UStack_110;
		UnityEngine_Vector3_o aUStack_e0 [2];
		uint uStack_c8;
		float fStack_c4;
		float fStack_c0;
		undefined8 uStack_bc;
		UnityEngine_Vector3_o aUStack_b0 [2];
		uint uStack_98;
		float fStack_94;
		float fStack_90;
		float fStack_8c;
		int iStack_88;
		undefined4 uVar15;

		uVar15 = (undefined4)((ulong)in_d2 >> 0x20);
		UStack_110.m_UV.y = 0.0;
		UStack_110.m_Collider = 0;
		UStack_110.m_UV.x = 0.0;
		UStack_110.m_Point.z = 0.0;
		UStack_110.m_Normal.x = 0.0;
		UStack_110.m_Point.x = 0.0;
		UStack_110.m_Point.y = 0.0;
		UStack_110.m_FaceID = 0;
		UStack_110.m_Distance = 0.0;
		UStack_110.m_Normal.y = 0.0;
		UStack_110.m_Normal.z = 0.0;
		if (this.selfPending != false) {
			this.selfPending = false;
			iVar2 = this.selfPart;
			UVar17 = this.selfPointW;
			UVar18 = this.selfNormalW;
			if ((Wardraft_Combat_SelfHit_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Combat_SelfHit_TypeInfo,method);
			}
			Wardraft_Combat_SelfHit.Report(iVar2,UVar17,UVar18,&this.shot);
		LAB_026c7d54:
			if ((Wardraft_Effects_PrefabPool_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Effects_PrefabPool.Release(this);
			return;
		}
		fVar6 = UnityEngine_Time.get_deltaTime();
		fVar6 = fVar6 + this.flown;
		this.flown = fVar6;
		if ((this.resolvedHasHit == false) || (uVar16 = 0, fVar6 < this.resolvedTime)) {
			pUVar3 = UnityEngine_Component.get_transform(this);
			fVar6 = this.flown;
			UVar17 = Wardraft_Weapons_Bullet.get_Gravity(this,method_00);
			UVar17 = Wardraft_Weapons_Bullet.PosAt(this,fVar6,UVar17,method_01);
			if (pUVar3 != null) {
				UnityEngine_Transform.set_position(pUVar3,UVar17);
				return;
			}
		}
		else {
			__this_00 = &this.resolvedHit;
			UVar17 = UnityEngine_RaycastHit.get_point(__this_00);
			uVar14 = CONCAT44(uVar15,UVar17.z);
			uVar9 = CONCAT44(uVar16,UVar17.y);
			fVar6 = UVar17.x;
			pUVar3 = this.resolvedT;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(pUVar3,null);
			if (bVar1) {
				if (this.resolvedT == null) goto LAB_026c80a0;
				uVar15 = 0;
				uVar16 = 0;
				UVar17 = UnityEngine_Transform.TransformPoint(this.resolvedT,(this.resolvedLocalPoint).x, (this.resolvedLocalPoint).y,(this.resolvedLocalPoint).z);
				uVar14 = CONCAT44(uVar16,UVar17.z);
				uVar9 = CONCAT44(uVar15,UVar17.y);
				fVar6 = UVar17.x;
			}
			pUVar3 = UnityEngine_Component.get_transform(this);
			if (pUVar3 != null) {
				UVar17.y = (undefined4)uVar9;
				UVar17.x = fVar6;
				UVar17.z = (float)uVar14;
				uVar16 = (undefined4)((ulong)uVar14 >> 0x20);
				uVar15 = (undefined4)((ulong)uVar9 >> 0x20);
				UnityEngine_Transform.set_position(pUVar3,UVar17);
				if ((Wardraft_Weapons_Bullet_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar5 = Wardraft_Weapons_Bullet.DevHit;
				if (pSVar5 != null) {
					UVar18 = UnityEngine_RaycastHit.get_point(__this_00);
					(*(code *)pSVar5.invoke_impl) (UVar18.x,CONCAT44(uVar15,UVar18.y),CONCAT44(uVar16,UVar18.z),pSVar5.method_code, this,pSVar5.method);
				}
				if ((Wardraft_Weapons_Bullet_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar4 = Wardraft_Weapons_Bullet.DevRaycastHit;
				if (pSVar4 != null) {
					uStack_bc = *(undefined8 *)&(this.resolvedHit).m_UV.y;
					uVar7 = (this.resolvedHit).m_UV.x;
					aUStack_e0._8_8_ = *(undefined8 *)&(this.resolvedHit).m_Point.z;
					aUStack_e0[0].x = (__this_00.m_Point).x;
					aUStack_e0[0].y = (__this_00.m_Point).y;
					uVar10 = (this.resolvedHit).m_FaceID;
					uVar12 = (this.resolvedHit).m_Distance;
					aUStack_e0[1].y = (this.resolvedHit).m_Normal.y;
					aUStack_e0[1].z = (this.resolvedHit).m_Normal.z;
					fStack_94 = (float)uVar12;
					fStack_90 = (float)uVar7;
					uStack_c8 = uVar10;
					fStack_c4 = (float)uVar12;
					fStack_c0 = (float)uVar7;
					aUStack_b0[0]._0_8_ = aUStack_e0[0]._0_8_;
					aUStack_b0._8_8_ = aUStack_e0._8_8_;
					aUStack_b0[1]._4_8_ = aUStack_e0[1]._4_8_;
					uStack_98 = uVar10;
					_fStack_8c = uStack_bc;
					(*(code *)pSVar4.invoke_impl)(pSVar4.method_code,this,aUStack_b0,pSVar4.method);
				}
				if (this.resolvedHitbox == false) {
					x =  UnityEngine_RaycastHit.get_collider(__this_00);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					bVar1 = UnityEngine_Object.op_Inequality(x,null);
					if (bVar1) {
						UStack_110._36_8_ = *(undefined8 *)&(this.resolvedHit).m_UV.y;
						uVar8 = (this.resolvedHit).m_UV.x;
						UStack_110._8_8_ = *(undefined8 *)&(this.resolvedHit).m_Point.z;
						UStack_110.m_Point.x = (__this_00.m_Point).x;
						UStack_110.m_Point.y = (__this_00.m_Point).y;
						uVar11 = (this.resolvedHit).m_FaceID;
						uVar13 = (this.resolvedHit).m_Distance;
						UStack_110.m_Normal.y = (this.resolvedHit).m_Normal.y;
						UStack_110.m_Normal.z = (this.resolvedHit).m_Normal.z;
						UVar18.y = (float)UVar17.y;
						UVar18.x = fVar6;
						UVar18.z = UVar17.z;
						UStack_110.m_FaceID = uVar11;
						UStack_110.m_Distance = (float)uVar13;
						UStack_110.m_UV.x = (float)uVar8;
						UnityEngine_RaycastHit.set_point(&UStack_110,UVar18);
						fStack_8c = UStack_110.m_UV.y;
						iStack_88 = UStack_110.m_Collider;
						fStack_90 = UStack_110.m_UV.x;
						aUStack_b0[0].z = UStack_110.m_Point.z;
						aUStack_b0[1].x = UStack_110.m_Normal.x;
						aUStack_b0[0].x = UStack_110.m_Point.x;
						aUStack_b0[0].y = UStack_110.m_Point.y;
						uStack_98 = UStack_110.m_FaceID;
						fStack_94 = UStack_110.m_Distance;
						aUStack_b0[1].y = UStack_110.m_Normal.y;
						aUStack_b0[1].z = UStack_110.m_Normal.z;
						UVar17 = this.resolvedDir;
						if ((Wardraft_Effects_ImpactManager_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						UStack_140.m_Point.z = aUStack_b0[0].z;
						UStack_140.m_Normal.x = aUStack_b0[1].x;
						UStack_140.m_Point.x = aUStack_b0[0].x;
						UStack_140.m_Point.y = aUStack_b0[0].y;
						UStack_140.m_FaceID = uStack_98;
						UStack_140.m_Normal.y = aUStack_b0[1].y;
						UStack_140.m_Normal.z = aUStack_b0[1].z;
						UStack_140.m_UV.y = fStack_8c;
						UStack_140.m_Collider = iStack_88;
						UStack_140.m_Distance = fStack_94;
						UStack_140.m_UV.x = fStack_90;
						Wardraft_Effects_ImpactManager.Spawn(&UStack_140,UVar17);
					}
				}
				else {
					normal = UnityEngine_RaycastHit.get_normal(__this_00);
					UVar18 = this.resolvedDir;
					c = UnityEngine_RaycastHit.get_collider(__this_00);
					if ((Wardraft_Combat_BloodPuff_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_Combat_BloodPuff_TypeInfo);
					}
					iVar2 = Wardraft_Combat_BloodPuff.OwnerOf(c);
					point.y = (float)UVar17.y;
					point.x = fVar6;
					point.z = UVar17.z;
					Wardraft_Combat_BloodPuff.Play(point,normal,UVar18,iVar2);
				}
				goto LAB_026c7d54;
			}
		}
		LAB_026c80a0:
		ThrowNullReferenceException();
	}

	private void Update()
	{
		ushort uVar1;
		UnityEngine_Vector3_o direction;
		UnityEngine_Vector3_o point;
		bool bVar2;
		bool bVar3;
		int iVar4;
		int iVar5;
		UnityEngine_Transform_o *pUVar6;
		UnityEngine_Collider_o *pUVar7;
		Il2CppObject *pIVar8;
		VirtualInvokeData *pVVar9;
		ulong uVar10;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_02;
		MethodInfo *method_03;
		MethodInfo *method_04;
		UnityEngine_Vector3_o *in_x3;
		UnityEngine_Vector3_StaticFields *pUVar11;
		Il2CppClass *pIVar12;
		ulong uVar13;
		int *piVar14;
		System_Action_Bullet__Vector3__o *pSVar15;
		Wardraft_Weapons_GunData_o *x;
		Wardraft_Weapons_ShotContext_o *shot;
		Wardraft_Weapons_Gun_o *gun;
		float fVar16;
		float fVar17;
		float fVar18;
		float fVar19;
		ulong uVar20;
		undefined4 uVar21;
		undefined4 uVar22;
		float fVar23;
		float fVar24;
		float fVar25;
		float fVar26;
		float fVar27;
		float fVar28;
		float fVar29;
		float fVar30;
		float fVar31;
		UnityEngine_Vector3_o UVar32;
		UnityEngine_Vector3_o UVar33;
		UnityEngine_Vector3_o a;
		UnityEngine_Vector3_o cur;
		UnityEngine_Vector3_o direction_00;
		UnityEngine_Vector3_o value;
		UnityEngine_Vector3_o direction_01;
		UnityEngine_Vector3_o point_00;
		UnityEngine_Vector3_o bulletDirection;
		UnityEngine_Vector3_o direction_02;
		UnityEngine_Vector3_o b;
		UnityEngine_Vector3_o dir;
		UnityEngine_Vector3_o b_00;
		UnityEngine_Vector3_o normal;
		UnityEngine_RaycastHit_o UStack_210;
		UnityEngine_RaycastHit_o UStack_1e0;
		UnityEngine_RaycastHit_o UStack_1b0;
		UnityEngine_RaycastHit_o UStack_180;
		UnityEngine_Vector3_o aUStack_150 [2];
		uint uStack_138;
		float fStack_134;
		float fStack_130;
		float fStack_12c;
		int iStack_128;
		UnityEngine_RaycastHit_o UStack_120;
		UnityEngine_Vector3_o UStack_f0;
		UnityEngine_Vector3_o UStack_e0;
		int iStack_d4;
		UnityEngine_RaycastHit_o UStack_d0;

		UStack_e0.x = 0.0;
		UStack_e0.y = 0.0;
		UStack_e0.z = 0.0;
		iStack_d4 = 0;
		UStack_f0.z = 0.0;
		UStack_f0.x = 0.0;
		UStack_f0.y = 0.0;
		UStack_d0.m_UV.y = 0.0;
		UStack_d0.m_Collider = 0;
		UStack_d0.m_UV.x = 0.0;
		UStack_d0.m_Point.z = 0.0;
		UStack_d0.m_Normal.x = 0.0;
		UStack_d0.m_Point.x = 0.0;
		UStack_d0.m_Point.y = 0.0;
		UStack_d0.m_FaceID = 0;
		UStack_d0.m_Distance = 0.0;
		UStack_d0.m_Normal.y = 0.0;
		UStack_d0.m_Normal.z = 0.0;
		UStack_120.m_UV.y = 0.0;
		UStack_120.m_Collider = 0;
		UStack_120.m_UV.x = 0.0;
		UStack_120.m_Point.z = 0.0;
		UStack_120.m_Normal.x = 0.0;
		UStack_120.m_Point.x = 0.0;
		UStack_120.m_Point.y = 0.0;
		UStack_120.m_FaceID = 0;
		UStack_120.m_Distance = 0.0;
		UStack_120.m_Normal.y = 0.0;
		UStack_120.m_Normal.z = 0.0;
		fVar16 = UnityEngine_Time.get_time();
		if (this.despawnTime <= fVar16) goto LAB_026c81c4;
		if (this.resolved != false) {
			Wardraft_Weapons_Bullet.FlyResolved(this,method_00);
			return;
		}
		fVar16 = UnityEngine_Time.get_deltaTime();
		shot = &this.shot;
		x = shot.data;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Inequality(x,null);
		if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Physics_TypeInfo);
		}
		UVar32 = UnityEngine_Physics.get_gravity();
		fVar27 = UVar32.z;
		fVar26 = UVar32.y;
		fVar24 = UVar32.x;
		if (bVar2) {
			if (shot.data == null) goto LAB_026c8a80;
			fVar17 = shot.data.bulletGravity;
			fVar24 = fVar24 * fVar17;
			fVar26 = fVar26 * fVar17;
			fVar27 = fVar27 * fVar17;
		}
		fVar17 = (this.velocity).x;
		fVar29 = (this.velocity).y;
		fVar30 = (this.velocity).z;
		(this.velocity).x = fVar17 + fVar16 * fVar24;
		(this.velocity).y = fVar29 + fVar16 * fVar26;
		(this.velocity).z = fVar16 * fVar27 + fVar30;
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pUVar6 = UnityEngine_Component.get_transform(this);
		if (pUVar6 != null) {
			fVar18 = fVar16 * fVar16 * 0.5;
			uVar22 = 0;
			fVar24 = fVar16 * fVar17 + fVar18 * fVar24;
			fVar26 = fVar18 * fVar26 + fVar16 * fVar29;
			fVar16 = fVar18 * fVar27 + fVar16 * fVar30;
			uVar21 = 0;
			fVar27 = SQRT(fVar24 * fVar24 + fVar26 * fVar26 + fVar16 * fVar16);
			UVar32 = UnityEngine_Transform.get_position(pUVar6);
			if (fVar27 <= 0.0) {
				pUVar11 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar17 = (pUVar11.forwardVector).x;
				fVar29 = (pUVar11.forwardVector).y;
				fVar30 = (pUVar11.forwardVector).z;
			}
			else {
				fVar17 = fVar24 / fVar27;
				fVar29 = fVar26 / fVar27;
				fVar30 = fVar16 / fVar27;
			}
			iVar5 = 0;
			fVar18 = UVar32.x;
			fVar28 = UVar32.y;
			fVar31 = UVar32.z;
			do {
				UStack_d0.m_UV.y = 0.0;
				UStack_d0.m_Collider = 0;
				UStack_d0.m_UV.x = 0.0;
				UStack_d0.m_Point.z = 0.0;
				UStack_d0.m_Normal.x = 0.0;
				UStack_d0.m_Point.x = 0.0;
				UStack_d0.m_Point.y = 0.0;
				UStack_d0.m_FaceID = 0;
				UStack_d0.m_Distance = 0.0;
				UStack_d0.m_Normal.y = 0.0;
				UStack_d0.m_Normal.z = 0.0;
				if (fVar27 <= 0.0) {
					bVar2 = false;
				}
				else {
					iVar4 = UnityEngine_LayerMask.op_Implicit((UnityEngine_LayerMask_o)(this.hitMask).m_Mask);
					if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Physics_TypeInfo);
					}
					in_x3 = 0x0;
					UVar33.y = fVar28;
					UVar33.x = fVar18;
					UVar33.z = fVar31;
					direction_02.y = fVar29;
					direction_02.x = fVar17;
					direction_02.z = fVar30;
					bVar2 = UnityEngine_Physics.Raycast(UVar33,direction_02,&UStack_d0,fVar27,iVar4,1);
					if ((this.shot).canDamage != false) {
						if (bVar2) {
							UVar33 = UnityEngine_RaycastHit.get_point(&UStack_d0);
							fVar25 = UVar33.z;
							fVar23 = UVar33.y;
							fVar19 = UVar33.x;
						}
						else {
							fVar19 = fVar17 * fVar27 + fVar18;
							fVar23 = fVar29 * fVar27 + fVar28;
							fVar25 = fVar31 + fVar30 * fVar27;
						}
						gun = (this.shot).gun;
						if ((Wardraft_Combat_MuzzleBodyHit_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						iVar4 = Wardraft_Combat_MuzzleBodyHit.HoldingHandMask(gun);
						if ((Wardraft_Combat_SelfHit_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(Wardraft_Combat_SelfHit_TypeInfo);
						}
						in_x3 = &UStack_f0;
						a.y = fVar28;
						a.x = fVar18;
						a.z = fVar31;
						b.y = fVar23;
						b.x = fVar19;
						b.z = fVar25;
						bVar3 = Wardraft_Combat_SelfHit.TryHit(a,b,iVar4,&iStack_d4,&UStack_e0,in_x3);
						iVar4 = iStack_d4;
						if (bVar3) {
							point.z = UStack_e0.z;
							point.x = UStack_e0.x;
							point.y = UStack_e0.y;
							UVar32.z = UStack_f0.z;
							UVar32.x = UStack_f0.x;
							UVar32.y = UStack_f0.y;
							if ((Wardraft_Combat_SelfHit_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							Wardraft_Combat_SelfHit.Report(iVar4,point,UVar32,shot);
							goto LAB_026c81c4;
						}
					}
				}
				uVar20 = (ulong)(uint)fVar29;
				aUStack_150[0].z = UStack_d0.m_Point.z;
				aUStack_150[1].x = UStack_d0.m_Normal.x;
				aUStack_150[0].x = UStack_d0.m_Point.x;
				aUStack_150[0].y = UStack_d0.m_Point.y;
				uStack_138 = UStack_d0.m_FaceID;
				aUStack_150[1].y = UStack_d0.m_Normal.y;
				aUStack_150[1].z = UStack_d0.m_Normal.z;
				fStack_12c = UStack_d0.m_UV.y;
				iStack_128 = UStack_d0.m_Collider;
				fStack_134 = UStack_d0.m_Distance;
				fStack_130 = UStack_d0.m_UV.x;
				if ((Wardraft_Weapons_Bullet_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				UStack_180.m_Point.z = aUStack_150[0].z;
				UStack_180.m_Normal.x = aUStack_150[1].x;
				UStack_180.m_Point.x = aUStack_150[0].x;
				UStack_180.m_Point.y = aUStack_150[0].y;
				UStack_180.m_FaceID = uStack_138;
				UStack_180.m_Normal.y = aUStack_150[1].y;
				UStack_180.m_Normal.z = aUStack_150[1].z;
				UStack_180.m_UV.y = fStack_12c;
				UStack_180.m_Collider = iStack_128;
				UStack_180.m_Distance = fStack_134;
				UStack_180.m_UV.x = fStack_130;
				cur.y = fVar28;
				cur.x = fVar18;
				cur.z = fVar31;
				dir.y = fVar29;
				dir.x = fVar17;
				dir.z = fVar30;
				bVar3 = Wardraft_Weapons_Bullet.TryGrazeBefore(cur,dir,bVar2,&UStack_180,fVar27,&UStack_120,in_x3);
				if (bVar3) {
					if ((Wardraft_Weapons_Bullet_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar15 = Wardraft_Weapons_Bullet.DevHit;
					if (pSVar15 != null) {
						UVar33 = UnityEngine_RaycastHit.get_point(&UStack_120);
						(*(code *)pSVar15.invoke_impl) (UVar33.x,CONCAT44(uVar21,UVar33.y),CONCAT44(uVar22,UVar33.z), pSVar15.method_code,this,pSVar15.method);
					}
					UVar33 = UnityEngine_RaycastHit.get_point(&UStack_120);
					Wardraft_Weapons_Bullet.CheckWhiz(this,UVar32,UVar33,method_03);
					fStack_12c = UStack_120.m_UV.y;
					iStack_128 = UStack_120.m_Collider;
					fStack_130 = UStack_120.m_UV.x;
					aUStack_150[0].z = UStack_120.m_Point.z;
					aUStack_150[1].x = UStack_120.m_Normal.x;
					aUStack_150[0].x = UStack_120.m_Point.x;
					aUStack_150[0].y = UStack_120.m_Point.y;
					uStack_138 = UStack_120.m_FaceID;
					fStack_134 = UStack_120.m_Distance;
					aUStack_150[1].y = UStack_120.m_Normal.y;
					aUStack_150[1].z = UStack_120.m_Normal.z;
					if ((Wardraft_Combat_Hitbox_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					UStack_1b0.m_Point.z = aUStack_150[0].z;
					UStack_1b0.m_Normal.x = aUStack_150[1].x;
					UStack_1b0.m_Point.x = aUStack_150[0].x;
					UStack_1b0.m_Point.y = aUStack_150[0].y;
					UStack_1b0.m_FaceID = uStack_138;
					UStack_1b0.m_Normal.y = aUStack_150[1].y;
					UStack_1b0.m_Normal.z = aUStack_150[1].z;
					UStack_1b0.m_UV.y = fStack_12c;
					UStack_1b0.m_Collider = iStack_128;
					UStack_1b0.m_Distance = fStack_134;
					UStack_1b0.m_UV.x = fStack_130;
					direction_00.y = fVar29;
					direction_00.x = fVar17;
					direction_00.z = fVar30;
					Wardraft_Combat_Hitbox.TryReport(&UStack_1b0,direction_00,shot,true);
					UVar32 = UnityEngine_RaycastHit.get_point(&UStack_120);
					fVar18 = UVar32.z;
					fVar27 = UVar32.y;
					fVar16 = UVar32.x;
					UVar32 = UnityEngine_RaycastHit.get_normal(&UStack_120);
					fVar28 = UVar32.z;
					fVar26 = UVar32.y;
					fVar24 = UVar32.x;
					pUVar7 = UnityEngine_RaycastHit.get_collider(&UStack_120);
					if ((Wardraft_Combat_BloodPuff_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_Combat_BloodPuff_TypeInfo);
					}
					iVar5 = Wardraft_Combat_BloodPuff.OwnerOf(pUVar7);
					goto LAB_026c89a4;
				}
				if (bVar2 == false) {
					b_00.x = fVar24 + UVar32.x;
					b_00.y = fVar26 + UVar32.y;
					b_00.z = fVar16 + UVar32.z;
					Wardraft_Weapons_Bullet.CheckWhiz(this,UVar32,b_00,method_01);
					pUVar6 = UnityEngine_Component.get_transform(this);
					if (pUVar6 != null) {
						UVar32 = UnityEngine_Transform.get_position(pUVar6);
						value.x = fVar24 + UVar32.x;
						value.y = fVar26 + UVar32.y;
						value.z = fVar16 + UVar32.z;
						UnityEngine_Transform.set_position(pUVar6,value);
						return;
					}
					break;
				}
				if (iVar5 < 4) {
					pUVar7 = UnityEngine_RaycastHit.get_collider(&UStack_d0);
					if (pUVar7 == null) break;
					pIVar8 = UnityEngine_Component.GetComponent<object>(pUVar7,  Method_UnityEngine_Component_GetComponent<IShotReactive>__);
				}
				else {
					pIVar8 = 0x0;
				}
				pUVar7 = UnityEngine_RaycastHit.get_collider(&UStack_d0);
				method_02 = extraout_x1;
				if ((Wardraft_Weapons_Bullet_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Weapons_Bullet_TypeInfo);
					method_02 = extraout_x1_00;
				}
				bVar2 = Wardraft_Weapons_Bullet.PassesThrough(pUVar7,method_02);
				if (!bVar2) {
					if (pIVar8 == null) goto LAB_026c884c;
					pIVar12 = pIVar8.klass;
					bVar2 = (this.shot).canDamage;
					uVar1._0_1_ = (pIVar12._2).rank;
					uVar1._1_1_ = (pIVar12._2).minimumAlignment;
					uVar13 = (ulong)uVar1;
					if (uVar13 != 0) {
						piVar14 = &((pIVar12._1).interfaceOffsets).offset;
						do {
							if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar14 + -2)).interfaceType == Wardraft_Effects_IShotReactive_TypeInfo) {
								pVVar9 = pIVar12.vtable + *piVar14;
								goto LAB_026c8640;
							}
							uVar13 = uVar13 - 1;
							piVar14 = piVar14 + 4;
						} while (uVar13 != 0);
					}
					pVVar9 = (VirtualInvokeData *) func_0x025e35b8(pIVar8,Wardraft_Effects_IShotReactive_TypeInfo,0);
		LAB_026c8640:
					in_x3 = pVVar9.method;
					uVar13 = (ulong)(uint)fVar30;
					uVar10 = (*pVVar9.methodPtr) (fVar17,uVar20,(ulong)(uint)fVar30,pIVar8,&UStack_d0,bVar2 != false);
					uVar22 = (undefined4)(uVar13 >> 0x20);
					uVar21 = (undefined4)(uVar20 >> 0x20);
					if ((uVar10 & 1) == 0) goto LAB_026c884c;
				}
				fVar19 = UnityEngine_RaycastHit.get_distance(&UStack_d0);
				fVar19 = fVar19 + 0.002;
				fVar27 = fVar27 - fVar19;
				fVar18 = fVar18 + fVar17 * fVar19;
				fVar28 = fVar28 + fVar29 * fVar19;
				uVar21 = 0;
				fVar31 = fVar31 + fVar30 * fVar19;
				uVar22 = 0;
				iVar5 = iVar5 + 1;
			} while( true );
		}
		LAB_026c8a80:
		ThrowNullReferenceException();
		LAB_026c884c:
		if ((Wardraft_Weapons_Bullet_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar15 = Wardraft_Weapons_Bullet.DevHit;
		if (pSVar15 != null) {
			UVar33 = UnityEngine_RaycastHit.get_point(&UStack_d0);
			(*(code *)pSVar15.invoke_impl) (UVar33.x,CONCAT44(uVar21,UVar33.y),CONCAT44(uVar22,UVar33.z),pSVar15.method_code, this,pSVar15.method);
		}
		UVar33 = UnityEngine_RaycastHit.get_point(&UStack_d0);
		Wardraft_Weapons_Bullet.CheckWhiz(this,UVar32,UVar33,method_04);
		fStack_12c = UStack_d0.m_UV.y;
		iStack_128 = UStack_d0.m_Collider;
		fStack_130 = UStack_d0.m_UV.x;
		aUStack_150[0].z = UStack_d0.m_Point.z;
		aUStack_150[1].x = UStack_d0.m_Normal.x;
		aUStack_150[0].x = UStack_d0.m_Point.x;
		aUStack_150[0].y = UStack_d0.m_Point.y;
		uStack_138 = UStack_d0.m_FaceID;
		fStack_134 = UStack_d0.m_Distance;
		aUStack_150[1].y = UStack_d0.m_Normal.y;
		aUStack_150[1].z = UStack_d0.m_Normal.z;
		if ((Wardraft_Combat_Hitbox_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		UStack_1e0.m_Point.z = aUStack_150[0].z;
		UStack_1e0.m_Normal.x = aUStack_150[1].x;
		UStack_1e0.m_Point.x = aUStack_150[0].x;
		UStack_1e0.m_Point.y = aUStack_150[0].y;
		UStack_1e0.m_FaceID = uStack_138;
		UStack_1e0.m_Normal.y = aUStack_150[1].y;
		UStack_1e0.m_Normal.z = aUStack_150[1].z;
		UStack_1e0.m_UV.y = fStack_12c;
		UStack_1e0.m_Collider = iStack_128;
		UStack_1e0.m_Distance = fStack_134;
		UStack_1e0.m_UV.x = fStack_130;
		direction_01.y = fVar29;
		direction_01.x = fVar17;
		direction_01.z = fVar30;
		bVar2 = Wardraft_Combat_Hitbox.TryReport(&UStack_1e0,direction_01,shot,false);
		if (bVar2) {
			UVar32 = UnityEngine_RaycastHit.get_point(&UStack_d0);
			fVar18 = UVar32.z;
			fVar27 = UVar32.y;
			fVar16 = UVar32.x;
			UVar32 = UnityEngine_RaycastHit.get_normal(&UStack_d0);
			fVar28 = UVar32.z;
			fVar26 = UVar32.y;
			fVar24 = UVar32.x;
			pUVar7 = UnityEngine_RaycastHit.get_collider(&UStack_d0);
			if ((Wardraft_Combat_BloodPuff_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Combat_BloodPuff_TypeInfo);
			}
			iVar5 = Wardraft_Combat_BloodPuff.OwnerOf(pUVar7);
		LAB_026c89a4:
			direction.y = fVar29;
			direction.x = fVar17;
			direction.z = fVar30;
			point_00.y = fVar27;
			point_00.x = fVar16;
			point_00.z = fVar18;
			normal.y = fVar26;
			normal.x = fVar24;
			normal.z = fVar28;
			Wardraft_Combat_BloodPuff.Play(point_00,normal,direction,iVar5);
		}
		else {
			aUStack_150[0].z = UStack_d0.m_Point.z;
			aUStack_150[1].x = UStack_d0.m_Normal.x;
			aUStack_150[0].x = UStack_d0.m_Point.x;
			aUStack_150[0].y = UStack_d0.m_Point.y;
			uStack_138 = UStack_d0.m_FaceID;
			aUStack_150[1].y = UStack_d0.m_Normal.y;
			aUStack_150[1].z = UStack_d0.m_Normal.z;
			fStack_12c = UStack_d0.m_UV.y;
			iStack_128 = UStack_d0.m_Collider;
			fStack_134 = UStack_d0.m_Distance;
			fStack_130 = UStack_d0.m_UV.x;
			if ((Wardraft_Effects_ImpactManager_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UStack_210.m_Point.z = aUStack_150[0].z;
			UStack_210.m_Normal.x = aUStack_150[1].x;
			UStack_210.m_Point.x = aUStack_150[0].x;
			UStack_210.m_Point.y = aUStack_150[0].y;
			UStack_210.m_FaceID = uStack_138;
			UStack_210.m_Normal.y = aUStack_150[1].y;
			UStack_210.m_Normal.z = aUStack_150[1].z;
			UStack_210.m_UV.y = fStack_12c;
			UStack_210.m_Collider = iStack_128;
			UStack_210.m_Distance = fStack_134;
			UStack_210.m_UV.x = fStack_130;
			bulletDirection.y = fVar29;
			bulletDirection.x = fVar17;
			bulletDirection.z = fVar30;
			Wardraft_Effects_ImpactManager.Spawn(&UStack_210,bulletDirection);
		}
		LAB_026c81c4:
		if ((Wardraft_Effects_PrefabPool_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Effects_PrefabPool.Release(this);
		return;
	}

	private void CheckWhiz(Vector3 a, Vector3 b)
	{
		int iVar1;
		float fVar2;
		bool bVar3;
		UnityEngine_Transform_o *__this_00;
		Wardraft_Weapons_Bullet_c *pWVar4;
		Wardraft_Combat_PlayerCombatState_o *x;
		Wardraft_Interaction_HandGrabber_o *extraout_x1;
		Wardraft_Interaction_HandGrabber_o *extraout_x1_00;
		Wardraft_Interaction_HandGrabber_o *extraout_x1_01;
		Wardraft_Interaction_HandGrabber_o *extraout_x1_02;
		MethodInfo *in_x2;
		Wardraft_Weapons_Bullet_StaticFields *pWVar5;
		System_Action_o *pSVar6;
		System_Action_Vector3__float__o *pSVar7;
		System_Action_Vector3__Vector3__float__o *pSVar8;
		Wardraft_Combat_PlayerHitboxes_o *pWVar9;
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
		UnityEngine_Vector3_o UVar21;
		UnityEngine_Vector3_o UStack_90;
		UnityEngine_Vector3_o UStack_80;
		int iStack_24;

		fVar19 = a.z;
		fVar18 = a.y;
		fVar20 = a.x;
		UStack_80.z = 0.0;
		UStack_80.x = 0.0;
		UStack_80.y = 0.0;
		UStack_90.z = 0.0;
		UStack_90.x = 0.0;
		UStack_90.y = 0.0;
		if (this.whizzed == false) {
			if ((Wardraft_Weapons_Bullet_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				method = extraout_x1_00;
			}
			pWVar5 = Wardraft_Weapons_Bullet_TypeInfo.static_fields;
			if (pWVar5.PassedLocalHead == null) {
				if ((Wardraft_Weapons_Bullet_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pWVar5 = Wardraft_Weapons_Bullet_TypeInfo.static_fields;
					method = extraout_x1_01;
				}
				if (pWVar5.EnemyPassedNear == null) {
					if ((Wardraft_Weapons_Bullet_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						pWVar5 = Wardraft_Weapons_Bullet_TypeInfo.static_fields;
						method = extraout_x1_02;
					}
					if (pWVar5.PassedLocalHeadPath == null) {
						return;
					}
				}
			}
			__this_00 = Wardraft_Weapons_LocalPlayerHead.Get(0x0, method,in_x2);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar3 = UnityEngine_Object.op_Equality(__this_00,null);
			if (!bVar3) {
				if (__this_00 == null) {
		LAB_026c903c:
					ThrowNullReferenceException();
				}
				UVar21 = UnityEngine_Transform.get_position(__this_00);
				fVar13 = b.x - fVar20;
				fVar14 = b.y - fVar18;
				fVar16 = b.z - fVar19;
				fVar10 = fVar16 * fVar16 + fVar13 * fVar13 + fVar14 * fVar14;
				if (1e-08 <= fVar10) {
					fVar11 = (fVar16 * (UVar21.z - fVar19) + fVar13 * (UVar21.x - fVar20) + fVar14 * (UVar21.y - fVar18)) / fVar10;
					if (fVar11 < 0.0) {
						fVar11 = 0.0;
					}
					if ((System_Math_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					iVar1 = this.steps;
					this.steps = iVar1 + 1;
					iStack_24 = iVar1;
					if ((Wardraft_Weapons_Bullet_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pWVar4 = Wardraft_Weapons_Bullet_TypeInfo;
					pWVar5 = Wardraft_Weapons_Bullet_TypeInfo.static_fields;
					fVar12 = pWVar5.FightNearDistance;
					fVar2 = pWVar5.WhizDistance;
					if (pWVar5.WhizDistance <= fVar12) {
						fVar2 = fVar12;
					}
					if ((0.0 < fVar11 || iVar1 != 0) && (fVar11 < 1.0)) {
						fVar20 = fVar20 + fVar13 * fVar11;
						fVar18 = fVar18 + fVar14 * fVar11;
						fVar19 = fVar19 + fVar16 * fVar11;
						fVar11 = fVar20 - UVar21.x;
						fVar15 = fVar18 - UVar21.y;
						fVar17 = fVar19 - UVar21.z;
						fVar11 = SQRT(fVar17 * fVar17 + fVar11 * fVar11 + fVar15 * fVar15);
						if (fVar11 <= fVar2) {
							this.whizzed = true;
							if ((pWVar4._2).cctor_finished == 0) {
								func_0x02600b6c();
								pWVar5 = Wardraft_Weapons_Bullet_TypeInfo.static_fields;
								fVar12 = pWVar5.FightNearDistance;
								pWVar4 = Wardraft_Weapons_Bullet_TypeInfo;
							}
							if (fVar11 <= fVar12) {
								if ((pWVar4._2).cctor_finished == 0) {
									func_0x02600b6c();
									pWVar5 = Wardraft_Weapons_Bullet_TypeInfo.static_fields;
								}
								pSVar6 = pWVar5.EnemyPassedNear;
								if (pSVar6 != null) {
									(*(code *)pSVar6.invoke_impl)(pSVar6.method_code,pSVar6.method);
								}
							}
							if ((Wardraft_Weapons_Bullet_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							if (fVar11 <= Wardraft_Weapons_Bullet.WhizDistance) {
								if ((Wardraft_Combat_PlayerCombatState_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								x = Wardraft_Combat_PlayerCombatState.get_LocalMain();
								if (x == null) {
									if ((Wardraft_Combat_PlayerCombatState_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									if ((Wardraft_Combat_PlayerCombatState_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									x = Wardraft_Combat_PlayerCombatState. _LastLocal_k__BackingField;
								}
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar3 = UnityEngine_Object.op_Inequality(x,null);
								if (bVar3) {
									if (x == null) goto LAB_026c903c;
									if (x._IsDead_k__BackingField != false) {
										return;
									}
									if (x._Spectator_k__BackingField != false) {
										return;
									}
								}
								if ((Wardraft_Weapons_Bullet_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								if (Wardraft_Weapons_Bullet.WhizSkipsHits != false) {
									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									bVar3 = UnityEngine_Object.op_Inequality(x,null);
									if (bVar3) {
										if (x == null) goto LAB_026c903c;
										if (x._IsDead_k__BackingField == false) {
											pWVar9 = x.hitboxes;
											if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											bVar3 = UnityEngine_Object.op_Inequality(pWVar9,null);
											if (bVar3) {
												pWVar9 = x.hitboxes;
												if ((Wardraft_Combat_SelfHit_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
												}
												bVar3 = Wardraft_Combat_SelfHit.TryHit(pWVar9,a,b,&iStack_24,&UStack_80,&UStack_90,-1,0);
												if (bVar3) {
													if ((Wardraft_Weapons_Bullet_TypeInfo._2).cctor_finished == 0) {
														func_0x02600b6c();
													}
													Wardraft_Weapons_Bullet.WhizSkippedHits = Wardraft_Weapons_Bullet.WhizSkippedHits + 1;
													return;
												}
											}
										}
									}
								}
								if ((Wardraft_Weapons_Bullet_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								pSVar7 = Wardraft_Weapons_Bullet.PassedLocalHead;
								if (pSVar7 != null) {
									(*(code *)pSVar7.invoke_impl) (fVar20,fVar18,fVar19,fVar11,pSVar7.method_code,pSVar7.method);
								}
								if ((Wardraft_Weapons_Bullet_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								pSVar8 = Wardraft_Weapons_Bullet.PassedLocalHeadPath;
								if (pSVar8 != null) {
									if ((Wardraft_Weapons_Bullet_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
										pSVar8 = Wardraft_Weapons_Bullet.PassedLocalHeadPath;
									}
									fVar10 = SQRT(fVar10);
									(*(code *)pSVar8.invoke_impl) (fVar20,fVar18,fVar19,fVar13 / fVar10,fVar14 / fVar10,fVar16 / fVar10, fVar11,pSVar8.method_code,pSVar8.method);
								}
							}
						}
					}
				}
			}
		}
		return;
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
		UnityEngine_RaycastHit_array *pUVar1;
		Wardraft_Weapons_Bullet_StaticFields *pWVar2;
		UnityEngine_RaycastHit_array **ppUVar3;

		pWVar2 = Wardraft_Weapons_Bullet_TypeInfo.static_fields;
		pWVar2.WhizDistance = 2.0;
		pWVar2.FightNearDistance = 2.0;
		pWVar2.WhizSkipsHits = true;
		pWVar2.RemoteCopyMaxMeters = 400.0;
		pWVar2.lastSyncFrame = -1;
		pUVar1 = func_0x02600adc(UnityEngine_RaycastHit___TypeInfo,6);
		ppUVar3 = &Wardraft_Weapons_Bullet.corpseHits;
		*ppUVar3 = pUVar1;
		func_0x026009b8(ppUVar3,pUVar1);
		Wardraft_Weapons_Bullet.grabbableLayer = -2;
		return;
	}
}

