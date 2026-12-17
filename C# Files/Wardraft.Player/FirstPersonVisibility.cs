// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Player
public class FirstPersonVisibility : MonoBehaviour // TypeDefIndex: 213
{
	// Fields
	public const string FirstPersonOnlyLayer = "FirstPersonOnly";
	public const string FirstPersonHiddenLayer = "FirstPersonHidden";
	[SerializeField]
	private SkinnedMeshRenderer fullRenderer; // 0x20
	[SerializeField]
	private SkinnedMeshRenderer headlessRenderer; // 0x28
	[SerializeField]
	[Tooltip("Extra things to hide from your own camera (e.g. head / face cosmetic slots).")]
	private Transform[] hideInFirstPerson; // 0x30
	[Tooltip("Bounds big enough for stretched arms, so the mesh isn't culled when the arms leave the T-pose box.")]
	[SerializeField]
	private float boundsSize; // 0x38
	[CompilerGenerated]
	private bool <IsFirstPerson>k__BackingField; // 0x3C

	// Properties
	public bool IsFirstPerson { get; set; }

	// Methods

	[CompilerGenerated]
	public bool get_IsFirstPerson()
	{
		return this._IsFirstPerson_k__BackingField;
	}

	[CompilerGenerated]
	private void set_IsFirstPerson(bool value)
	{
		this._IsFirstPerson_k__BackingField = value;
		return;
	}

	private void Awake()
	{
		bool bVar1;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *in_x3;
		UnityEngine_Vector3_StaticFields *pUVar2;
		UnityEngine_Object_o *pUVar3;
		undefined4 uVar4;
		undefined4 uVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		undefined8 uVar11;
		UnityEngine_Bounds_o UStack_90;
		UnityEngine_Bounds_o UStack_78;

		pUVar2 = UnityEngine_Vector3_TypeInfo.static_fields;
		fVar10 = (pUVar2.zeroVector).x;
		fVar9 = (pUVar2.zeroVector).y;
		fVar8 = (pUVar2.zeroVector).z;
		if (cRam0000000005e09063 == '\0') {
			func_0x02600a0c(&UnityEngine_Vector3_TypeInfo,method);
			cRam0000000005e09063 = '\x01';
			pUVar2 = UnityEngine_Vector3_TypeInfo.static_fields;
		}
		uVar4 = (pUVar2.oneVector).x;
		uVar5 = (pUVar2.oneVector).y;
		fVar6 = this.boundsSize;
		fVar7 = (pUVar2.oneVector).z;
		pUVar3 = this.fullRenderer;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		uVar11._0_4_ = (float)uVar4 * fVar6 * 0.5;
		uVar11._4_4_ = (float)uVar5 * fVar6 * 0.5;
		fVar6 = fVar7 * fVar6 * 0.5;
		bVar1 = UnityEngine_Object.op_Inequality(pUVar3,null);
		if (bVar1) {
			if (this.fullRenderer == null) goto LAB_02aaa488;
			UStack_78.m_Center.x = fVar10;
			UStack_78.m_Center.y = fVar9;
			UStack_78.m_Center.z = fVar8;
			UStack_78.m_Extents._0_8_ = uVar11;
			UStack_78.m_Extents.z = fVar6;
			UnityEngine_Renderer.set_localBounds(this.fullRenderer,&UStack_78);
			if (this.fullRenderer == null) goto LAB_02aaa488;
			UnityEngine_SkinnedMeshRenderer.set_updateWhenOffscreen(this.fullRenderer,false);
		}
		pUVar3 = this.headlessRenderer;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pUVar3,null);
		if (bVar1) {
			if (this.headlessRenderer != null) {
				UStack_90.m_Center.x = fVar10;
				UStack_90.m_Center.y = fVar9;
				UStack_90.m_Center.z = fVar8;
				UStack_90.m_Extents._0_8_ = uVar11;
				UStack_90.m_Extents.z = fVar6;
				UnityEngine_Renderer.set_localBounds(this.headlessRenderer,&UStack_90);
				if (this.headlessRenderer != null) {
					UnityEngine_SkinnedMeshRenderer.set_updateWhenOffscreen(this.headlessRenderer,false);
					goto LAB_02aaa454;
				}
			}
		LAB_02aaa488:
			ThrowNullReferenceException();
		}
		LAB_02aaa454:
		Wardraft_Player_FirstPersonVisibility.SetFirstPerson(this,false,0x0,in_x3);
		return;
	}

	public void SetFirstPerson(bool isLocal, Camera playerCamera)
	{
		System_String_o *pSVar1;
		bool bVar2;
		uint value;
		uint uVar3;
		uint uVar4;
		UnityEngine_GameObject_o *pUVar5;
		UnityEngine_SkinnedMeshRenderer_o *pUVar6;
		undefined8 *puVar7;
		undefined8 uVar8;
		undefined8 extraout_x1;
		undefined8 extraout_x1_00;
		MethodInfo *method_00;
		ulong uVar9;
		long lVar10;
		ulong uVar11;
		int *piVar12;
		UnityEngine_ILogger_o *pUVar13;
		UnityEngine_Transform_o *t;
		UnityEngine_Transform_array *pUVar14;
		UnityEngine_Object_o *pUVar15;

		this._IsFirstPerson_k__BackingField = isLocal;
		value = UnityEngine_LayerMask.NameToLayer("FirstPersonOnly");
		uVar3 = UnityEngine_LayerMask.NameToLayer("FirstPersonHidden");
		if (((int)(uVar3 | value) < 0) && (isLocal)) {
			if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar1 = "[FirstPersonVisibility] Layers 'FirstPersonOnly' / 'FirstPersonHidden' are missing (Project Settings > Tags and Layers).";
			uVar8 = 0;
			if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				uVar8 = extraout_x1_00;
			}
			if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pUVar13 = UnityEngine_Debug.s_Logger;
			lVar10 = *(long *)pUVar13;
			uVar11 = (ulong)*(ushort *)(lVar10 + 0x12e);
			if (uVar11 != 0) {
				piVar12 = (int *)(*(long *)(lVar10 + 0xb0) + 8);
				do {
					if (*(UnityEngine_ILogger_c **)(piVar12 + -2) == UnityEngine_ILogger_TypeInfo) {
						puVar7 = (undefined8 *)(lVar10 + (long)(*piVar12 + 3) * 0x10 + 0x138);
						goto LAB_054392a0;
					}
					uVar11 = uVar11 - 1;
					piVar12 = piVar12 + 4;
				} while (uVar11 != 0);
			}
			puVar7 = (undefined8 *)func_0x025e35b8(pUVar13,UnityEngine_ILogger_TypeInfo,3);
		LAB_054392a0:
			(*(code *)*puVar7)(pUVar13,0,pSVar1,puVar7[1]);
			return;
		}
		pUVar15 = this.fullRenderer;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Inequality(pUVar15,null);
		if (isLocal) {
			if (bVar2) {
				if (this.fullRenderer == null) goto LAB_02aaa7d8;
				UnityEngine_Renderer.set_enabled(this.fullRenderer,true);
				if ((this.fullRenderer == null) || (pUVar5 = UnityEngine_Component.get_gameObject(this.fullRenderer), pUVar5 == null)) goto LAB_02aaa7d8;
				UnityEngine_GameObject.set_layer(pUVar5,uVar3);
			}
			pUVar15 = this.headlessRenderer;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(pUVar15,null);
			if (bVar2) {
				if (this.headlessRenderer == null) goto LAB_02aaa7d8;
				UnityEngine_Renderer.set_enabled(this.headlessRenderer,true);
				if ((this.headlessRenderer == null) || (pUVar5 = UnityEngine_Component.get_gameObject(this.headlessRenderer), pUVar5 == null)) goto LAB_02aaa7d8;
				UnityEngine_GameObject.set_layer(pUVar5,value);
			}
			pUVar14 = this.hideInFirstPerson;
			if ((pUVar14 != null) && (0 < (int)pUVar14.Length)) {
				uVar11 = 0;
				uVar9 = pUVar14.Length & 0xffffffff;
				do {
					t = pUVar14[uVar11];
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					method_00 = 0x0;
					bVar2 = UnityEngine_Object.op_Inequality(t,null);
					if (bVar2) {
						Wardraft_Player_FirstPersonVisibility.SetLayerRecursive(t,uVar3,method_00);
					}
					uVar4 = (uint)pUVar14.Length;
					uVar9 = (ulong)uVar4;
					uVar11 = uVar11 + 1;
				} while ((long)uVar11 < (long)(int)uVar4);
			}
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(playerCamera,null);
			if (bVar2) {
				if (playerCamera != null) {
					uVar4 = UnityEngine_Camera.get_cullingMask(playerCamera);
					UnityEngine_Camera.set_cullingMask(playerCamera,uVar4 & (1 << (ulong)(uVar3 & 0x1f) ^ 0xffffffffU));
					uVar3 = UnityEngine_Camera.get_cullingMask(playerCamera);
					if (pcRam0000000005e19c28 == (code *)0x0) {
						pcRam0000000005e19c28 = (code *)func_0x026009d0(&UNK_0117ae6b /* constant table: int[] {1953066581, 1735279993, 778399337, 1701667139} */);
					}
					(*pcRam0000000005e19c28)(playerCamera,uVar3 | 1 << (ulong)(value & 0x1f));
					return;
				}
		LAB_02aaa7d8:
				ThrowNullReferenceException();
			}
		}
		else {
			if (bVar2) {
				if (this.fullRenderer == null) goto LAB_02aaa7d8;
				UnityEngine_Renderer.set_enabled(this.fullRenderer,true);
				if ((this.fullRenderer == null) || (pUVar5 = UnityEngine_Component.get_gameObject(this.fullRenderer), pUVar5 == null)) goto LAB_02aaa7d8;
				UnityEngine_GameObject.set_layer(pUVar5,0);
			}
			pUVar15 = this.headlessRenderer;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(pUVar15,null);
			if (bVar2) {
				pUVar6 = this.headlessRenderer;
				if (pUVar6 != null) {
					if (pcRam0000000005e1a1e8 == (code *)0x0) {
						pcRam0000000005e1a1e8 = (code *)func_0x026009d0(&UNK_0117476c /* constant table: int[] {1953066581, 1735279993, 778399337, 1684956498} */);
					}
					(*pcRam0000000005e1a1e8)(pUVar6,0);
					return;
				}
				goto LAB_02aaa7d8;
			}
		}
		return;
	}

	private static void SetLayerRecursive(Transform t, int layer)
	{
		byte bVar1;
		ushort uVar2;
		ushort uVar3;
		UnityEngine_GameObject_o *this;
		System_Collections_IEnumerator_o *pSVar4;
		VirtualInvokeData *pVVar5;
		UnityEngine_Transform_o *t_00;
		long *plVar6;
		undefined8 *puVar7;
		MethodInfo *method_00;
		System_Collections_IEnumerator_c *pSVar8;
		long lVar9;
		ulong uVar10;
		int *piVar11;

		method_00 = 0x0;
		UnityEngine_GameObject.set_layer(this,layer);
		pSVar4 = UnityEngine_Transform.GetEnumerator(t);
		do {
			pSVar8 = pSVar4.klass;
			uVar2._0_1_ = (pSVar8._2).rank;
			uVar2._1_1_ = (pSVar8._2).minimumAlignment;
			uVar10 = (ulong)uVar2;
			if (uVar10 != 0) {
				piVar11 = &((pSVar8._1).interfaceOffsets).offset;
				do {
					if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar11 + -2)).interfaceType == System_Collections_IEnumerator_TypeInfo) {
						pVVar5 = pSVar8.vtable + *piVar11;
						goto LAB_02aaa8c4;
					}
					uVar10 = uVar10 - 1;
					piVar11 = piVar11 + 4;
				} while (uVar10 != 0);
			}
			method_00 = 0x0;
			pVVar5 = (VirtualInvokeData *)func_0x025e35b8(pSVar4);
		LAB_02aaa8c4:
			uVar10 = (*pVVar5.methodPtr)(pSVar4,pVVar5.method);
			if ((uVar10 & 1) == 0) {
				plVar6 = (long *)func_0x02600b70(pSVar4,System_IDisposable_TypeInfo);
				if (plVar6 == (long *)0x0) {
					return;
				}
				lVar9 = *plVar6;
				uVar10 = (ulong)*(ushort *)(lVar9 + 0x12e);
				if (uVar10 == 0) goto LAB_02aaa9b4;
				piVar11 = (int *)(*(long *)(lVar9 + 0xb0) + 8);
				break;
			}
			pSVar8 = pSVar4.klass;
			uVar3._0_1_ = (pSVar8._2).rank;
			uVar3._1_1_ = (pSVar8._2).minimumAlignment;
			uVar10 = (ulong)uVar3;
			if (uVar10 != 0) {
				piVar11 = &((pSVar8._1).interfaceOffsets).offset;
				do {
					if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar11 + -2)).interfaceType == System_Collections_IEnumerator_TypeInfo) {
						pVVar5 = pSVar8.vtable + (*piVar11 + 1);
						goto LAB_02aaa924;
					}
					uVar10 = uVar10 - 1;
					piVar11 = piVar11 + 4;
				} while (uVar10 != 0);
			}
			method_00 = 0x1;
			pVVar5 = (VirtualInvokeData *)func_0x025e35b8(pSVar4);
		LAB_02aaa924:
			t_00 = (*pVVar5.methodPtr)(pSVar4,pVVar5.method);
			if (t_00 != null) {
				bVar1 = (UnityEngine_Transform_TypeInfo._2).naturalAligment;
				if (((t_00.klass._2).naturalAligment < bVar1) || ((t_00.klass._2).typeHierarchy[(ulong)bVar1 - 1] != UnityEngine_Transform_TypeInfo)) {
					ThrowInvalidCastException();
				}
			}
			Wardraft_Player_FirstPersonVisibility.SetLayerRecursive(t_00,layer,method_00);
		} while( true );
		while( true ) {
			uVar10 = uVar10 - 1;
			piVar11 = piVar11 + 4;
			if (uVar10 == 0) break;
			if (*(System_IDisposable_c **)(piVar11 + -2) == System_IDisposable_TypeInfo) {
				puVar7 = (undefined8 *)(lVar9 + (long)*piVar11 * 0x10 + 0x138);
				goto LAB_02aaa9d0;
			}
		}
		LAB_02aaa9b4:
		puVar7 = (undefined8 *)func_0x025e35b8(plVar6,System_IDisposable_TypeInfo,0);
		LAB_02aaa9d0:
		(*(code *)*puVar7)(plVar6,puVar7[1]);
		return;
	}

	public static int MirrorCullingMask(int baseMask)
	{
		uint uVar1;
		uint uVar2;
		uint uVar3;

		uVar1 = UnityEngine_LayerMask.NameToLayer("FirstPersonOnly");
		uVar2 = UnityEngine_LayerMask.NameToLayer("FirstPersonHidden");
		uVar3 = 0xffffffff;
		if (-1 < (int)uVar1) {
			uVar3 = ~(1 << (ulong)(uVar1 & 0x1f));
		}
		uVar1 = 0;
		if (-1 < (int)uVar2) {
			uVar1 = 1 << (ulong)(uVar2 & 0x1f);
		}
		return uVar1 | uVar3 & baseMask;
	}

	public void .ctor()
	{
		this.boundsSize = 3.0;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}
}

