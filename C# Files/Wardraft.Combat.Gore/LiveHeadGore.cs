// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Combat.Gore
public sealed class LiveHeadGore : MonoBehaviour // TypeDefIndex: 1744
{
	// Fields
	private PlayerCombatState p; // 0x20
	private GoreHeadView view; // 0x28
	private ulong shown; // 0x30
	private int shownSide; // 0x38

	// Methods

	public static void Refresh(PlayerCombatState p)
	{
		byte bVar1;
		bool bVar2;
		int iVar3;
		int layer;
		UnityEngine_GameObject_o *pUVar4;
		Il2CppObject *pIVar5;
		UnityEngine_Transform_o *headBone;
		UnityEngine_Transform_o *this;
		UnityEngine_Transform_o *parent;
		UnityEngine_GameObject_o *__this_00;
		Wardraft_Combat_Gore_GoreHeadView_o *pWVar6;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		undefined8 uVar7;
		MethodInfo *pMVar8;
		void *pvVar9;
		UnityEngine_Object_o *pUVar10;
		ulonglong uVar11;
		void **ppvVar12;
		UnityEngine_Object_o *pUVar13;
		UnityEngine_Object_c *mask;
		UnityEngine_Object_o *pUVar14;
		longlong *plVar15;
		Wardraft_Combat_PlayerCombatState_o *p_00;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar2 = UnityEngine_Object.op_Equality(p,null);
		if (bVar2) {
			return;
		}
		if (p == null) {
		LAB_02c4adc8:
			ThrowNullReferenceException();
		}
		pUVar10 = p.fullRenderer;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Equality(pUVar10,null);
		if (bVar2) {
			return;
		}
		pUVar10 =  UnityEngine_Component.GetComponent<object>(p,  Method_UnityEngine_Component_GetComponent<LiveHeadGore>__);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar2 = UnityEngine_Object.op_Equality(pUVar10,null);
		if (bVar2) {
			if (p._HalfFace_k__BackingField == 0) {
				uVar11 = p._HeadMask_k__BackingField;
				pMVar8 = extraout_x1_00;
				if ((Wardraft_Combat_Gore_GrenadeFace_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar8 = extraout_x1_01;
				}
				iVar3 = Wardraft_Combat_Gore_GrenadeFace.SideOfMask(uVar11,pMVar8);
				if (iVar3 == 0) {
					return;
				}
			}
			pUVar4 = UnityEngine_Component.get_gameObject(p);
			if ((pUVar4 == null) || (pUVar10 =  UnityEngine_GameObject.AddComponent<object>(pUVar4, Method_UnityEngine_GameObject_AddComponent<LiveHeadGore>__), pUVar10 == null)) goto LAB_02c4adc8;
			pUVar10[1].monitor = p;
			func_0x026009b8(&pUVar10[1].monitor,p);
		}
		else if (pUVar10 == null) goto LAB_02c4adc8;
		ppvVar12 = &pUVar10[1].monitor;
		pUVar13 = *ppvVar12;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pMVar8 = 0x0;
		bVar2 = UnityEngine_Object.op_Equality(pUVar13,null);
		if (bVar2) {
			pIVar5 = UnityEngine_Component.GetComponent<object>(pUVar10,  Method_UnityEngine_Component_GetComponent<PlayerCombatState>__);
			pUVar10[1].monitor = pIVar5;
			func_0x026009b8(ppvVar12,pIVar5);
			pUVar13 = pUVar10[1].monitor;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pMVar8 = 0x0;
			bVar2 = UnityEngine_Object.op_Equality(pUVar13,null);
			if (bVar2) {
				return;
			}
		}
		pvVar9 = *ppvVar12;
		if (pvVar9 == (void *)0x0) goto LAB_02c4b1d8;
		pUVar13 = *(UnityEngine_Object_o **)((long)pvVar9 + 0x38);
		uVar11 = *(ulonglong *)((long)pvVar9 + 0x88);
		bVar1 = *(byte *)((long)pvVar9 + 0xa0);
		if ((Wardraft_Combat_Gore_GrenadeFace_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		iVar3 = Wardraft_Combat_Gore_GrenadeFace.DrawSide(uVar11,(uint)bVar1,pMVar8);
		if (iVar3 == 0) {
			mask = 0x0;
		}
		else {
			pvVar9 = *ppvVar12;
			if (pvVar9 == (void *)0x0) goto LAB_02c4b1d8;
			if ((*(char *)((long)pvVar9 + 0x54) == '\0') && (*(char *)((long)pvVar9 + 0x5c) == '\0')) {
				if ((Wardraft_Combat_Gore_GoreSystem_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = Wardraft_Combat_Gore_GoreSystem.get_Active();
				if (bVar2) {
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar2 = UnityEngine_Object.op_Inequality(pUVar13,null);
					if (bVar2) {
						if (pUVar13 == null) goto LAB_02c4b1d8;
						bVar2 = UnityEngine_Renderer.get_enabled(pUVar13);
						if ((bVar2) && (bVar2 = UnityEngine_Renderer.get_forceRenderingOff(pUVar13), !bVar2)) {
							if (*ppvVar12 == (void *)0x0) goto LAB_02c4b1d8;
							mask = *(UnityEngine_Object_c **)((long)*ppvVar12 + 0x88);
							goto LAB_02c4afa0;
						}
					}
				}
			}
			mask = 0x0;
			iVar3 = 0;
		}
		LAB_02c4afa0:
		if ((mask == pUVar10[2].klass) && (iVar3 == *(int *)&pUVar10[2].monitor)) {
			pUVar14 = pUVar10[1].m_CachedPtr;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(pUVar14,null);
			if (iVar3 == 0) {
				return;
			}
			if (bVar2) {
				return;
			}
		}
		plVar15 = &pUVar10[1].m_CachedPtr;
		pUVar14 = *plVar15;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Equality(pUVar14,null);
		if (bVar2) {
			if (iVar3 == 0) {
				return;
			}
			p_00 = *ppvVar12;
			if ((Wardraft_Combat_Gore_GoreSystem_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			headBone = Wardraft_Combat_Gore_GoreSystem.HeadBoneOf(p_00);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar2 = UnityEngine_Object.op_Equality(headBone,null);
			if (bVar2) {
				return;
			}
			pUVar4 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
			UnityEngine_GameObject.ctor(pUVar4,"LiveHeadGore");
			if (pUVar4 == null) goto LAB_02c4b1d8;
			this = UnityEngine_GameObject.get_transform(pUVar4);
			if ((((*ppvVar12 == null) || (parent = UnityEngine_Component.get_transform(*ppvVar12), this == null)) || (UnityEngine_Transform.SetParent(this,parent,false), pUVar13 == null)) || (__this_00 = UnityEngine_Component.get_gameObject(pUVar13), __this_00 == null)) goto LAB_02c4b1d8;
			layer = UnityEngine_GameObject.get_layer(__this_00);
			if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Combat_Gore_GoreHeadView_TypeInfo);
			}
			pWVar6 = Wardraft_Combat_Gore_GoreHeadView.Attach(pUVar4,pUVar13,headBone,layer);
			*plVar15 = (longlong)pWVar6;
			func_0x026009b8(plVar15,pWVar6);
		}
		pWVar6 = pUVar10[1].m_CachedPtr;
		pUVar10[2].klass = mask;
		*(int *)&pUVar10[2].monitor = iVar3;
		if (pWVar6 == null) {
		LAB_02c4b1d8:
			ThrowNullReferenceException();
		}
		Wardraft_Combat_Gore_GoreHeadView.SetHalfFace(pWVar6,iVar3,false);
		if (*plVar15 == null) goto LAB_02c4b1d8;
		Wardraft_Combat_Gore_GoreHeadView.Apply(*plVar15,(ulonglong)mask,true);
		if (iVar3 == 0) {
			if (*ppvVar12 == (void *)0x0) goto LAB_02c4b1d8;
			if (*(char *)((long)*ppvVar12 + 0xa0) == '\0') {
				uVar7 = 0;
				goto LAB_02c4b1a0;
			}
		}
		uVar7 = 1;
		LAB_02c4b1a0:
		if (pcRam0000000005e1ad28 == (code *)0x0) {
			pcRam0000000005e1ad28 = (code *)func_0x026009d0(&UNK_01171856 /* constant table: int[] {1953066581, 1735279993, 778399337, 1634231618} */);
		}
		(*pcRam0000000005e1ad28)(pUVar10,uVar7);
		return;
	}

	private void LateUpdate()
	{
		byte bVar1;
		bool bVar2;
		int side;
		int layer;
		UnityEngine_Transform_o *headBone;
		UnityEngine_GameObject_o *__this_00;
		UnityEngine_Transform_o *__this_01;
		UnityEngine_Transform_o *parent;
		UnityEngine_GameObject_o *__this_02;
		MethodInfo *extraout_x1;
		undefined8 uVar3;
		MethodInfo *method_00;
		Wardraft_Combat_PlayerCombatState_o **ppWVar4;
		Wardraft_Combat_PlayerCombatState_o *pWVar5;
		UnityEngine_Object_o *x;
		ulonglong uVar6;
		Wardraft_Combat_Gore_GoreHeadView_o *pWVar7;
		Wardraft_Combat_Gore_GoreHeadView_o **ppWVar8;

		ppWVar4 = &this.p;
		pWVar5 = *ppWVar4;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		method_00 = 0x0;
		bVar2 = UnityEngine_Object.op_Equality(pWVar5,null);
		if (bVar2) {
			pWVar5 =  UnityEngine_Component.GetComponent<object>(this,  Method_UnityEngine_Component_GetComponent<PlayerCombatState>__);
			this.p = pWVar5;
			func_0x026009b8(ppWVar4,pWVar5);
			pWVar5 = this.p;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			method_00 = 0x0;
			bVar2 = UnityEngine_Object.op_Equality(pWVar5,null);
			if (bVar2) {
				return;
			}
		}
		pWVar5 = *ppWVar4;
		if (pWVar5 == null) goto LAB_02c4b1d8;
		x = pWVar5.fullRenderer;
		uVar6 = pWVar5._HeadMask_k__BackingField;
		bVar1 = pWVar5._HalfFace_k__BackingField;
		if ((Wardraft_Combat_Gore_GrenadeFace_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		side = Wardraft_Combat_Gore_GrenadeFace.DrawSide(uVar6,(uint)bVar1,method_00);
		if (side == 0) {
			uVar6 = 0;
		}
		else {
			pWVar5 = *ppWVar4;
			if (pWVar5 == null) goto LAB_02c4b1d8;
			if ((pWVar5._IsLocal_k__BackingField == false) && (pWVar5._IsDead_k__BackingField == false)) {
				if ((Wardraft_Combat_Gore_GoreSystem_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = Wardraft_Combat_Gore_GoreSystem.get_Active();
				if (bVar2) {
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar2 = UnityEngine_Object.op_Inequality(x,null);
					if (bVar2) {
						if (x == null) goto LAB_02c4b1d8;
						bVar2 = UnityEngine_Renderer.get_enabled(x);
						if ((bVar2) && (bVar2 = UnityEngine_Renderer.get_forceRenderingOff(x), !bVar2)) {
							if (*ppWVar4 == null) goto LAB_02c4b1d8;
							uVar6 = (*ppWVar4)._HeadMask_k__BackingField;
							goto LAB_02c4afa0;
						}
					}
				}
			}
			uVar6 = 0;
			side = 0;
		}
		LAB_02c4afa0:
		if ((uVar6 == this.shown) && (side == this.shownSide)) {
			pWVar7 = this.view;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(pWVar7,null);
			if (side == 0) {
				return;
			}
			if (bVar2) {
				return;
			}
		}
		ppWVar8 = &this.view;
		pWVar7 = *ppWVar8;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Equality(pWVar7,null);
		if (bVar2) {
			if (side == 0) {
				return;
			}
			pWVar5 = *ppWVar4;
			if ((Wardraft_Combat_Gore_GoreSystem_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			headBone = Wardraft_Combat_Gore_GoreSystem.HeadBoneOf(pWVar5);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar2 = UnityEngine_Object.op_Equality(headBone,null);
			if (bVar2) {
				return;
			}
			__this_00 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
			UnityEngine_GameObject.ctor(__this_00,"LiveHeadGore");
			if (__this_00 == null) goto LAB_02c4b1d8;
			__this_01 = UnityEngine_GameObject.get_transform(__this_00);
			if ((((*ppWVar4 == null) || (parent = UnityEngine_Component.get_transform(*ppWVar4), __this_01 == null)) || (UnityEngine_Transform.SetParent(__this_01,parent,false), x == null)) || (__this_02 = UnityEngine_Component.get_gameObject(x), __this_02 == null)) goto LAB_02c4b1d8;
			layer = UnityEngine_GameObject.get_layer(__this_02);
			if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Combat_Gore_GoreHeadView_TypeInfo);
			}
			pWVar7 = Wardraft_Combat_Gore_GoreHeadView.Attach(__this_00,x,headBone,layer);
			*ppWVar8 = pWVar7;
			func_0x026009b8(ppWVar8,pWVar7);
		}
		this.shown = uVar6;
		this.shownSide = side;
		if (this.view == null) {
		LAB_02c4b1d8:
			ThrowNullReferenceException();
		}
		Wardraft_Combat_Gore_GoreHeadView.SetHalfFace(this.view,side,false);
		if (*ppWVar8 == null) goto LAB_02c4b1d8;
		Wardraft_Combat_Gore_GoreHeadView.Apply(*ppWVar8,uVar6,true);
		if (side == 0) {
			if (*ppWVar4 == null) goto LAB_02c4b1d8;
			if ((*ppWVar4)._HalfFace_k__BackingField == 0) {
				uVar3 = 0;
				goto LAB_02c4b1a0;
			}
		}
		uVar3 = 1;
		LAB_02c4b1a0:
		if (pcRam0000000005e1ad28 == (code *)0x0) {
			pcRam0000000005e1ad28 = (code *)func_0x026009d0(&UNK_01171856 /* constant table: int[] {1953066581, 1735279993, 778399337, 1634231618} */);
		}
		(*pcRam0000000005e1ad28)(this,uVar3);
		return;
	}

	private void Sync()
	{
		byte bVar1;
		bool bVar2;
		int side;
		int layer;
		UnityEngine_Transform_o *headBone;
		UnityEngine_GameObject_o *__this_00;
		UnityEngine_Transform_o *__this_01;
		UnityEngine_Transform_o *parent;
		UnityEngine_GameObject_o *__this_02;
		MethodInfo *extraout_x1;
		undefined8 uVar3;
		MethodInfo *method_00;
		Wardraft_Combat_PlayerCombatState_o **ppWVar4;
		Wardraft_Combat_PlayerCombatState_o *pWVar5;
		UnityEngine_Object_o *x;
		ulonglong uVar6;
		Wardraft_Combat_Gore_GoreHeadView_o *pWVar7;
		Wardraft_Combat_Gore_GoreHeadView_o **ppWVar8;

		ppWVar4 = &this.p;
		pWVar5 = *ppWVar4;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		method_00 = 0x0;
		bVar2 = UnityEngine_Object.op_Equality(pWVar5,null);
		if (bVar2) {
			pWVar5 =  UnityEngine_Component.GetComponent<object>(this,  Method_UnityEngine_Component_GetComponent<PlayerCombatState>__);
			this.p = pWVar5;
			func_0x026009b8(ppWVar4,pWVar5);
			pWVar5 = this.p;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			method_00 = 0x0;
			bVar2 = UnityEngine_Object.op_Equality(pWVar5,null);
			if (bVar2) {
				return;
			}
		}
		pWVar5 = *ppWVar4;
		if (pWVar5 == null) goto LAB_02c4b1d8;
		x = pWVar5.fullRenderer;
		uVar6 = pWVar5._HeadMask_k__BackingField;
		bVar1 = pWVar5._HalfFace_k__BackingField;
		if ((Wardraft_Combat_Gore_GrenadeFace_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		side = Wardraft_Combat_Gore_GrenadeFace.DrawSide(uVar6,(uint)bVar1,method_00);
		if (side == 0) {
			uVar6 = 0;
		}
		else {
			pWVar5 = *ppWVar4;
			if (pWVar5 == null) goto LAB_02c4b1d8;
			if ((pWVar5._IsLocal_k__BackingField == false) && (pWVar5._IsDead_k__BackingField == false)) {
				if ((Wardraft_Combat_Gore_GoreSystem_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = Wardraft_Combat_Gore_GoreSystem.get_Active();
				if (bVar2) {
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar2 = UnityEngine_Object.op_Inequality(x,null);
					if (bVar2) {
						if (x == null) goto LAB_02c4b1d8;
						bVar2 = UnityEngine_Renderer.get_enabled(x);
						if ((bVar2) && (bVar2 = UnityEngine_Renderer.get_forceRenderingOff(x), !bVar2)) {
							if (*ppWVar4 == null) goto LAB_02c4b1d8;
							uVar6 = (*ppWVar4)._HeadMask_k__BackingField;
							goto LAB_02c4afa0;
						}
					}
				}
			}
			uVar6 = 0;
			side = 0;
		}
		LAB_02c4afa0:
		if ((uVar6 == this.shown) && (side == this.shownSide)) {
			pWVar7 = this.view;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(pWVar7,null);
			if (side == 0) {
				return;
			}
			if (bVar2) {
				return;
			}
		}
		ppWVar8 = &this.view;
		pWVar7 = *ppWVar8;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Equality(pWVar7,null);
		if (bVar2) {
			if (side == 0) {
				return;
			}
			pWVar5 = *ppWVar4;
			if ((Wardraft_Combat_Gore_GoreSystem_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			headBone = Wardraft_Combat_Gore_GoreSystem.HeadBoneOf(pWVar5);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar2 = UnityEngine_Object.op_Equality(headBone,null);
			if (bVar2) {
				return;
			}
			__this_00 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
			UnityEngine_GameObject.ctor(__this_00,"LiveHeadGore");
			if (__this_00 == null) goto LAB_02c4b1d8;
			__this_01 = UnityEngine_GameObject.get_transform(__this_00);
			if ((((*ppWVar4 == null) || (parent = UnityEngine_Component.get_transform(*ppWVar4), __this_01 == null)) || (UnityEngine_Transform.SetParent(__this_01,parent,false), x == null)) || (__this_02 = UnityEngine_Component.get_gameObject(x), __this_02 == null)) goto LAB_02c4b1d8;
			layer = UnityEngine_GameObject.get_layer(__this_02);
			if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Combat_Gore_GoreHeadView_TypeInfo);
			}
			pWVar7 = Wardraft_Combat_Gore_GoreHeadView.Attach(__this_00,x,headBone,layer);
			*ppWVar8 = pWVar7;
			func_0x026009b8(ppWVar8,pWVar7);
		}
		this.shown = uVar6;
		this.shownSide = side;
		if (this.view == null) {
		LAB_02c4b1d8:
			ThrowNullReferenceException();
		}
		Wardraft_Combat_Gore_GoreHeadView.SetHalfFace(this.view,side,false);
		if (*ppWVar8 == null) goto LAB_02c4b1d8;
		Wardraft_Combat_Gore_GoreHeadView.Apply(*ppWVar8,uVar6,true);
		if (side == 0) {
			if (*ppWVar4 == null) goto LAB_02c4b1d8;
			if ((*ppWVar4)._HalfFace_k__BackingField == 0) {
				uVar3 = 0;
				goto LAB_02c4b1a0;
			}
		}
		uVar3 = 1;
		LAB_02c4b1a0:
		if (pcRam0000000005e1ad28 == (code *)0x0) {
			pcRam0000000005e1ad28 = (code *)func_0x026009d0(&UNK_01171856 /* constant table: int[] {1953066581, 1735279993, 778399337, 1634231618} */);
		}
		(*pcRam0000000005e1ad28)(this,uVar3);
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

