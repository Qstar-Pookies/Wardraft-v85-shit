// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Weapons
[RequireComponent(typeof(Grabbable))]
public class ThrownGlassBreaker : MonoBehaviour // TypeDefIndex: 133
{
	// Fields
	private Grabbable g; // 0x20
	private Rigidbody body; // 0x28
	private bool thrown; // 0x30
	private Vector3 flightVelocity; // 0x34
	[CompilerGenerated]
	private int <PanesBroken>k__BackingField; // 0x40

	// Properties
	public int PanesBroken { get; set; }
	private bool Free { get; }

	// Methods

	[CompilerGenerated]
	public int get_PanesBroken()
	{
		return this._PanesBroken_k__BackingField;
	}

	[CompilerGenerated]
	private void set_PanesBroken(int value)
	{
		this._PanesBroken_k__BackingField = value;
		return;
	}

	private void Awake()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Interaction_Grabbable_o *pWVar4;
		Wardraft_Interaction_Grabbable_o **ppWVar5;

		pWVar4 =  UnityEngine_Component.GetComponent<object>(this, Method_UnityEngine_Component_GetComponent<Grabbable>__);
		ppWVar5 = &this.g;
		*ppWVar5 = pWVar4;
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

	private void OnEnable()
	{
		System_Action_HandGrabber__c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Action_HandGrabber__o *pSVar5;
		System_Action_HandGrabber__o *pSVar6;
		System_Action_object__o *__this_00;
		MethodInfo *extraout_x1;
		System_Action_HandGrabber__o **ppSVar7;
		Wardraft_Interaction_Grabbable_o *pWVar8;

		pWVar8 = this.g;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar2 = UnityEngine_Object.op_Inequality(pWVar8,null);
		if (bVar2) {
			pWVar8 = this.g;
			pSVar6 = func_0x02600c80(System_Action<HandGrabber>_TypeInfo);
			System_Action<object>.ctor(pSVar6,this, (longlong)Method_Wardraft_Weapons_ThrownGlassBreaker_OnGrabbed__, 0x0);
			if (pWVar8 != null) {
				Wardraft_Interaction_Grabbable.add_Grabbed(pWVar8,pSVar6);
				pWVar8 = this.g;
				__this_00 = func_0x02600c80(System_Action<HandGrabber>_TypeInfo);
				System_Action<object>.ctor(__this_00,this, (longlong)Method_Wardraft_Weapons_ThrownGlassBreaker_OnReleased__, 0x0);
				if (pWVar8 != null) {
					ppSVar7 = &pWVar8.Released;
					pSVar6 = *ppSVar7;
					do {
						pSVar3 = System_Delegate.Combine(pSVar6,__this_00);
						pSVar1 = System_Action<HandGrabber>_TypeInfo;
						if (pSVar3 == null) {
							lVar4 = 0;
						}
						else {
							lVar4 = func_0x02600b70(pSVar3,System_Action<HandGrabber>_TypeInfo);
							if (lVar4 == 0) {
								ThrowInvalidCastException(pSVar3,pSVar1);
							}
						}
						pSVar5 = func_0x025c3720(ppSVar7,lVar4,pSVar6);
						bVar2 = pSVar6 != pSVar5;
						pSVar6 = pSVar5;
					} while (bVar2);
					return;
				}
			}
			ThrowNullReferenceException();
		}
		return;
	}

	private void OnDisable()
	{
		System_Action_HandGrabber__c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Action_HandGrabber__o *pSVar5;
		System_Action_HandGrabber__o *pSVar6;
		System_Action_object__o *__this_00;
		MethodInfo *extraout_x1;
		System_Action_HandGrabber__o **ppSVar7;
		Wardraft_Interaction_Grabbable_o *pWVar8;

		pWVar8 = this.g;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar2 = UnityEngine_Object.op_Inequality(pWVar8,null);
		if (bVar2) {
			pWVar8 = this.g;
			pSVar6 = func_0x02600c80(System_Action<HandGrabber>_TypeInfo);
			System_Action<object>.ctor(pSVar6,this, (longlong)Method_Wardraft_Weapons_ThrownGlassBreaker_OnGrabbed__, 0x0);
			if (pWVar8 != null) {
				Wardraft_Interaction_Grabbable.remove_Grabbed(pWVar8,pSVar6);
				pWVar8 = this.g;
				__this_00 = func_0x02600c80(System_Action<HandGrabber>_TypeInfo);
				System_Action<object>.ctor(__this_00,this, (longlong)Method_Wardraft_Weapons_ThrownGlassBreaker_OnReleased__, 0x0);
				if (pWVar8 != null) {
					ppSVar7 = &pWVar8.Released;
					pSVar6 = *ppSVar7;
					do {
						pSVar3 = System_Delegate.Remove(pSVar6,__this_00);
						pSVar1 = System_Action<HandGrabber>_TypeInfo;
						if (pSVar3 == null) {
							lVar4 = 0;
						}
						else {
							lVar4 = func_0x02600b70(pSVar3,System_Action<HandGrabber>_TypeInfo);
							if (lVar4 == 0) {
								ThrowInvalidCastException(pSVar3,pSVar1);
							}
						}
						pSVar5 = func_0x025c3720(ppSVar7,lVar4,pSVar6);
						bVar2 = pSVar6 != pSVar5;
						pSVar6 = pSVar5;
					} while (bVar2);
					return;
				}
			}
			ThrowNullReferenceException();
		}
		return;
	}

	private void OnGrabbed(HandGrabber hand)
	{
		this.thrown = false;
		return;
	}

	private void OnReleased(HandGrabber hand)
	{
		bool bVar1;
		UnityEngine_Object_o *x;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(hand,null);
		if (bVar1) {
			x = this.body;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(x,null);
			if (!bVar1) goto LAB_028c29e0;
			if (this.body == null) goto LAB_028c2a00;
			bVar1 = UnityEngine_Rigidbody.get_isKinematic(this.body);
			bVar1 = !bVar1;
		}
		else {
		LAB_028c29e0:
			bVar1 = false;
		}
		if (this != null) {
			this.thrown = bVar1;
			return;
		}
		LAB_028c2a00:
		ThrowNullReferenceException();
	}

	private bool get_Free()
	{
		bool bVar1;
		MethodInfo *extraout_x1;
		Wardraft_Interaction_Grabbable_o *pWVar2;
		UnityEngine_Object_o *x;

		pWVar2 = this.g;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar2,null);
		if (bVar1) {
			x = this.body;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(x,null);
			if (bVar1) {
				if (this.g != null) {
					bVar1 = Wardraft_Interaction_Grabbable.get_IsHeld(this.g);
					if (bVar1) {
						return false;
					}
					pWVar2 = this.g;
					if (pWVar2 != null) {
						if (pWVar2._IsAttached_k__BackingField != false) {
							return false;
						}
						if (pWVar2._HeldElsewhere_k__BackingField != false) {
							return false;
						}
						if (pWVar2._SimulatePhysics_k__BackingField == false) {
							return false;
						}
						if (this.body != null) {
							bVar1 = UnityEngine_Rigidbody.get_isKinematic(this.body);
							return !bVar1;
						}
					}
				}
				ThrowNullReferenceException();
			}
		}
		return false;
	}

	private void FixedUpdate()
	{
		bool bVar1;
		float fVar2;
		float fVar3;
		float fVar4;
		UnityEngine_Vector3_o UVar5;

		if (this.thrown != false) {
			bVar1 = Wardraft_Weapons_ThrownGlassBreaker.get_Free(this,method);
			if (bVar1) {
				UVar5 = UnityEngine_Rigidbody.get_velocity(this.body);
				fVar4 = UVar5.z;
				fVar3 = UVar5.y;
				fVar2 = UVar5.x;
				(this.flightVelocity).x = fVar2;
				(this.flightVelocity).y = fVar3;
				(this.flightVelocity).z = fVar4;
				if (0.04 <= fVar4 * fVar4 + fVar2 * fVar2 + fVar3 * fVar3) {
					return;
				}
			}
			this.thrown = false;
		}
		return;
	}

	private void OnCollisionEnter(Collision c)
	{
		UnityEngine_Vector3_o flightVelocity;
		bool bVar1;
		UnityEngine_Transform_o *item;
		UnityEngine_Collision_o *extraout_x1;
		UnityEngine_Collision_o *method_00;
		MethodInfo *in_x5;
		UnityEngine_Rigidbody_o *body;
		bool abStack_44 [4];

		method_00 = c;
		abStack_44[0] = false;
		if ((this.thrown != false) && (bVar1 = Wardraft_Weapons_ThrownGlassBreaker.get_Free(this,method_00), bVar1))
		{
			item = UnityEngine_Component.get_transform(this);
			body = this.body;
			flightVelocity = this.flightVelocity;
			if ((Wardraft_Weapons_ThrownBreak_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Weapons_ThrownBreak_TypeInfo);
			}
			bVar1 = Wardraft_Weapons_ThrownBreak.TryBreak(c,item,body,flightVelocity,true,abStack_44,in_x5);
			if (bVar1) {
				this._PanesBroken_k__BackingField = this._PanesBroken_k__BackingField + 1;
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
}

