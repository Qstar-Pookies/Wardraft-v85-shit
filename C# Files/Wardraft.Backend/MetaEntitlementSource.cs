// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Backend
public sealed class MetaEntitlementSource : IEntitlementSource // TypeDefIndex: 1794
{
	// Fields
	private readonly MetaPlatform meta; // 0x10

	// Methods

	public void .ctor(MetaPlatform meta)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Backend_MetaPlatform_o **ppWVar4;

		System_Object.ctor(this);
		ppWVar4 = &this.meta;
		*ppWVar4 = meta;
		if (iRam0000000006032b30 != 0) {
			puVar1 = (ulong *)(((ulong)ppWVar4 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
			do {
				cVar2 = '\x01';
				bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
				if (bVar3) {
					*puVar1 = *puVar1 | 1L << ((ulong)ppWVar4 >> 0xc & 0x3f);
					cVar2 = ExclusiveMonitorsStatus();
				}
			} while (cVar2 != '\0');
		}
		return;
	}

	public void Check(Action<bool, bool, string> done)
	{
		ulong *puVar1;
		uint uVar2;
		char cVar3;
		bool bVar4;
		MethodInfo *pMVar5;
		Wardraft_Backend_MetaPlatform_o *object;
		System_Collections_Generic_List_Action_bool__bool__string___o *pSVar6;
		Il2CppClass *__this_00;
		Il2CppObject *pIVar7;
		System_Action_bool__bool__string__array *pSVar8;

		object = this.meta;
		pMVar5 = Method_System_Collections_Generic_List<Action<bool,_bool,_string>>_Add__;
		if (object.initPending == false) {
			pSVar6 = object.initWaiters;
			object.initPending = true;
			pMVar5 = Method_System_Collections_Generic_List<Action<bool,_bool,_string>>_Add__;
			if (pSVar6 != null) {
				pSVar8 = pSVar6._items;
				pSVar6._version = pSVar6._version + 1;
				if (pSVar8 != null) {
					uVar2 = pSVar6._size;
					if (uVar2 < (uint)pSVar8.Length) {
						pSVar6._size = uVar2 + 1;
						pIVar7 = (pSVar8.m_Items + (int)uVar2);
						pIVar7.klass = done;
					}
					else {
						System_Collections_Generic_List<object>.AddWithResize(pSVar6,done, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar5 + 0x20) + 0xc0) + 0x70));
						__this_00 = func_0x02600c80(System_Action<bool,_bool,_string>_TypeInfo);
						System_Action<bool,_bool,_object>.ctor(__this_00,object, (longlong)Method_Wardraft_Backend_MetaPlatform_<Start>b__18_0__, 0x0);
						pIVar7 =  func_0x02600c80(Wardraft_Backend_MetaPlatform_<>c__DisplayClass19_0_TypeInfo);
						System_Object.ctor(pIVar7);
						pIVar7 = pIVar7 + 1;
						pIVar7.klass = __this_00;
					}
					goto code_r0x026009b8;
				}
			}
		}
		else {
			pSVar6 = object.initWaiters;
			if (pSVar6 != null) {
				pSVar8 = pSVar6._items;
				pSVar6._version = pSVar6._version + 1;
				if (pSVar8 != null) {
					uVar2 = pSVar6._size;
					if (uVar2 < (uint)pSVar8.Length) {
						pSVar6._size = uVar2 + 1;
						pIVar7 = (pSVar8.m_Items + (int)uVar2);
						pIVar7.klass = done;
					}
					else {
						uVar2 = pSVar6._size;
						FUN_03655e08(pSVar6,uVar2 + 1, *(undefined8 *) (*(long *)(*(long *)(*(long *)(*(long *)(*(long *)(pMVar5 + 0x20) + 0xc0) + 0x70) + 0x20) + 0xc0) + 0x78));
						pSVar8 = pSVar6._items;
						pSVar6._size = uVar2 + 1;
						pIVar7 = (pSVar8.m_Items + (int)uVar2);
						pIVar7.klass = done;
					}
		code_r0x026009b8:
					if (iRam0000000006032b30 != 0) {
						puVar1 = (ulong *)(((ulong)pIVar7 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
						do {
							cVar3 = '\x01';
							bVar4 = (bool)ExclusiveMonitorPass(puVar1,0x10);
							if (bVar4) {
								*puVar1 = *puVar1 | 1L << ((ulong)pIVar7 >> 0xc & 0x3f);
								cVar3 = ExclusiveMonitorsStatus();
							}
						} while (cVar3 != '\0');
					}
					return;
				}
			}
		}
		ThrowNullReferenceException();
	}

	public void Recheck(Action<bool, bool, string> done)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Il2CppClass *pIVar4;
		Il2CppObject *pIVar5;
		System_Action_bool__bool__string__o *extraout_x1;

		pIVar4 = this.meta;
		pIVar5 =  func_0x02600c80(Wardraft_Backend_MetaPlatform_<>c__DisplayClass20_0_TypeInfo,done);
		System_Object.ctor(pIVar5);
		if (pIVar5 != null) {
			pIVar5 = pIVar5 + 1;
			pIVar5.klass = pIVar4;
			if (iRam0000000006032b30 != 0) {
				puVar1 = (ulong *)(((ulong)pIVar5 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
				do {
					cVar2 = '\x01';
					bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
					if (bVar3) {
						*puVar1 = *puVar1 | 1L << ((ulong)pIVar5 >> 0xc & 0x3f);
						cVar2 = ExclusiveMonitorsStatus();
					}
				} while (cVar2 != '\0');
			}
			return;
		}
		ThrowNullReferenceException();
	}
}

