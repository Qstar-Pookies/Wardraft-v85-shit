// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: GorillaLocomotion
[DefaultExecutionOrder(100)]
public class LocomotionDebugView : MonoBehaviour // TypeDefIndex: 85
{
	// Fields
	[SerializeField]
	private Player player; // 0x20
	[Tooltip("Transparent material for the spheres (Assets/Settings/M_LocomotionDebug).")]
	[SerializeField]
	private Material material; // 0x28
	[SerializeField]
	[Tooltip("Show the spheres from the start.")]
	private bool showHandSpheres; // 0x30
	[SerializeField]
	private Color airColor; // 0x34
	[SerializeField]
	private Color touchingColor; // 0x44
	private Transform left; // 0x58
	private Transform right; // 0x60
	private Renderer leftRenderer; // 0x68
	private Renderer rightRenderer; // 0x70
	private MaterialPropertyBlock block; // 0x78
	private bool toggledOn; // 0x80
	private bool stickWasDown; // 0x81
	private InputDevice leftDevice; // 0x88

	// Methods

	private void Reset()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		GorillaLocomotion_Player_o *pGVar4;
		GorillaLocomotion_Player_o **ppGVar5;

		pGVar4 =  UnityEngine_Component.GetComponent<object>(this, Method_UnityEngine_Component_GetComponent<Player>__);
		ppGVar5 = &this.player;
		*ppGVar5 = pGVar4;
		if (iRam0000000006032b30 != 0) {
			puVar1 = (ulong *)(((ulong)ppGVar5 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
			do {
				cVar2 = '\x01';
				bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
				if (bVar3) {
					*puVar1 = *puVar1 | 1L << ((ulong)ppGVar5 >> 0xc & 0x3f);
					cVar2 = ExclusiveMonitorsStatus();
				}
			} while (cVar2 != '\0');
		}
		return;
	}

	private void Awake()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		GorillaLocomotion_Player_o **ppGVar4;
		UnityEngine_MaterialPropertyBlock_o *__this_00;
		MethodInfo *extraout_x1;
		GorillaLocomotion_Player_o *pGVar5;

		if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Application_TypeInfo,method);
		}
		bVar3 = UnityEngine_Application.get_isEditor();
		if (!bVar3) {
			if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = UnityEngine_Debug.get_isDebugBuild();
			if (!bVar3) {
				if (pcRam0000000005e1ad28 == (code *)0x0) {
					pcRam0000000005e1ad28 = (code *)func_0x026009d0(&UNK_01171856 /* constant table: int[] {1953066581, 1735279993, 778399337, 1634231618} */);
				}
				(*pcRam0000000005e1ad28)(this,0);
				return;
			}
		}
		ppGVar4 = &this.player;
		pGVar5 = *ppGVar4;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Equality(pGVar5,null);
		if (bVar3) {
			pGVar5 =  UnityEngine_Component.GetComponent<object>(this, Method_UnityEngine_Component_GetComponent<Player>__);
			this.player = pGVar5;
		}
		else {
			__this_00 =  func_0x02600c80(UnityEngine_MaterialPropertyBlock_TypeInfo);
			UnityEngine_MaterialPropertyBlock.ctor(__this_00);
			ppGVar4 = (GorillaLocomotion_Player_o **)&this.block;
			*ppGVar4 = __this_00;
		}
		if (iRam0000000006032b30 != 0) {
			puVar1 = (ulong *)(((ulong)ppGVar4 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
			do {
				cVar2 = '\x01';
				bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
				if (bVar3) {
					*puVar1 = *puVar1 | 1L << ((ulong)ppGVar4 >> 0xc & 0x3f);
					cVar2 = ExclusiveMonitorsStatus();
				}
			} while (cVar2 != '\0');
		}
		return;
	}

	private Transform MakeSphere(string name, out Renderer r)
	{
		bool bVar1;
		UnityEngine_Object_o *__this_00;
		UnityEngine_Object_o *obj;
		UnityEngine_Renderer_o *pUVar2;
		UnityEngine_Transform_o *pUVar3;

		__this_00 = UnityEngine_GameObject.CreatePrimitive(0);
		if (__this_00 != null) {
			UnityEngine_Object.set_name(__this_00,name);
			obj =  UnityEngine_GameObject.GetComponent<object>(__this_00, Method_UnityEngine_GameObject_GetComponent<Collider>__);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			UnityEngine_Object.Destroy(obj);
			pUVar2 =  UnityEngine_GameObject.GetComponent<object>(__this_00, Method_UnityEngine_GameObject_GetComponent<Renderer>__);
			*r = pUVar2;
			func_0x026009b8(r,pUVar2);
			bVar1 = UnityEngine_Object.op_Inequality(this.material,null);
			if (bVar1) {
				if (*r == null) goto LAB_026c3130;
				UnityEngine_Renderer.set_sharedMaterial(*r,this.material);
			}
			if (*r != null) {
				UnityEngine_Renderer.set_shadowCastingMode(*r,0);
				if (*r != null) {
					UnityEngine_Renderer.set_receiveShadows(*r,false);
					UnityEngine_GameObject.SetActive(__this_00,false);
					if (pcRam0000000005e1adf0 == (code *)0x0) {
						pcRam0000000005e1adf0 = (code *)func_0x026009d0(&UNK_011871f0 /* constant table: int[] {1953066581, 1735279993, 778399337, 1701667143} */);
					}
					pUVar3 = (*pcRam0000000005e1adf0)(__this_00);
					return pUVar3;
				}
			}
		}
		LAB_026c3130:
		ThrowNullReferenceException();
	}

	private void LateUpdate()
	{
		UnityEngine_XR_InputDevice_o *__this_00;
		bool bVar1;
		bool bVar2;
		UnityEngine_GameObject_o *pUVar3;
		MethodInfo *extraout_x1;
		MethodInfo *in_x3;
		MethodInfo *in_x4;
		byte bVar4;
		GorillaLocomotion_Player_o *pGVar5;
		UnityEngine_Transform_o *pUVar6;
		float diameter;
		UnityEngine_XR_InputDevice_o UVar7;
		bool abStack_34 [4];

		abStack_34[0] = false;
		pGVar5 = this.player;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Equality(pGVar5,null);
		if (!bVar1) {
			__this_00 = &this.leftDevice;
			bVar1 = UnityEngine_XR_InputDevice.get_isValid(__this_00);
			if (!bVar1) {
				UVar7 = UnityEngine_XR_InputDevices.GetDeviceAtXRNode(4);
				this.leftDevice = UVar7;
			}
			bVar1 = UnityEngine_XR_InputDevice.get_isValid(__this_00);
			if (bVar1) {
				if ((UnityEngine_XR_CommonUsages_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				in_x3 = 0x0;
				bVar1 = UnityEngine_XR_InputDevice.TryGetFeatureValue(__this_00, (UnityEngine_XR_CommonUsages.primary2DAxisClick). _name_k__BackingField,abStack_34);
				bVar4 = abStack_34[0];
			}
			else {
				bVar4 = 0;
				bVar1 = false;
			}
			if (((bool)(bVar1 & bVar4) != false) && (this.stickWasDown == false)) {
				this.toggledOn = (bool)(this.toggledOn ^ 1);
			}
			this.stickWasDown = (bool)(bVar1 & bVar4);
			if ((this.showHandSpheres == false) && (this.toggledOn == false)) {
				bVar1 = false;
			}
			else {
				pUVar6 = this.left;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Equality(pUVar6,null);
				if (bVar1) {
					pUVar6 = GorillaLocomotion_LocomotionDebugView.MakeSphere(this,"DebugHandSphere_L",&this.leftRenderer,in_x3);
					this.left = pUVar6;
					func_0x026009b8(&this.left,pUVar6);
					pUVar6 = GorillaLocomotion_LocomotionDebugView.MakeSphere(this,"DebugHandSphere_R",&this.rightRenderer,in_x3);
					this.right = pUVar6;
					func_0x026009b8();
				}
				bVar1 = true;
			}
			pUVar6 = this.left;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Equality(pUVar6,null);
			if (!bVar2) {
				if ((this.left != null) && (pUVar3 = UnityEngine_Component.get_gameObject(this.left), pUVar3 != null)) {
					UnityEngine_GameObject.SetActive(pUVar3,bVar1);
					if ((this.right != null) && (pUVar3 = UnityEngine_Component.get_gameObject(this.right), pUVar3 != null)) {
						UnityEngine_GameObject.SetActive(pUVar3,bVar1);
						if (!bVar1) {
							return;
						}
						pGVar5 = this.player;
						if (pGVar5 != null) {
							diameter = pGVar5.minimumRaycastDistance + pGVar5.minimumRaycastDistance;
							GorillaLocomotion_LocomotionDebugView.Place(this,this.left,this.leftRenderer,pGVar5.lastLeftHandPosition, diameter,pGVar5.wasLeftHandTouching,in_x4);
							pGVar5 = this.player;
							if (pGVar5 != null) {
								GorillaLocomotion_LocomotionDebugView.Place(this,this.right,this.rightRenderer,pGVar5.lastRightHandPosition, diameter,pGVar5.wasRightHandTouching,in_x4);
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

	private void Place(Transform t, Renderer r, Vector3 position, float diameter, bool touching)
	{
		UnityEngine_Color_o *pUVar1;
		UnityEngine_Color_o *pUVar2;
		UnityEngine_Color_o *pUVar3;
		UnityEngine_MaterialPropertyBlock_o *pUVar4;
		UnityEngine_Vector3_StaticFields *pUVar5;
		UnityEngine_Color_o *pUVar6;
		UnityEngine_Vector3_o value;
		UnityEngine_Color_o value_00;

		if (t != null) {
			UnityEngine_Transform.set_position(t,position);
			pUVar5 = UnityEngine_Vector3_TypeInfo.static_fields;
			value.x = (pUVar5.oneVector).x * diameter;
			value.y = (pUVar5.oneVector).y * diameter;
			value.z = (pUVar5.oneVector).z * diameter;
			UnityEngine_Transform.set_localScale(t,value);
			if (touching) {
				pUVar6 = &this.touchingColor;
				pUVar1 = &this.touchingColor;
				pUVar2 = &this.touchingColor;
				pUVar3 = &this.touchingColor;
			}
			else {
				pUVar6 = &this.airColor;
				pUVar1 = &this.airColor;
				pUVar2 = &this.airColor;
				pUVar3 = &this.airColor;
			}
			if ((this.block != null) && (value_00.a = pUVar3.a, value_00.b = pUVar2.b, value_00.g = pUVar1.g, value_00.r = pUVar6.r, UnityEngine_MaterialPropertyBlock.SetColor(this.block,"_Color",value_00), r != null)) {
				pUVar4 = this.block;
				if (pcRam0000000005e1a1c0 == (code *)0x0) {
					pcRam0000000005e1a1c0 = (code *)func_0x026009d0(&UNK_01165df3 /* constant table: int[] {1953066581, 1735279993, 778399337, 1684956498} */);
				}
				(*pcRam0000000005e1a1c0)(r,pUVar4);
				return;
			}
		}
		ThrowNullReferenceException();
	}

	private void OnDestroy()
	{
		bool bVar1;
		UnityEngine_Object_o *obj;
		UnityEngine_GameObject_o *pUVar2;
		MethodInfo *extraout_x1;
		UnityEngine_Transform_o *pUVar3;

		pUVar3 = this.left;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pUVar3,null);
		if (bVar1) {
			if (this.left == null) goto LAB_026c3618;
			obj =  UnityEngine_Component.get_gameObject(this.left);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			UnityEngine_Object.Destroy(obj);
		}
		pUVar3 = this.right;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pUVar3,null);
		if (!bVar1) {
			return;
		}
		if (this.right != null) {
			pUVar2 = UnityEngine_Component.get_gameObject(this.right);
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
		LAB_026c3618:
		ThrowNullReferenceException();
	}

	public void .ctor()
	{
		(this.airColor).b = 1.0;
		(this.airColor).a = 0.35;
		(this.airColor).r = 1.0;
		(this.airColor).g = 1.0;
		(this.touchingColor).b = 0.3;
		(this.touchingColor).a = 0.45;
		(this.touchingColor).r = 0.2;
		(this.touchingColor).g = 1.0;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}
}

