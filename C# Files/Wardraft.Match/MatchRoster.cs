// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
private struct MatchRoster.Claim // TypeDefIndex: 529
{
	// Fields
	public int uid; // 0x0
	public int kills; // 0x4
	public int deaths; // 0x8
}

// Namespace: 
private sealed class MatchRoster.Report // TypeDefIndex: 530
{
	// Fields
	public float at; // 0x10
	public readonly List<MatchRoster.Claim> claims; // 0x18

	// Methods

	public void .ctor()
	{
		System_Collections_Generic_List_MatchRoster_Claim__o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(System_Collections_Generic_List<MatchRoster_Claim>_TypeInfo,method);
		System_Collections_Generic_List<MatchRoster_Claim>.ctor(__this_00,0x10, Method_System_Collections_Generic_List<MatchRoster_Claim>__ctor__);
		this.claims = __this_00;
		func_0x026009b8(&this.claims,__this_00);
		return;
	}
}

// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class MatchRoster.<>c // TypeDefIndex: 531
{
	// Fields
	public static readonly MatchRoster.<>c <>9; // 0x0
	public static Predicate<RosterEntry> <>9__17_0; // 0x8

	// Methods

	private static void .cctor()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Match_MatchRoster___c_o *this;
		Wardraft_Match_MatchRoster___c_StaticFields *pWVar4;

		this =  func_0x02600c80(Wardraft_Match_MatchRoster_<>c_TypeInfo);
		System_Object.ctor(this);
		Wardraft_Match_MatchRoster_<>c.__9 = this;
		pWVar4 = Wardraft_Match_MatchRoster_<>c_TypeInfo.static_fields;
		if (iRam0000000006032b30 != 0) {
			puVar1 = (ulong *)(((ulong)pWVar4 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
			do {
				cVar2 = '\x01';
				bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
				if (bVar3) {
					*puVar1 = *puVar1 | 1L << ((ulong)pWVar4 >> 0xc & 0x3f);
					cVar2 = ExclusiveMonitorsStatus();
				}
			} while (cVar2 != '\0');
		}
		return;
	}

	public void .ctor()
	{
		return;
	}

	internal bool <DropDisconnected>b__17_0(RosterEntry e)
	{
		if (e != null) {
			return e.actor == 0;
		}
		ThrowNullReferenceException();
	}
}

// Namespace: Wardraft.Match
public sealed class MatchRoster // TypeDefIndex: 532
{
	// Fields
	private readonly List<RosterEntry> entries; // 0x10
	private readonly List<RosterEntry> ranked; // 0x18
	private bool rankDirty; // 0x20
	private int version; // 0x24
	public static Func<int, bool> ActorPresent; // 0x0
	private int lastPresence; // 0x28
	private static readonly List<RosterEntry> readScratch; // 0x8
	public static bool MergeScores; // 0x10
	[CompilerGenerated]
	private static int <KillsKept>k__BackingField; // 0x14
	[CompilerGenerated]
	private int <LastReadKept>k__BackingField; // 0x2C
	private static float lastKeptLog; // 0x18
	private readonly Dictionary<int, MatchRoster.Report> reports; // 0x30
	private int reportsStart; // 0x38
	private readonly List<int> claimScratch; // 0x40
	private readonly HashSet<int> spoofFlagged; // 0x48

	// Properties
	public IReadOnlyList<RosterEntry> Entries { get; }
	public int Version { get; set; }
	public int PresentCount { get; }
	public IReadOnlyList<RosterEntry> Ranked { get; }
	public static int KillsKept { get; set; }
	public int LastReadKept { get; set; }

	// Methods

	public IReadOnlyList<RosterEntry> get_Entries()
	{
		return this.entries;
	}

	public int get_Version()
	{
		int iVar1;
		int iVar2;

		iVar1 = Wardraft_Match_MatchRoster.PresenceHash(this,method);
		if (iVar1 == this.lastPresence) {
			iVar2 = this.version;
		}
		else {
			this.rankDirty = true;
			iVar2 = this.version + 1;
			this.version = iVar2;
			this.lastPresence = iVar1;
		}
		return iVar2;
	}

	private void set_Version(int value)
	{
		this.version = value;
		return;
	}

	private void CheckPresence()
	{
		int iVar1;

		iVar1 = Wardraft_Match_MatchRoster.PresenceHash(this,method);
		if (iVar1 != this.lastPresence) {
			this.rankDirty = true;
			this.version = this.version + 1;
			this.lastPresence = iVar1;
		}
		return;
	}

	public RosterEntry ByUid(int uid)
	{
		System_Collections_Generic_List_RosterEntry__o *pSVar1;
		Il2CppObject *pIVar2;
		Wardraft_Match_RosterEntry_array *pWVar3;
		uint index;

		pSVar1 = this.entries;
		if (pSVar1 != null) {
			index = 0;
			do {
				if (pSVar1._size <= (int)index) {
					return 0x0;
				}
				pIVar2 = System_Collections_Generic_List<object>.get_Item(pSVar1,index,  Method_System_Collections_Generic_List<RosterEntry>_get_Item__);
				if (pIVar2 == null) break;
				if (*(int *)&pIVar2[1].klass == uid) {
					pSVar1 = this.entries;
					if (pSVar1 != null) {
						if ((uint)pSVar1._size <= index) {
							FUN_04b71db8(0,index,Method_System_Collections_Generic_List<RosterEntry>_get_Item__);
						}
						pWVar3 = pSVar1._items;
						return pWVar3[(int)index];
					}
					break;
				}
				pSVar1 = this.entries;
				index = index + 1;
			} while (pSVar1 != null);
		}
		ThrowNullReferenceException();
	}

	public RosterEntry ByActor(int actor)
	{
		bool bVar1;
		Il2CppObject *pIVar2;
		System_Collections_Generic_List_RosterEntry__o *__this_00;
		Wardraft_Match_RosterEntry_array *pWVar3;
		uint index;

		if (actor == 0) {
			return 0x0;
		}
		__this_00 = this.entries;
		if (__this_00 != null) {
			index = 0;
			do {
				if (__this_00._size <= (int)index) {
					if (__this_00._size < 1) {
						return 0x0;
					}
					index = 0;
					goto LAB_027f78f0;
				}
				pIVar2 = System_Collections_Generic_List<object>.get_Item(__this_00,index,  Method_System_Collections_Generic_List<RosterEntry>_get_Item__);
				if (pIVar2 == null) break;
				if (*(int *)((long)&pIVar2[1].klass + 4) == actor) {
					__this_00 = this.entries;
					goto joined_r0x027f7958;
				}
				__this_00 = this.entries;
				index = index + 1;
			} while (__this_00 != null);
		}
		LAB_027f7978:
		ThrowNullReferenceException();
		LAB_027f78f0:
		pIVar2 = System_Collections_Generic_List<object>.get_Item(__this_00,index,  Method_System_Collections_Generic_List<RosterEntry>_get_Item__);
		if ((pIVar2 == null) || (pIVar2[4].klass == null)) goto LAB_027f7978;
		bVar1 = System_Collections_Generic_List<int>.Contains(pIVar2[4].klass,actor, Method_System_Collections_Generic_List<int>_Contains__);
		__this_00 = this.entries;
		if (bVar1) goto joined_r0x027f7958;
		if (__this_00 == null) goto LAB_027f7978;
		index = index + 1;
		if (__this_00._size <= (int)index) {
			return 0x0;
		}
		goto LAB_027f78f0;
		joined_r0x027f7958:
		if (__this_00 != null) {
			if ((uint)__this_00._size <= index) {
				FUN_04b71db8(0,index,Method_System_Collections_Generic_List<RosterEntry>_get_Item__);
			}
			pWVar3 = __this_00._items;
			if (pWVar3 != null) {
				if (index < (uint)pWVar3.Length) {
					return pWVar3[(int)index];
				}
				ThrowIndexOutOfRangeException();
			}
			ThrowNullReferenceException();
		}
		goto LAB_027f7978;
	}

	public RosterEntry Join(int uid, int actor, string name)
	{
		uint uVar1;
		bool bVar2;
		Wardraft_Match_RosterEntry_o *__this_00;
		System_Collections_Generic_List_RosterEntry__o *pSVar3;
		Wardraft_Match_RosterEntry_o *pWVar4;
		Il2CppObject *pIVar5;
		Il2CppObject *pIVar6;
		Il2CppObject *arg2;
		System_String_o *message;
		System_Collections_Generic_List_int__o *__this_01;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *pMVar7;
		Wardraft_Match_RosterEntry_array *pWVar8;
		System_Int32_array *pSVar9;
		int iVar10;
		undefined1 auVar11 [16];
		int iStack_6c;
		undefined4 uStack_68;
		int iStack_64;

		pMVar7 = (ulong)(uint)actor;
		__this_00 = Wardraft_Match_MatchRoster.ByUid(this,uid,pMVar7);
		if (__this_00 == null) {
			auVar11 = func_0x02600c80(Wardraft_Match_RosterEntry_TypeInfo);
			__this_00 = auVar11._0_8_;
			Wardraft_Match_RosterEntry.ctor(__this_00,auVar11._8_8_);
			if (__this_00 == null) goto LAB_027fe42c;
			__this_00.uid = uid;
			pMVar7 = Method_System_Collections_Generic_List<RosterEntry>_Add__;
			pSVar3 = this.entries;
			if (pSVar3 == null) goto LAB_027fe42c;
			pWVar8 = pSVar3._items;
			pSVar3._version = pSVar3._version + 1;
			if (pWVar8 == null) goto LAB_027fe42c;
			uVar1 = pSVar3._size;
			if (uVar1 < (uint)pWVar8.Length) {
				pSVar3._size = uVar1 + 1;
				pWVar8[(int)uVar1] = __this_00;
				func_0x026009b8(pWVar8.m_Items + (int)uVar1,__this_00);
			}
			else {
				System_Collections_Generic_List<object>.AddWithResize(pSVar3,__this_00, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar7 + 0x20) + 0xc0) + 0x70));
			}
		}
		pSVar3 = this.entries;
		if (pSVar3 != null) {
			iVar10 = 0;
			while (iVar10 < pSVar3._size) {
				pWVar4 =  System_Collections_Generic_List<object>.get_Item(pSVar3,iVar10,  Method_System_Collections_Generic_List<RosterEntry>_get_Item__);
				if (__this_00 != pWVar4) {
					if ((this.entries == null) || (pIVar5 = System_Collections_Generic_List<object>.get_Item(this.entries,iVar10,  Method_System_Collections_Generic_List<RosterEntry>_get_Item__), pIVar5 == null)) goto LAB_027fe42c;
					if (*(int *)((long)&pIVar5[1].klass + 4) == actor) {
						if ((this.entries == null) || (pIVar5 = System_Collections_Generic_List<object>.get_Item(this.entries, iVar10, Method_System_Collections_Generic_List<RosterEntry>_get_Item__), pIVar5 == null)) goto LAB_027fe42c;
						if ((0 < uid) && (0 < *(int *)&pIVar5[1].klass)) {
							iStack_64 = actor;
							pIVar5 = func_0x02600b74(int_TypeInfo,&iStack_64);
							if ((this.entries == null) || (pIVar6 = System_Collections_Generic_List<object>.get_Item(this.entries, iVar10, Method_System_Collections_Generic_List<RosterEntry>_get_Item__), pIVar6 == null)) goto LAB_027fe42c;
							uStack_68 = *(undefined4 *)&pIVar6[1].klass;
							pIVar6 = func_0x02600b74(int_TypeInfo,&uStack_68);
							iStack_6c = uid;
							arg2 = func_0x02600b74(int_TypeInfo,&iStack_6c);
							message = System_String.Format("[Match] roster: actor {0} moves from uid {1} to uid {2} (hello)",pIVar5,pIVar6,arg2);
							if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(UnityEngine_Debug_TypeInfo);
							}
							UnityEngine_Debug.Log(message);
						}
						if ((this.entries == null) || (pIVar5 = System_Collections_Generic_List<object>.get_Item(this.entries, iVar10, Method_System_Collections_Generic_List<RosterEntry>_get_Item__), pIVar5 == null)) goto LAB_027fe42c;
						*(undefined4 *)((long)&pIVar5[1].klass + 4) = 0;
					}
				}
				pSVar3 = this.entries;
				iVar10 = iVar10 + 1;
				if (pSVar3 == null) goto LAB_027fe42c;
			}
			if (__this_00 != null) {
				iVar10 = __this_00.actor;
				if ((iVar10 == 0) || (iVar10 == actor)) {
		LAB_027fe3dc:
					__this_00.actor = actor;
					bVar2 = System_String.IsNullOrEmpty(name);
					pMVar7 = extraout_x1;
					if (!bVar2) {
						__this_00.name = name;
						func_0x026009b8(&__this_00.name,name);
						pMVar7 = extraout_x1_00;
					}
					Wardraft_Match_MatchRoster.Changed(this,pMVar7);
					return __this_00;
				}
				if (__this_00.formerActors != null) {
					bVar2 = System_Collections_Generic_List<int>.Contains(__this_00.formerActors,iVar10,  Method_System_Collections_Generic_List<int>_Contains__);
					pMVar7 = Method_System_Collections_Generic_List<int>_Add__;
					if (bVar2) goto LAB_027fe3dc;
					__this_01 = __this_00.formerActors;
					if (__this_01 != null) {
						iVar10 = __this_00.actor;
						pSVar9 = __this_01._items;
						__this_01._version = __this_01._version + 1;
						if (pSVar9 != null) {
							uVar1 = __this_01._size;
							if (uVar1 < (uint)pSVar9.Length) {
								__this_01._size = uVar1 + 1;
								pSVar9[(int)uVar1] = iVar10;
							}
							else {
								System_Collections_Generic_List<int>.AddWithResize(__this_01,iVar10, *(MethodInfo_34F3304 **)(*(long *)(*(long *)(pMVar7 + 0x20) + 0xc0) + 0x70));
							}
							goto LAB_027fe3dc;
						}
					}
				}
			}
		}
		LAB_027fe42c:
		ThrowNullReferenceException();
	}

	public void Leave(int actor)
	{
		uint item;
		uint uVar1;
		MethodInfo *pMVar2;
		bool bVar3;
		int iVar4;
		System_Collections_Generic_List_RosterEntry__o *__this_00;
		Il2CppObject *pIVar5;
		Il2CppClass *__this_01;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		MethodInfo *extraout_x1_00;
		char *pcVar6;

		if (actor == 0) {
			return;
		}
		__this_00 = this.entries;
		if (__this_00 != null) {
			iVar4 = 0;
			do {
				if (__this_00._size <= iVar4) {
					return;
				}
				pIVar5 = System_Collections_Generic_List<object>.get_Item(__this_00,iVar4,  Method_System_Collections_Generic_List<RosterEntry>_get_Item__);
				if (pIVar5 == null) break;
				if (*(int *)((long)&pIVar5[1].klass + 4) == actor) {
					if (this.entries == null) break;
					pIVar5 = System_Collections_Generic_List<object>.get_Item(this.entries,iVar4,  Method_System_Collections_Generic_List<RosterEntry>_get_Item__);
					if (pIVar5 == null) {
						return;
					}
					if (pIVar5[4].klass == null) break;
					bVar3 = System_Collections_Generic_List<int>.Contains(pIVar5[4].klass, *(int *)((long)&pIVar5[1].klass + 4),  Method_System_Collections_Generic_List<int>_Contains__);
					pMVar2 = Method_System_Collections_Generic_List<int>_Add__;
					method_00 = extraout_x1;
					if (!bVar3) {
						__this_01 = pIVar5[4].klass;
						if (__this_01 == null) break;
						item = *(uint *)((long)&pIVar5[1].klass + 4);
						method_00 = (ulong)item;
						pcVar6 = (__this_01._1).name;
						*(int *)((long)&(__this_01._1).namespaze + 4) = *(int *)((long)&(__this_01._1).namespaze + 4) + 1;
						if (pcVar6 == (char *)0x0) break;
						uVar1 = *(uint *)&(__this_01._1).namespaze;
						if (uVar1 < *(uint *)(pcVar6 + 0x18)) {
							*(uint *)&(__this_01._1).namespaze = uVar1 + 1;
							*(uint *)(pcVar6 + (long)(int)uVar1 * 4 + 0x20) = item;
						}
						else {
							System_Collections_Generic_List<int>.AddWithResize(__this_01,item, *(MethodInfo_34F3304 **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
							method_00 = extraout_x1_00;
						}
					}
					*(undefined4 *)((long)&pIVar5[1].klass + 4) = 0;
					*(undefined1 *)&pIVar5[2].monitor = 0;
					this.rankDirty = true;
					iVar4 = Wardraft_Match_MatchRoster.PresenceHash(this,method_00);
					if (iVar4 == this.lastPresence) {
						iVar4 = this.version;
					}
					else {
						this.lastPresence = iVar4;
						this.rankDirty = true;
						iVar4 = this.version + 1;
					}
					this.version = iVar4 + 1;
					return;
				}
				__this_00 = this.entries;
				iVar4 = iVar4 + 1;
			} while (__this_00 != null);
		}
		ThrowNullReferenceException();
	}

	public void RecordDeath(int victimActor, int killerActor, bool self)
	{
		int iVar1;
		Wardraft_Match_RosterEntry_o *pWVar2;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;
		MethodInfo *method_01;

		method_01 = (ulong)(uint)killerActor;
		pWVar2 = Wardraft_Match_MatchRoster.ByActor(this,victimActor,method_01);
		if (pWVar2 != null) {
			pWVar2.deaths = pWVar2.deaths + 1;
		}
		method_00 = extraout_x1;
		if ((((killerActor != victimActor) && (killerActor != 0)) && (!self)) && (pWVar2 = Wardraft_Match_MatchRoster.ByActor(this,killerActor,method_01), method_00 = extraout_x1_00, pWVar2 != null)) {
			pWVar2.kills = pWVar2.kills + 1;
		}
		this.rankDirty = true;
		iVar1 = Wardraft_Match_MatchRoster.PresenceHash(this,method_00);
		if (iVar1 == this.lastPresence) {
			iVar1 = this.version;
		}
		else {
			this.lastPresence = iVar1;
			this.rankDirty = true;
			iVar1 = this.version + 1;
		}
		this.version = iVar1 + 1;
		return;
	}

	public void Remove(RosterEntry e)
	{
		bool bVar1;
		int iVar2;
		MethodInfo *method_00;

		if (this.entries != null) {
			bVar1 = System_Collections_Generic_List<object>.Remove(this.entries, e,  Method_System_Collections_Generic_List<RosterEntry>_Remove__);
			if (bVar1) {
				this.rankDirty = true;
				iVar2 = Wardraft_Match_MatchRoster.PresenceHash(this,method_00);
				if (iVar2 == this.lastPresence) {
					iVar2 = this.version;
				}
				else {
					this.lastPresence = iVar2;
					this.rankDirty = true;
					iVar2 = this.version + 1;
				}
				this.version = iVar2 + 1;
				return;
			}
			return;
		}
		ThrowNullReferenceException();
	}

	public void ResetScores()
	{
		bool bVar1;
		MethodInfo *method_00;
		System_Collections_Generic_List_Enumerator_T__o SStack_48;

		SStack_48._list = 0x0;
		SStack_48._index = 0;
		SStack_48._version = 0;
		SStack_48._current = 0x0;
		if (this.entries != null) {
			System_Collections_Generic_List<object>.GetEnumerator(&SStack_48,this.entries,  Method_System_Collections_Generic_List<RosterEntry>_GetEnumerator__);
			while( true ) {
				bVar1 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_48,  Method_System_Collections_Generic_List_Enumerator<RosterEntry>_MoveNext__);
				if (!bVar1) break;
				SStack_48._current[2].klass = 0x0;
			}
			System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_48,  Method_System_Collections_Generic_List_Enumerator<RosterEntry>_Dispose__);
			if (this.reports != null)
			{
				System_Collections_Generic_Dictionary<int,_object>.Clear(this.reports,  Method_System_Collections_Generic_Dictionary<int,_MatchRoster_Report>_Clear__);
				Wardraft_Match_MatchRoster.Changed(this,method_00);
				return;
			}
		}
		ThrowNullReferenceException();
	}

	public void DropDisconnected()
	{
		int iVar1;
		System_Predicate_RosterEntry__o **ppSVar2;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;
		System_Collections_Generic_List_RosterEntry__o *__this_00;
		System_Predicate_object__o *__this_01;
		Wardraft_Match_MatchRoster___c_o *object;

		__this_00 = this.entries;
		if ((Wardraft_Match_MatchRoster_<>c_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Match_MatchRoster_<>c_TypeInfo,method);
			method = extraout_x1_00;
		}
		__this_01 =  Wardraft_Match_MatchRoster_<>c.__9__17_0;
		if (__this_01 == null) {
			if ((Wardraft_Match_MatchRoster_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Match_MatchRoster_<>c_TypeInfo,method);
			}
			object = Wardraft_Match_MatchRoster_<>c.__9;
			__this_01 =  func_0x02600c80(System_Predicate<RosterEntry>_TypeInfo);
			System_Predicate<object>.ctor(__this_01,object, (longlong)Method_Wardraft_Match_MatchRoster_<>c_<DropDisconnected>b__17_0__, 0x0);
			ppSVar2 = &Wardraft_Match_MatchRoster_<>c.__9__17_0;
			*ppSVar2 = __this_01;
			func_0x026009b8(ppSVar2,__this_01);
		}
		if (__this_00 != null) {
			System_Collections_Generic_List<object>.RemoveAll(__this_00, __this_01, Method_System_Collections_Generic_List<RosterEntry>_RemoveAll__);
			this.rankDirty = true;
			iVar1 = Wardraft_Match_MatchRoster.PresenceHash(this,method_00);
			if (iVar1 == this.lastPresence) {
				iVar1 = this.version;
			}
			else {
				this.lastPresence = iVar1;
				this.rankDirty = true;
				iVar1 = this.version + 1;
			}
			this.version = iVar1 + 1;
			return;
		}
		ThrowNullReferenceException();
	}

	public void Changed()
	{
		int iVar1;

		this.rankDirty = true;
		iVar1 = Wardraft_Match_MatchRoster.PresenceHash(this,method);
		if (iVar1 == this.lastPresence) {
			iVar1 = this.version;
		}
		else {
			this.lastPresence = iVar1;
			this.rankDirty = true;
			iVar1 = this.version + 1;
		}
		this.version = iVar1 + 1;
		return;
	}

	public static bool IsPresent(RosterEntry e)
	{
		undefined1 uVar1;
		bool bVar2;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		System_Func_int__bool__o *pSVar3;

		if ((e == null) || (e.actor == 0)) {
			bVar2 = false;
		}
		else {
			if ((Wardraft_Match_MatchRoster_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Match_MatchRoster_TypeInfo,method);
				method = extraout_x1_00;
			}
			pSVar3 = Wardraft_Match_MatchRoster.ActorPresent;
			if (pSVar3 != null) {
				if ((Wardraft_Match_MatchRoster_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Match_MatchRoster_TypeInfo,method);
					pSVar3 = Wardraft_Match_MatchRoster.ActorPresent;
				}
				uVar1 = (*(code *)pSVar3.invoke_impl)(pSVar3.method_code,e.actor,pSVar3.method);
				return (bool)uVar1;
			}
			bVar2 = true;
		}
		return bVar2;
	}

	public int get_PresentCount()
	{
		bool bVar1;
		System_Collections_Generic_List_RosterEntry__o *__this_00;
		Wardraft_Match_RosterEntry_o *e;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;
		int iVar2;
		int index;

		__this_00 = this.entries;
		if (__this_00 != null) {
			iVar2 = 0;
			index = 0;
			do {
				if (__this_00._size <= index) {
					return iVar2;
				}
				e =  System_Collections_Generic_List<object>.get_Item(__this_00,index,  Method_System_Collections_Generic_List<RosterEntry>_get_Item__);
				method_00 = extraout_x1;
				if ((Wardraft_Match_MatchRoster_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Match_MatchRoster_TypeInfo);
					method_00 = extraout_x1_00;
				}
				bVar1 = Wardraft_Match_MatchRoster.IsPresent(e,method_00);
				__this_00 = this.entries;
				iVar2 = iVar2 + (uint)bVar1;
				index = index + 1;
			} while (__this_00 != null);
		}
		ThrowNullReferenceException();
	}

	private int PresenceHash()
	{
		bool bVar1;
		System_Collections_Generic_List_RosterEntry__o *__this_00;
		Wardraft_Match_RosterEntry_o *e;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_00;
		int iVar2;
		int index;

		if ((Wardraft_Match_MatchRoster_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Match_MatchRoster_TypeInfo,method);
		}
		if (Wardraft_Match_MatchRoster.ActorPresent == null) {
			return 0;
		}
		__this_00 = this.entries;
		if (__this_00 != null) {
			index = 0;
			iVar2 = 0x11;
			do {
				if (__this_00._size <= index) {
					return iVar2;
				}
				e =  System_Collections_Generic_List<object>.get_Item(__this_00,index,  Method_System_Collections_Generic_List<RosterEntry>_get_Item__);
				method_00 = extraout_x1_00;
				if ((Wardraft_Match_MatchRoster_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Match_MatchRoster_TypeInfo);
					method_00 = extraout_x1_01;
				}
				bVar1 = Wardraft_Match_MatchRoster.IsPresent(e,method_00);
				if (bVar1) {
					if (e == null) break;
					iVar2 = e.actor + iVar2 * 0x1f;
				}
				__this_00 = this.entries;
				index = index + 1;
			} while (__this_00 != null);
		}
		ThrowNullReferenceException();
	}

	public IReadOnlyList<RosterEntry> get_Ranked()
	{
		uint uVar1;
		bool bVar2;
		int iVar3;
		int iVar4;
		Wardraft_Match_RosterEntry_o *pWVar5;
		System_Comparison_T__o *__this_00;
		Il2CppObject *pIVar6;
		Wardraft_Match_RosterEntry_o *pWVar7;
		Il2CppObject *pIVar8;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *pMVar9;
		System_Collections_Generic_List_RosterEntry__o *pSVar10;
		Wardraft_Match_RosterEntry_array *pWVar11;
		System_Collections_Generic_List_RosterEntry__o **ppSVar12;

		iVar3 = Wardraft_Match_MatchRoster.PresenceHash(this,method);
		if (iVar3 == this.lastPresence) {
			if (this.rankDirty == false) {
		LAB_027feb94:
				return this.ranked;
			}
		}
		else {
			this.version = this.version + 1;
			this.lastPresence = iVar3;
		}
		ppSVar12 = &this.ranked;
		pSVar10 = *ppSVar12;
		this.rankDirty = false;
		if (pSVar10 != null) {
			iVar3 = pSVar10._size;
			pSVar10._size = 0;
			pSVar10._version = pSVar10._version + 1;
			if (0 < iVar3) {
				System_Array.Clear(pSVar10._items,0,iVar3);
			}
			pSVar10 = this.entries;
			if (pSVar10 != null) {
				iVar3 = 0;
				do {
					if (pSVar10._size <= iVar3) {
						pSVar10 = *ppSVar12;
						__this_00 =  func_0x02600c80(System_Comparison<RosterEntry>_TypeInfo);
						System_Comparison<object>.ctor(__this_00,0x0, (longlong)Method_Wardraft_Match_MatchRoster_CompareDisplay__, 0x0);
						if (pSVar10 != null) {
							System_Collections_Generic_List<object>.Sort(pSVar10,__this_00,  Method_System_Collections_Generic_List<RosterEntry>_Sort__);
							pSVar10 = *ppSVar12;
							if (pSVar10 != null) {
								iVar3 = 0;
								goto LAB_027fed30;
							}
						}
						break;
					}
					pWVar5 =  System_Collections_Generic_List<object>.get_Item(pSVar10,iVar3,  Method_System_Collections_Generic_List<RosterEntry>_get_Item__);
					pMVar9 = extraout_x1_00;
					if ((Wardraft_Match_MatchRoster_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_Match_MatchRoster_TypeInfo);
						pMVar9 = extraout_x1_01;
					}
					bVar2 = Wardraft_Match_MatchRoster.IsPresent(pWVar5,pMVar9);
					if (bVar2) {
						if (this.entries == null) break;
						pSVar10 = this.ranked;
						pWVar5 =  System_Collections_Generic_List<object>.get_Item(this.entries,iVar3,  Method_System_Collections_Generic_List<RosterEntry>_get_Item__);
						pMVar9 = Method_System_Collections_Generic_List<RosterEntry>_Add__;
						if (pSVar10 == null) break;
						pWVar11 = pSVar10._items;
						pSVar10._version = pSVar10._version + 1;
						if (pWVar11 == null) break;
						uVar1 = pSVar10._size;
						if (uVar1 < (uint)pWVar11.Length) {
							pSVar10._size = uVar1 + 1;
							pWVar11[(int)uVar1] = pWVar5;
							func_0x026009b8();
						}
						else {
							System_Collections_Generic_List<object>.AddWithResize(pSVar10,pWVar5, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar9 + 0x20) + 0xc0) + 0x70));
						}
					}
					pSVar10 = this.entries;
					iVar3 = iVar3 + 1;
				} while (pSVar10 != null);
			}
		}
		goto LAB_027feee8;
		LAB_027fed30:
		do {
			if (pSVar10._size <= iVar3) goto LAB_027feb94;
			pIVar6 = System_Collections_Generic_List<object>.get_Item(pSVar10,iVar3,  Method_System_Collections_Generic_List<RosterEntry>_get_Item__);
			if (iVar3 == 0) {
		LAB_027fedac:
				iVar4 = iVar3 + 1;
			}
			else {
				if (*ppSVar12 == null) break;
				pWVar5 =  System_Collections_Generic_List<object>.get_Item(*ppSVar12,iVar3 + -1,  Method_System_Collections_Generic_List<RosterEntry>_get_Item__);
				if (*ppSVar12 == null) break;
				pMVar9 = Method_System_Collections_Generic_List<RosterEntry>_get_Item__;
				pWVar7 =  System_Collections_Generic_List<object>.get_Item(*ppSVar12,iVar3,  Method_System_Collections_Generic_List<RosterEntry>_get_Item__);
				if ((Wardraft_Match_MatchRoster_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Match_MatchRoster_TypeInfo);
				}
				iVar4 = Wardraft_Match_MatchRoster.Compare(pWVar5,pWVar7,pMVar9);
				if (iVar4 != 0) goto LAB_027fedac;
				if ((*ppSVar12 == null) || (pIVar8 = System_Collections_Generic_List<object>.get_Item(*ppSVar12,iVar3 + -1,  Method_System_Collections_Generic_List<RosterEntry>_get_Item__), pIVar8 == null)) break;
				iVar4 = *(int *)((long)&pIVar8[3].klass + 4);
			}
			if (pIVar6 == null) break;
			*(int *)((long)&pIVar6[3].klass + 4) = iVar4;
			if (*ppSVar12 == null) break;
			pIVar6 = System_Collections_Generic_List<object>.get_Item(*ppSVar12,iVar3,  Method_System_Collections_Generic_List<RosterEntry>_get_Item__);
			if (iVar3 == 0) {
		LAB_027fee50:
				pSVar10 = *ppSVar12;
				if (pSVar10 == null) break;
				if (iVar3 + 1 < pSVar10._size) {
					pWVar5 =  System_Collections_Generic_List<object>.get_Item(pSVar10,iVar3,  Method_System_Collections_Generic_List<RosterEntry>_get_Item__);
					if (*ppSVar12 == null) break;
					pMVar9 = Method_System_Collections_Generic_List<RosterEntry>_get_Item__;
					pWVar7 =  System_Collections_Generic_List<object>.get_Item(*ppSVar12,iVar3 + 1,  Method_System_Collections_Generic_List<RosterEntry>_get_Item__);
					if ((Wardraft_Match_MatchRoster_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_Match_MatchRoster_TypeInfo);
					}
					iVar4 = Wardraft_Match_MatchRoster.Compare(pWVar5,pWVar7,pMVar9);
					bVar2 = iVar4 == 0;
				}
				else {
					bVar2 = false;
				}
			}
			else {
				if (*ppSVar12 == null) break;
				pWVar5 =  System_Collections_Generic_List<object>.get_Item(*ppSVar12,iVar3 + -1,  Method_System_Collections_Generic_List<RosterEntry>_get_Item__);
				if (*ppSVar12 == null) break;
				pMVar9 = Method_System_Collections_Generic_List<RosterEntry>_get_Item__;
				pWVar7 =  System_Collections_Generic_List<object>.get_Item(*ppSVar12,iVar3,  Method_System_Collections_Generic_List<RosterEntry>_get_Item__);
				if ((Wardraft_Match_MatchRoster_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Match_MatchRoster_TypeInfo);
				}
				iVar4 = Wardraft_Match_MatchRoster.Compare(pWVar5,pWVar7,pMVar9);
				if (iVar4 != 0) goto LAB_027fee50;
				bVar2 = true;
			}
			if (pIVar6 == null) break;
			*(bool *)&pIVar6[3].monitor = bVar2;
			pSVar10 = *ppSVar12;
			iVar3 = iVar3 + 1;
		} while (pSVar10 != null);
		LAB_027feee8:
		ThrowNullReferenceException();
	}

	public static bool EarnsMedal(RosterEntry e)
	{
		bool bVar1;

		bVar1 = false;
		if (e != null) {
			if (2 < e.place - 1U) {
				return false;
			}
			bVar1 = 0 < e.kills;
		}
		return bVar1;
	}

	public static bool ShowsPlace(RosterEntry e)
	{
		bool bVar1;

		bVar1 = false;
		if (e != null) {
			bVar1 = 0 < e.place;
		}
		return bVar1;
	}

	public static bool ShowsPlaceNumber(RosterEntry e, bool anyKills)
	{
		bool bVar1;

		if ((Wardraft_Match_MatchRoster_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if (e == null) {
			bVar1 = false;
		}
		else {
			bVar1 = 0 < e.place;
		}
		return bVar1;
	}

	public static bool AnyKills(IReadOnlyList<RosterEntry> ranked)
	{
		ushort uVar1;
		ushort uVar2;
		ushort uVar3;
		int iVar4;
		VirtualInvokeData *pVVar5;
		long lVar6;
		System_Collections_Generic_IReadOnlyList_RosterEntry__c *pSVar7;
		ulong uVar8;
		int *piVar9;
		int iVar10;

		if (ranked == null) {
			return false;
		}
		iVar10 = 0;
		do {
			pSVar7 = ranked.klass;
			uVar1._0_1_ = (pSVar7._2).rank;
			uVar1._1_1_ = (pSVar7._2).minimumAlignment;
			uVar8 = (ulong)uVar1;
			if (uVar8 != 0) {
				piVar9 = &((pSVar7._1).interfaceOffsets).offset;
				do {
					if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar9 + -2)).interfaceType == System_Collections_Generic_IReadOnlyCollection<RosterEntry>_TypeInfo) {
						pVVar5 = pSVar7.vtable + *piVar9;
						goto LAB_027ff08c;
					}
					uVar8 = uVar8 - 1;
					piVar9 = piVar9 + 4;
				} while (uVar8 != 0);
			}
			pVVar5 = (VirtualInvokeData *) func_0x025e35b8(ranked, System_Collections_Generic_IReadOnlyCollection<RosterEntry>_TypeInfo,0);
		LAB_027ff08c:
			iVar4 = (*pVVar5.methodPtr)(ranked,pVVar5.method);
			if (iVar4 <= iVar10) {
				return false;
			}
			pSVar7 = ranked.klass;
			uVar2._0_1_ = (pSVar7._2).rank;
			uVar2._1_1_ = (pSVar7._2).minimumAlignment;
			uVar8 = (ulong)uVar2;
			if (uVar8 != 0) {
				piVar9 = &((pSVar7._1).interfaceOffsets).offset;
				do {
					if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar9 + -2)).interfaceType == System_Collections_Generic_IReadOnlyList<RosterEntry>_TypeInfo) {
						pVVar5 = pSVar7.vtable + *piVar9;
						goto LAB_027ff0f0;
					}
					uVar8 = uVar8 - 1;
					piVar9 = piVar9 + 4;
				} while (uVar8 != 0);
			}
			pVVar5 = (VirtualInvokeData *) func_0x025e35b8(ranked,System_Collections_Generic_IReadOnlyList<RosterEntry>_TypeInfo,0);
		LAB_027ff0f0:
			lVar6 = (*pVVar5.methodPtr)(ranked,iVar10,pVVar5.method);
			if (lVar6 != 0) {
				pSVar7 = ranked.klass;
				uVar3._0_1_ = (pSVar7._2).rank;
				uVar3._1_1_ = (pSVar7._2).minimumAlignment;
				uVar8 = (ulong)uVar3;
				if (uVar8 != 0) {
					piVar9 = &((pSVar7._1).interfaceOffsets).offset;
					do {
						if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar9 + -2)).interfaceType == System_Collections_Generic_IReadOnlyList<RosterEntry>_TypeInfo) {
							pVVar5 = pSVar7.vtable + *piVar9;
							goto LAB_027ff150;
						}
						uVar8 = uVar8 - 1;
						piVar9 = piVar9 + 4;
					} while (uVar8 != 0);
				}
				pVVar5 = (VirtualInvokeData *) func_0x025e35b8(ranked,System_Collections_Generic_IReadOnlyList<RosterEntry>_TypeInfo,0);
		LAB_027ff150:
				lVar6 = (*pVVar5.methodPtr)(ranked,iVar10,pVVar5.method);
				if (0 < *(int *)(lVar6 + 0x20)) {
					return iVar10 < iVar4;
				}
			}
			iVar10 = iVar10 + 1;
		} while( true );
	}

	private static int CompareDisplay(RosterEntry a, RosterEntry b)
	{
		int iVar1;

		if ((Wardraft_Match_MatchRoster_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		iVar1 = Wardraft_Match_MatchRoster.Compare(a,b,method);
		if (iVar1 != 0) {
			return iVar1;
		}
		if ((a != null) && (b != null)) {
			if (a.uid < b.uid) {
				return -1;
			}
			return (int)(b.uid < a.uid);
		}
		ThrowNullReferenceException();
	}

	public static int Compare(RosterEntry a, RosterEntry b)
	{
		int iVar1;

		iVar1 = System_Int32.CompareTo((int)b + 0x20,a.kills);
		if (iVar1 != 0) {
			return iVar1;
		}
		if (a.deaths < b.deaths) {
			return -1;
		}
		return (int)(b.deaths < a.deaths);
	}

	public void Write(NetWriter w)
	{
		byte v;
		System_String_o *s;
		Il2CppObject *pIVar1;
		bool bVar2;
		int iVar3;
		System_Collections_Generic_List_Enumerator_T__o SStack_78;
		System_Collections_Generic_List_Enumerator_T__o SStack_60;

		SStack_60._list = 0x0;
		SStack_60._index = 0;
		SStack_60._version = 0;
		SStack_60._current = 0x0;
		if ((this.entries != null) && (w != null)) {
			Wardraft_Network_Items_NetWriter.Byte(w,(byte)this.entries._size);
			if (this.entries != null) {
				System_Collections_Generic_List<object>.GetEnumerator(&SStack_78,this.entries,  Method_System_Collections_Generic_List<RosterEntry>_GetEnumerator__);
				SStack_60._index = SStack_78._index;
				SStack_60._version = SStack_78._version;
				SStack_60._list = SStack_78._list;
				SStack_60._current = SStack_78._current;
				while( true ) {
					bVar2 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_60,  Method_System_Collections_Generic_List_Enumerator<RosterEntry>_MoveNext__);
					pIVar1 = SStack_60._current;
					if (!bVar2) {
						System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_60,  Method_System_Collections_Generic_List_Enumerator<RosterEntry>_Dispose__);
						return;
					}
					if (SStack_60._current == null) break;
					Wardraft_Network_Items_NetWriter.Int(w,*(int *)&SStack_60._current[1].klass);
					Wardraft_Network_Items_NetWriter.Int(w,*(int *)((long)&pIVar1[1].klass + 4));
					iVar3 = *(int *)&pIVar1[2].klass;
					if ((System_Math_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					iVar3 = System_Math.Min(iVar3,0xffff);
					Wardraft_Network_Items_NetWriter.UShort(w,(short)iVar3);
					iVar3 = System_Math.Min(*(int *)((long)&pIVar1[2].klass + 4),0xffff);
					Wardraft_Network_Items_NetWriter.UShort(w,(short)iVar3);
					v = *(byte *)&pIVar1[2].monitor;
					if (*(char *)((long)&pIVar1[2].monitor + 1) != '\0') {
						v = *(byte *)&pIVar1[2].monitor | 2;
					}
					if (*(char *)((long)&pIVar1[2].monitor + 2) != '\0') {
						v = v | 4;
					}
					if (*(char *)((long)&pIVar1[2].monitor + 3) != '\0') {
						v = v | 8;
					}
					if (*(char *)((long)&pIVar1[2].monitor + 4) != '\0') {
						v = v | 0x10;
					}
					Wardraft_Network_Items_NetWriter.Byte(w,v);
					iVar3 = *(int *)&pIVar1[3].klass;
					if ((System_Math_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					iVar3 = System_Math.Min(0xff,iVar3);
					iVar3 = System_Math.Max(0,iVar3);
					Wardraft_Network_Items_NetWriter.Byte(w,(byte)iVar3);
					s = "";
					if (pIVar1[1].monitor != null) {
						s = pIVar1[1].monitor;
					}
					Wardraft_Network_Items_NetWriter.ShortString(w,s);
				}
				ThrowNullReferenceException();
			}
		}
		ThrowNullReferenceException();
	}

	public bool Read(ref NetReader r)
	{
		uint uVar1;
		bool bVar2;
		bool bVar3;
		Il2CppObject *pIVar4;
		Il2CppObject *pIVar5;
		Il2CppObject *pIVar6;
		System_String_o *message;
		Wardraft_Match_MatchRoster_c *pWVar7;
		Wardraft_Match_RosterEntry_o *pWVar8;
		Il2CppClass *pIVar9;
		MethodInfo *method_00;
		MethodInfo *pMVar10;
		System_Collections_Generic_List_RosterEntry__o *pSVar11;
		char *pcVar12;
		int iVar13;
		int iVar14;
		System_Collections_Generic_List_Enumerator_T__o SStack_b0;
		undefined4 uStack_98;
		undefined4 uStack_94;
		undefined1 auStack_90 [16];
		Il2CppObject *pIStack_80;

		pMVar10 = 0x0;
		auStack_90._0_8_ = 0x0;
		auStack_90._8_4_ = 0;
		auStack_90._12_4_ = 0;
		pIStack_80 = 0x0;
		if ((Wardraft_Match_MatchRoster_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = Wardraft_Match_MatchRoster.ReadList(r,Wardraft_Match_MatchRoster.readScratch,pMVar10);
		if (!bVar2) {
			return bVar2;
		}
		iVar13 = 0;
		while( true ) {
			if ((Wardraft_Match_MatchRoster_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar7 = Wardraft_Match_MatchRoster_TypeInfo;
			pSVar11 = Wardraft_Match_MatchRoster.readScratch;
			if (pSVar11 == null) break;
			if (pSVar11._size <= iVar13) {
				this._LastReadKept_k__BackingField = 0;
				iVar13 = 0;
				goto LAB_027ff868;
			}
			if ((Wardraft_Match_MatchRoster_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pSVar11 = Wardraft_Match_MatchRoster.readScratch;
				if (pSVar11 == null) break;
			}
			pIVar4 = System_Collections_Generic_List<object>.get_Item(pSVar11,iVar13,  Method_System_Collections_Generic_List<RosterEntry>_get_Item__);
			if (pIVar4 == null) break;
			if (0 < *(int *)&pIVar4[1].klass) {
				pSVar11 = this.entries;
				if (pSVar11 == null) break;
				iVar14 = 0;
				while (iVar14 < pSVar11._size) {
					pIVar5 = System_Collections_Generic_List<object>.get_Item(pSVar11,iVar14,  Method_System_Collections_Generic_List<RosterEntry>_get_Item__);
					if (pIVar5 == null) goto LAB_02800044;
					if (*(int *)&pIVar5[1].klass == *(int *)&pIVar4[1].klass) {
						if ((this.entries == null) || (pIVar5 = System_Collections_Generic_List<object>.get_Item(this.entries, iVar14, Method_System_Collections_Generic_List<RosterEntry>_get_Item__), pIVar5 == null)) goto LAB_02800044;
						if (*(int *)((long)&pIVar5[1].klass + 4) != *(int *)((long)&pIVar4[1].klass + 4)) {
							SStack_b0._list._0_4_ = *(undefined4 *)&pIVar4[1].klass;
							pIVar5 = func_0x02600b74(int_TypeInfo,&SStack_b0);
							if ((this.entries == null) || (pIVar6 = System_Collections_Generic_List<object>.get_Item(this.entries, iVar14, Method_System_Collections_Generic_List<RosterEntry>_get_Item__), pIVar6 == null)) goto LAB_02800044;
							uStack_94 = *(undefined4 *)((long)&pIVar6[1].klass + 4);
							pIVar6 = func_0x02600b74(int_TypeInfo,&uStack_94);
							uStack_98 = *(undefined4 *)((long)&pIVar4[1].klass + 4);
							pIVar4 = func_0x02600b74(int_TypeInfo,&uStack_98);
							message = System_String.Format("[Match] roster from the authority: uid {0} actor {1} -> {2}",pIVar5,pIVar6,pIVar4);
							if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(UnityEngine_Debug_TypeInfo);
							}
							UnityEngine_Debug.Log(message);
							break;
						}
					}
					pSVar11 = this.entries;
					iVar14 = iVar14 + 1;
					if (pSVar11 == null) goto LAB_02800044;
				}
			}
			iVar13 = iVar13 + 1;
		}
		LAB_02800044:
		ThrowNullReferenceException();
		LAB_027ff868:
		if ((pWVar7._2).cctor_finished == 0) {
			func_0x02600b6c();
			pWVar7 = Wardraft_Match_MatchRoster_TypeInfo;
		}
		pSVar11 = pWVar7.static_fields.readScratch;
		if (pSVar11 == null) goto LAB_02800044;
		if (pSVar11._size <= iVar13) {
			pSVar11 = this.entries;
			if (pSVar11 != null) {
				iVar13 = pSVar11._size;
				pSVar11._size = 0;
				pSVar11._version = pSVar11._version + 1;
				if (0 < iVar13) {
					System_Array.Clear(pSVar11._items,0,iVar13);
					pSVar11 = this.entries;
				}
				if ((Wardraft_Match_MatchRoster_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if (pSVar11 != null) {
					System_Collections_Generic_List<object>.AddRange(pSVar11,  Wardraft_Match_MatchRoster.readScratch,  Method_System_Collections_Generic_List<RosterEntry>_AddRange__);
					Wardraft_Match_MatchRoster.Changed(this,method_00);
					return bVar2;
				}
			}
			goto LAB_02800044;
		}
		if ((pWVar7._2).cctor_finished == 0) {
			func_0x02600b6c();
			pSVar11 = Wardraft_Match_MatchRoster.readScratch;
			if (pSVar11 == null) goto LAB_02800044;
		}
		pMVar10 = Method_System_Collections_Generic_List<RosterEntry>_get_Item__;
		pIVar4 = System_Collections_Generic_List<object>.get_Item(pSVar11,iVar13,  Method_System_Collections_Generic_List<RosterEntry>_get_Item__);
		if (pIVar4 == null) goto LAB_02800044;
		if ((*(int *)&pIVar4[1].klass != 0) && (pWVar8 = Wardraft_Match_MatchRoster.ByUid(this,*(int *)&pIVar4[1].klass,pMVar10), pWVar8 != null)) {
			if (pWVar8.formerActors == null) goto LAB_02800044;
			System_Collections_Generic_List<int>.GetEnumerator(&SStack_b0,pWVar8.formerActors, Method_System_Collections_Generic_List<int>_GetEnumerator__);
			auStack_90._0_8_ = CONCAT44(SStack_b0._list._4_4_,SStack_b0._list._0_4_);
			auStack_90._8_4_ = SStack_b0._index;
			auStack_90._12_4_ = SStack_b0._version;
			pIStack_80 = SStack_b0._current;
			while (bVar3 = System_Collections_Generic_List_Enumerator<int>.MoveNext(auStack_90,  Method_System_Collections_Generic_List_Enumerator<int>_MoveNext__), bVar3) {
				iVar14 = (int)pIStack_80;
				if ((int)pIStack_80 != *(int *)((long)&pIVar4[1].klass + 4)) {
					bVar3 = System_Collections_Generic_List<int>.Contains(pIVar4[4].klass,(int)pIStack_80, Method_System_Collections_Generic_List<int>_Contains__);
					pMVar10 = Method_System_Collections_Generic_List<int>_Add__;
					if (!bVar3) {
						pIVar9 = pIVar4[4].klass;
						pcVar12 = (pIVar9._1).name;
						*(int *)((long)&(pIVar9._1).namespaze + 4) = *(int *)((long)&(pIVar9._1).namespaze + 4) + 1;
						uVar1 = *(uint *)&(pIVar9._1).namespaze;
						if (uVar1 < *(uint *)(pcVar12 + 0x18)) {
							*(uint *)&(pIVar9._1).namespaze = uVar1 + 1;
							*(int *)(pcVar12 + (long)(int)uVar1 * 4 + 0x20) = iVar14;
						}
						else {
							System_Collections_Generic_List<int>.AddWithResize(pIVar9,iVar14, *(MethodInfo_34F3304 **)(*(long *)(*(long *)(pMVar10 + 0x20) + 0xc0) + 0x70));
						}
					}
				}
			}
			System_Collections_Generic_List_Enumerator<int>.Dispose(auStack_90,  Method_System_Collections_Generic_List_Enumerator<int>_Dispose__);
			iVar14 = pWVar8.actor;
			if ((iVar14 != 0) && (iVar14 != *(int *)((long)&pIVar4[1].klass + 4))) {
				if (pIVar4[4].klass == null) goto LAB_02800044;
				bVar3 = System_Collections_Generic_List<int>.Contains(pIVar4[4].klass,iVar14,  Method_System_Collections_Generic_List<int>_Contains__);
				pMVar10 = Method_System_Collections_Generic_List<int>_Add__;
				if (!bVar3) {
					pIVar9 = pIVar4[4].klass;
					if (pIVar9 == null) goto LAB_02800044;
					iVar14 = pWVar8.actor;
					pcVar12 = (pIVar9._1).name;
					*(int *)((long)&(pIVar9._1).namespaze + 4) = *(int *)((long)&(pIVar9._1).namespaze + 4) + 1;
					if (pcVar12 == (char *)0x0) goto LAB_02800044;
					uVar1 = *(uint *)&(pIVar9._1).namespaze;
					if (uVar1 < *(uint *)(pcVar12 + 0x18)) {
						*(uint *)&(pIVar9._1).namespaze = uVar1 + 1;
						*(int *)(pcVar12 + (long)(int)uVar1 * 4 + 0x20) = iVar14;
					}
					else {
						System_Collections_Generic_List<int>.AddWithResize(pIVar9,iVar14, *(MethodInfo_34F3304 **)(*(long *)(*(long *)(pMVar10 + 0x20) + 0xc0) + 0x70));
					}
				}
			}
		}
		iVar13 = iVar13 + 1;
		pWVar7 = Wardraft_Match_MatchRoster_TypeInfo;
		goto LAB_027ff868;
	}

	[CompilerGenerated]
	public static int get_KillsKept()
	{
		if ((Wardraft_Match_MatchRoster_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Match_MatchRoster._KillsKept_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_KillsKept(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Match_MatchRoster_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Match_MatchRoster_TypeInfo,method);
		}
		Wardraft_Match_MatchRoster._KillsKept_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public int get_LastReadKept()
	{
		return this._LastReadKept_k__BackingField;
	}

	[CompilerGenerated]
	private void set_LastReadKept(int value)
	{
		this._LastReadKept_k__BackingField = value;
		return;
	}

	public bool Read(ref NetReader r, bool sameRound)
	{
		uint uVar1;
		bool bVar2;
		bool bVar3;
		bool bVar4;
		Il2CppObject *pIVar5;
		Il2CppObject *pIVar6;
		Il2CppObject *pIVar7;
		System_String_o *pSVar8;
		Wardraft_Match_MatchRoster_c *pWVar9;
		Wardraft_Match_RosterEntry_o *pWVar10;
		Il2CppClass *pIVar11;
		System_Object_array *args;
		long lVar12;
		System_Collections_Generic_List_int__o *__this_00;
		undefined8 uVar13;
		MethodInfo *method_00;
		MethodInfo *pMVar14;
		System_Collections_Generic_List_RosterEntry__o *pSVar15;
		char *pcVar16;
		System_Int32_array *pSVar17;
		Wardraft_Match_RosterEntry_array *pWVar18;
		Wardraft_Match_MatchRoster_StaticFields *pWVar19;
		int iVar20;
		int iVar21;
		float fVar22;
		int iStack_b8;
		int iStack_b4;
		System_Collections_Generic_List_Enumerator_T__o SStack_b0;
		undefined4 uStack_98;
		undefined4 uStack_94;
		undefined1 auStack_90 [16];
		Il2CppObject *pIStack_80;

		pMVar14 = (ulong)sameRound;
		auStack_90._0_8_ = 0x0;
		auStack_90._8_4_ = 0;
		auStack_90._12_4_ = 0;
		pIStack_80 = 0x0;
		if ((Wardraft_Match_MatchRoster_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = Wardraft_Match_MatchRoster.ReadList(r,Wardraft_Match_MatchRoster.readScratch,pMVar14);
		if (!bVar3) {
			return bVar3;
		}
		iVar20 = 0;
		while( true ) {
			if ((Wardraft_Match_MatchRoster_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar9 = Wardraft_Match_MatchRoster_TypeInfo;
			pWVar19 = Wardraft_Match_MatchRoster_TypeInfo.static_fields;
			pSVar15 = pWVar19.readScratch;
			if (pSVar15 == null) break;
			if (pSVar15._size <= iVar20) {
				this._LastReadKept_k__BackingField = 0;
				if (sameRound) {
					if ((pWVar9._2).cctor_finished == 0) {
						func_0x02600b6c();
						pWVar19 = Wardraft_Match_MatchRoster_TypeInfo.static_fields;
						pWVar9 = Wardraft_Match_MatchRoster_TypeInfo;
					}
					bVar2 = pWVar19.MergeScores == false;
				}
				else {
					bVar2 = true;
				}
				iVar20 = 0;
				goto LAB_027ff868;
			}
			if ((Wardraft_Match_MatchRoster_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pSVar15 = Wardraft_Match_MatchRoster.readScratch;
				if (pSVar15 == null) break;
			}
			pIVar5 = System_Collections_Generic_List<object>.get_Item(pSVar15,iVar20,  Method_System_Collections_Generic_List<RosterEntry>_get_Item__);
			if (pIVar5 == null) break;
			if (0 < *(int *)&pIVar5[1].klass) {
				pSVar15 = this.entries;
				if (pSVar15 == null) break;
				iVar21 = 0;
				while (iVar21 < pSVar15._size) {
					pIVar6 = System_Collections_Generic_List<object>.get_Item(pSVar15,iVar21,  Method_System_Collections_Generic_List<RosterEntry>_get_Item__);
					if (pIVar6 == null) goto LAB_02800044;
					if (*(int *)&pIVar6[1].klass == *(int *)&pIVar5[1].klass) {
						if ((this.entries == null) || (pIVar6 = System_Collections_Generic_List<object>.get_Item(this.entries, iVar21, Method_System_Collections_Generic_List<RosterEntry>_get_Item__), pIVar6 == null)) goto LAB_02800044;
						if (*(int *)((long)&pIVar6[1].klass + 4) != *(int *)((long)&pIVar5[1].klass + 4)) {
							SStack_b0._list._0_4_ = *(undefined4 *)&pIVar5[1].klass;
							pIVar6 = func_0x02600b74(int_TypeInfo,&SStack_b0);
							if ((this.entries == null) || (pIVar7 = System_Collections_Generic_List<object>.get_Item(this.entries, iVar21, Method_System_Collections_Generic_List<RosterEntry>_get_Item__), pIVar7 == null)) goto LAB_02800044;
							uStack_94 = *(undefined4 *)((long)&pIVar7[1].klass + 4);
							pIVar7 = func_0x02600b74(int_TypeInfo,&uStack_94);
							uStack_98 = *(undefined4 *)((long)&pIVar5[1].klass + 4);
							pIVar5 = func_0x02600b74(int_TypeInfo,&uStack_98);
							pSVar8 = System_String.Format("[Match] roster from the authority: uid {0} actor {1} -> {2}",pIVar6,pIVar7,pIVar5);
							if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(UnityEngine_Debug_TypeInfo);
							}
							UnityEngine_Debug.Log(pSVar8);
							break;
						}
					}
					pSVar15 = this.entries;
					iVar21 = iVar21 + 1;
					if (pSVar15 == null) goto LAB_02800044;
				}
			}
			iVar20 = iVar20 + 1;
		}
		goto LAB_02800044;
		LAB_027ff868:
		if ((pWVar9._2).cctor_finished == 0) {
			func_0x02600b6c();
			pWVar9 = Wardraft_Match_MatchRoster_TypeInfo;
		}
		pSVar15 = pWVar9.static_fields.readScratch;
		if (pSVar15 == null) goto LAB_02800044;
		if (pSVar15._size <= iVar20) {
			pSVar15 = this.entries;
			if (bVar2) {
				if (pSVar15 != null) goto LAB_027ffde8;
			}
			else if (pSVar15 != null) {
				iVar20 = 0;
				goto LAB_027ffe88;
			}
			goto LAB_02800044;
		}
		if ((pWVar9._2).cctor_finished == 0) {
			func_0x02600b6c();
			pSVar15 = Wardraft_Match_MatchRoster.readScratch;
			if (pSVar15 == null) goto LAB_02800044;
		}
		pMVar14 = Method_System_Collections_Generic_List<RosterEntry>_get_Item__;
		pIVar5 = System_Collections_Generic_List<object>.get_Item(pSVar15,iVar20,  Method_System_Collections_Generic_List<RosterEntry>_get_Item__);
		if (pIVar5 == null) goto LAB_02800044;
		if ((*(int *)&pIVar5[1].klass != 0) && (pWVar10 = Wardraft_Match_MatchRoster.ByUid(this,*(int *)&pIVar5[1].klass,pMVar14), pWVar10 != null)) {
			if (pWVar10.formerActors == null) goto LAB_02800044;
			System_Collections_Generic_List<int>.GetEnumerator(&SStack_b0,pWVar10.formerActors, Method_System_Collections_Generic_List<int>_GetEnumerator__);
			auStack_90._0_8_ = CONCAT44(SStack_b0._list._4_4_,SStack_b0._list._0_4_);
			auStack_90._8_4_ = SStack_b0._index;
			auStack_90._12_4_ = SStack_b0._version;
			pIStack_80 = SStack_b0._current;
			while (bVar4 = System_Collections_Generic_List_Enumerator<int>.MoveNext(auStack_90,  Method_System_Collections_Generic_List_Enumerator<int>_MoveNext__), bVar4) {
				iVar21 = (int)pIStack_80;
				if ((int)pIStack_80 != *(int *)((long)&pIVar5[1].klass + 4)) {
					bVar4 = System_Collections_Generic_List<int>.Contains(pIVar5[4].klass,(int)pIStack_80, Method_System_Collections_Generic_List<int>_Contains__);
					pMVar14 = Method_System_Collections_Generic_List<int>_Add__;
					if (!bVar4) {
						pIVar11 = pIVar5[4].klass;
						pcVar16 = (pIVar11._1).name;
						*(int *)((long)&(pIVar11._1).namespaze + 4) = *(int *)((long)&(pIVar11._1).namespaze + 4) + 1;
						uVar1 = *(uint *)&(pIVar11._1).namespaze;
						if (uVar1 < *(uint *)(pcVar16 + 0x18)) {
							*(uint *)&(pIVar11._1).namespaze = uVar1 + 1;
							*(int *)(pcVar16 + (long)(int)uVar1 * 4 + 0x20) = iVar21;
						}
						else {
							System_Collections_Generic_List<int>.AddWithResize(pIVar11,iVar21, *(MethodInfo_34F3304 **)(*(long *)(*(long *)(pMVar14 + 0x20) + 0xc0) + 0x70));
						}
					}
				}
			}
			System_Collections_Generic_List_Enumerator<int>.Dispose(auStack_90,  Method_System_Collections_Generic_List_Enumerator<int>_Dispose__);
			iVar21 = pWVar10.actor;
			if ((iVar21 != 0) && (iVar21 != *(int *)((long)&pIVar5[1].klass + 4))) {
				if (pIVar5[4].klass == null) goto LAB_02800044;
				bVar4 = System_Collections_Generic_List<int>.Contains(pIVar5[4].klass,iVar21,  Method_System_Collections_Generic_List<int>_Contains__);
				pMVar14 = Method_System_Collections_Generic_List<int>_Add__;
				if (!bVar4) {
					pIVar11 = pIVar5[4].klass;
					if (pIVar11 == null) goto LAB_02800044;
					iVar21 = pWVar10.actor;
					pcVar16 = (pIVar11._1).name;
					*(int *)((long)&(pIVar11._1).namespaze + 4) = *(int *)((long)&(pIVar11._1).namespaze + 4) + 1;
					if (pcVar16 == (char *)0x0) goto LAB_02800044;
					uVar1 = *(uint *)&(pIVar11._1).namespaze;
					if (uVar1 < *(uint *)(pcVar16 + 0x18)) {
						*(uint *)&(pIVar11._1).namespaze = uVar1 + 1;
						*(int *)(pcVar16 + (long)(int)uVar1 * 4 + 0x20) = iVar21;
					}
					else {
						System_Collections_Generic_List<int>.AddWithResize(pIVar11,iVar21, *(MethodInfo_34F3304 **)(*(long *)(*(long *)(pMVar14 + 0x20) + 0xc0) + 0x70));
					}
				}
			}
			if (((!bVar2) && (-1 < *(int *)&pIVar5[1].klass)) && ((*(int *)&pIVar5[2].klass < pWVar10.kills || (*(int *)((long)&pIVar5[2].klass + 4) < pWVar10.deaths)))) {
				this._LastReadKept_k__BackingField = this._LastReadKept_k__BackingField + 1;
				if ((Wardraft_Match_MatchRoster_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Match_MatchRoster_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				iVar21 = Wardraft_Match_MatchRoster._KillsKept_k__BackingField;
				if ((Wardraft_Match_MatchRoster_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Match_MatchRoster._KillsKept_k__BackingField = iVar21 + 1;
				fVar22 = UnityEngine_Time.get_unscaledTime();
				if (10.0 < fVar22 - Wardraft_Match_MatchRoster.lastKeptLog) {
					fVar22 = UnityEngine_Time.get_unscaledTime();
					if ((Wardraft_Match_MatchRoster_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_Match_MatchRoster.lastKeptLog = fVar22;
					args = func_0x02600adc(object___TypeInfo,5);
					SStack_b0._list._0_4_ = *(undefined4 *)&pIVar5[1].klass;
					pIVar6 = func_0x02600b74(int_TypeInfo,&SStack_b0);
					if (args == null) goto LAB_02800044;
					if ((pIVar6 != null) && (lVar12 = func_0x02600b70(pIVar6,(((args.obj).klass)._1).element_class), lVar12 == 0))
					{
		LAB_0280004c:
						uVar13 = func_0x02600cac();
						FUN_02600b5c(uVar13,0);
					}
					if ((int)args.Length == 0) {
		LAB_02800048:
						ThrowIndexOutOfRangeException();
					}
					args[0] = pIVar6;
					func_0x026009b8(args.m_Items,pIVar6);
					uStack_94 = *(undefined4 *)&pIVar5[2].klass;
					pIVar6 = func_0x02600b74(int_TypeInfo,&uStack_94);
					if ((pIVar6 != null) && (lVar12 = func_0x02600b70(pIVar6,(((args.obj).klass)._1).element_class), lVar12 == 0)) goto LAB_0280004c;
					if ((uint)args.Length < 2) goto LAB_02800048;
					args[1] = pIVar6;
					func_0x026009b8(args.m_Items + 1,pIVar6);
					uStack_98 = *(undefined4 *)((long)&pIVar5[2].klass + 4);
					pIVar6 = func_0x02600b74(int_TypeInfo,&uStack_98);
					if ((pIVar6 != null) && (lVar12 = func_0x02600b70(pIVar6,(((args.obj).klass)._1).element_class), lVar12 == 0)) goto LAB_0280004c;
					if ((uint)args.Length < 3) goto LAB_02800048;
					args[2] = pIVar6;
					func_0x026009b8(args.m_Items + 2,pIVar6);
					iStack_b4 = pWVar10.kills;
					pIVar6 = func_0x02600b74(int_TypeInfo,&iStack_b4);
					if ((pIVar6 != null) && (lVar12 = func_0x02600b70(pIVar6,(((args.obj).klass)._1).element_class), lVar12 == 0)) goto LAB_0280004c;
					if ((uint)args.Length < 4) goto LAB_02800048;
					args[3] = pIVar6;
					func_0x026009b8(args.m_Items + 3,pIVar6);
					iStack_b8 = pWVar10.deaths;
					pIVar6 = func_0x02600b74(int_TypeInfo,&iStack_b8);
					if ((pIVar6 != null) && (lVar12 = func_0x02600b70(pIVar6,(((args.obj).klass)._1).element_class), lVar12 == 0)) goto LAB_0280004c;
					if ((uint)args.Length < 5) goto LAB_02800048;
					args[4] = pIVar6;
					func_0x026009b8(args.m_Items + 4,pIVar6);
					pSVar8 = System_String.Format("[Match] (v61) authority copy behind for uid {0}: {1}/{2} < ours {3}/{4}: kept ours (same round, kills never go down).",args);
					if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Debug_TypeInfo);
					}
					UnityEngine_Debug.LogWarning(pSVar8);
				}
				if (*(int *)&pIVar5[2].klass < pWVar10.kills) {
					*(int *)&pIVar5[2].klass = pWVar10.kills;
				}
				if (*(int *)((long)&pIVar5[2].klass + 4) < pWVar10.deaths) {
					*(int *)((long)&pIVar5[2].klass + 4) = pWVar10.deaths;
				}
			}
		}
		iVar20 = iVar20 + 1;
		pWVar9 = Wardraft_Match_MatchRoster_TypeInfo;
		goto LAB_027ff868;
		LAB_027ffde8:
		iVar20 = pSVar15._size;
		pSVar15._size = 0;
		pSVar15._version = pSVar15._version + 1;
		if (0 < iVar20) {
			System_Array.Clear(pSVar15._items,0,iVar20);
			pSVar15 = this.entries;
		}
		if ((Wardraft_Match_MatchRoster_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if (pSVar15 != null) {
			System_Collections_Generic_List<object>.AddRange(pSVar15,  Wardraft_Match_MatchRoster.readScratch, Method_System_Collections_Generic_List<RosterEntry>_AddRange__);
			Wardraft_Match_MatchRoster.Changed(this,method_00);
			return bVar3;
		}
		goto LAB_02800044;
		LAB_027ffe88:
		do {
			if (pSVar15._size <= iVar20) goto LAB_027ffde8;
			pWVar10 =  System_Collections_Generic_List<object>.get_Item(pSVar15,iVar20,  Method_System_Collections_Generic_List<RosterEntry>_get_Item__);
			if (pWVar10 == null) break;
			if ((0 < pWVar10.uid) && ((pWVar10.kills != 0 || (pWVar10.deaths != 0)))) {
				iVar21 = 0;
				do {
					if ((Wardraft_Match_MatchRoster_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar15 = Wardraft_Match_MatchRoster.readScratch;
					if (pSVar15 == null) goto LAB_02800044;
					if (pSVar15._size <= iVar21) {
						if (pWVar10.actor != 0) {
							if (pWVar10.formerActors == null) goto LAB_02800044;
							bVar2 = System_Collections_Generic_List<int>.Contains(pWVar10.formerActors,pWVar10.actor,  Method_System_Collections_Generic_List<int>_Contains__);
							pMVar14 = Method_System_Collections_Generic_List<int>_Add__;
							if (!bVar2) {
								__this_00 = pWVar10.formerActors;
								if (__this_00 == null) goto LAB_02800044;
								iVar21 = pWVar10.actor;
								pSVar17 = __this_00._items;
								__this_00._version = __this_00._version + 1;
								if (pSVar17 == null) goto LAB_02800044;
								uVar1 = __this_00._size;
								if (uVar1 < (uint)pSVar17.Length) {
									__this_00._size = uVar1 + 1;
									pSVar17[(int)uVar1] = iVar21;
								}
								else {
									System_Collections_Generic_List<int>.AddWithResize(__this_00,iVar21, *(MethodInfo_34F3304 **) (*(long *)(*(long *)(pMVar14 + 0x20) + 0xc0) + 0x70));
								}
							}
						}
						pWVar10.actor = 0;
						pWVar10.ready = false;
						if ((Wardraft_Match_MatchRoster_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pMVar14 = Method_System_Collections_Generic_List<RosterEntry>_Add__;
						pSVar15 = Wardraft_Match_MatchRoster.readScratch;
						if (pSVar15 == null) goto LAB_02800044;
						pWVar18 = pSVar15._items;
						pSVar15._version = pSVar15._version + 1;
						if (pWVar18 == null) goto LAB_02800044;
						uVar1 = pSVar15._size;
						if (uVar1 < (uint)pWVar18.Length) {
							pSVar15._size = uVar1 + 1;
							pWVar18[(int)uVar1] = pWVar10;
							func_0x026009b8(pWVar18.m_Items + (int)uVar1,pWVar10);
						}
						else {
							System_Collections_Generic_List<object>.AddWithResize(pSVar15,pWVar10, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar14 + 0x20) + 0xc0) + 0x70));
						}
						break;
					}
					if ((Wardraft_Match_MatchRoster_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						pSVar15 = Wardraft_Match_MatchRoster.readScratch;
						if (pSVar15 == null) goto LAB_02800044;
					}
					pIVar5 = System_Collections_Generic_List<object>.get_Item(pSVar15,iVar21,  Method_System_Collections_Generic_List<RosterEntry>_get_Item__);
					if (pIVar5 == null) goto LAB_02800044;
					iVar21 = iVar21 + 1;
				} while (*(int *)&pIVar5[1].klass != pWVar10.uid);
			}
			pSVar15 = this.entries;
			iVar20 = iVar20 + 1;
		} while (pSVar15 != null);
		LAB_02800044:
		ThrowNullReferenceException();
	}

	public static bool ReadList(ref NetReader r, List<RosterEntry> into)
	{
		uint uVar1;
		MethodInfo *pMVar2;
		bool bVar3;
		byte bVar4;
		byte bVar5;
		ushort uVar6;
		int iVar7;
		Wardraft_Match_RosterEntry_o *this;
		System_String_o *pSVar8;
		Wardraft_Match_RosterEntry_array *pWVar9;
		uint uVar10;
		undefined1 auVar11 [16];

		if (into == null) {
		LAB_02800360:
			ThrowNullReferenceException();
		}
		iVar7 = into._size;
		into._size = 0;
		into._version = into._version + 1;
		if (0 < iVar7) {
			System_Array.Clear(into._items,0,iVar7);
		}
		bVar4 = Wardraft_Network_Items_NetReader.Byte(r);
		if (bVar4 == 0) {
			bVar3 = false;
		}
		else {
			uVar10 = 0;
			bVar3 = true;
			do {
				auVar11 = func_0x02600c80(Wardraft_Match_RosterEntry_TypeInfo);
				this = auVar11._0_8_;
				Wardraft_Match_RosterEntry.ctor(this,auVar11._8_8_);
				iVar7 = Wardraft_Network_Items_NetReader.Int(r);
				if (this == null) goto LAB_02800360;
				this.uid = iVar7;
				iVar7 = Wardraft_Network_Items_NetReader.Int(r);
				this.actor = iVar7;
				uVar6 = Wardraft_Network_Items_NetReader.UShort(r);
				this.kills = (uint)uVar6;
				uVar6 = Wardraft_Network_Items_NetReader.UShort(r);
				this.deaths = (uint)uVar6;
				bVar5 = Wardraft_Network_Items_NetReader.Byte(r);
				this.ready = (bool)(bVar5 & 1);
				this.inMatch = (bool)(bVar5 >> 1 & 1);
				this.eliminated = (bool)(bVar5 >> 2 & 1);
				this.startedIn = (bool)(bVar5 >> 3 & 1);
				this.rejoinable = (bool)(bVar5 >> 4 & 1);
				bVar5 = Wardraft_Network_Items_NetReader.Byte(r);
				this.rejoinHp = (uint)bVar5;
				pSVar8 = Wardraft_Network_Items_NetReader.ShortString(r);
				this.name = pSVar8;
				func_0x026009b8();
				pMVar2 = Method_System_Collections_Generic_List<RosterEntry>_Add__;
				if (r.failed != false) break;
				pWVar9 = into._items;
				into._version = into._version + 1;
				if (pWVar9 == null) goto LAB_02800360;
				uVar1 = into._size;
				if (uVar1 < (uint)pWVar9.Length) {
					into._size = uVar1 + 1;
					pWVar9[(int)uVar1] = this;
					func_0x026009b8(pWVar9.m_Items + (int)uVar1,this);
				}
				else {
					System_Collections_Generic_List<object>.AddWithResize(into,this, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
				}
				uVar10 = uVar10 + 1;
				bVar3 = uVar10 < bVar4;
			} while (bVar4 != uVar10);
		}
		return (bool)(~bVar3 & 1);
	}

	public int MergeMax(List<RosterEntry> list)
	{
		uint uid;
		int iVar1;
		Il2CppObject *pIVar2;
		Wardraft_Match_RosterEntry_o *pWVar3;
		System_Collections_Generic_List_RosterEntry__o *extraout_x1;
		System_Collections_Generic_List_RosterEntry__o *method_00;
		System_Collections_Generic_List_RosterEntry__o *extraout_x1_00;
		MethodInfo *method_01;
		int iVar4;
		int index;

		method_00 = list;
		if (list == null) {
		LAB_02800468:
			ThrowNullReferenceException();
		}
		if (list._size < 1) {
			iVar4 = 0;
		}
		else {
			index = 0;
			iVar4 = 0;
			do {
				method_01 = Method_System_Collections_Generic_List<RosterEntry>_get_Item__;
				pIVar2 = System_Collections_Generic_List<object>.get_Item(list,index,  Method_System_Collections_Generic_List<RosterEntry>_get_Item__);
				if (pIVar2 == null) goto LAB_02800468;
				uid = *(uint *)&pIVar2[1].klass;
				method_00 = (ulong)uid;
				if ((0 < (int)uid) && (pWVar3 = Wardraft_Match_MatchRoster.ByUid(this,uid,method_01), method_00 = extraout_x1_00, pWVar3 != null)) {
					if (pWVar3.kills < *(int *)&pIVar2[2].klass) {
						iVar4 = iVar4 + 1;
						pWVar3.kills = *(int *)&pIVar2[2].klass;
					}
					iVar1 = *(int *)((long)&pIVar2[2].klass + 4);
					if (pWVar3.deaths < iVar1) {
						iVar4 = iVar4 + 1;
						pWVar3.deaths = iVar1;
					}
				}
				index = index + 1;
			} while (index < list._size);
		}
		if (0 < iVar4) {
			Wardraft_Match_MatchRoster.Changed(this,method_00);
		}
		return iVar4;
	}

	public int AddReport(int reporterUid, int roundStart, List<RosterEntry> list, float now, out string spoofDetail)
	{
		undefined4 uVar1;
		undefined4 uVar2;
		uint uVar3;
		uint uVar4;
		MethodInfo *pMVar5;
		bool bVar6;
		int iVar7;
		int iVar8;
		Il2CppObject *pIVar9;
		System_Collections_Generic_List_RosterEntry__o *__this_00;
		Wardraft_Match_RosterEntry_o *pWVar10;
		System_Object_array *args;
		long lVar11;
		System_String_o *pSVar12;
		undefined8 uVar13;
		MethodInfo *extraout_x1;
		undefined4 extraout_var;
		undefined4 extraout_var_00;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		Wardraft_Match_MatchRoster_Report_c *__this_01;
		MethodInfo *pMVar14;
		System_Collections_Generic_List_MatchRoster_Claim__o *pSVar15;
		Wardraft_Match_MatchRoster_Claim_array *pWVar16;
		int iVar17;
		int iVar18;
		int index;
		undefined1 auVar19 [16];
		Wardraft_Match_MatchRoster_Claim_o WVar20;
		ulong uStack_e0;
		int iStack_d8;
		int iStack_d4;
		int iStack_d0;
		int iStack_cc;
		System_Collections_Generic_Dictionary_Enumerator_TKey__TValue__o SStack_c8;
		System_Collections_Generic_Dictionary_Enumerator_TKey__TValue__o SStack_a0;
		Wardraft_Match_MatchRoster_Report_c *pWStack_78;

		SStack_a0._getEnumeratorRetType = 0;
		SStack_a0._36_4_ = 0;
		pWStack_78 = 0x0;
		SStack_a0._version = 0;
		SStack_a0._index = 0;
		SStack_a0._dictionary = 0x0;
		SStack_a0._current.value = 0x0;
		SStack_a0._current.key = 0x0;
		*spoofDetail = 0x0;
		func_0x026009b8(spoofDetail,0);
		if (reporterUid < 1) {
			return 0;
		}
		if (this.reportsStart != roundStart) {
			if (this.reports == null) goto LAB_028008a4;
			System_Collections_Generic_Dictionary<int,_object>.Clear(this.reports,  Method_System_Collections_Generic_Dictionary<int,_MatchRoster_Report>_Clear__);
			if (this.spoofFlagged == null) goto LAB_028008a4;
			System_Collections_Generic_HashSet<int>.Clear(this.spoofFlagged, Method_System_Collections_Generic_HashSet<int>_Clear__);
			this.reportsStart = roundStart;
		}
		if (this.reports != null) {
			__this_01 = &stack0xffffffffffffff88;
			pMVar14 = Method_System_Collections_Generic_Dictionary<int,_MatchRoster_Report>_TryGetValue__;
			bVar6 = System_Collections_Generic_Dictionary<int,_object>.TryGetValue(this.reports, reporterUid,(Il2CppObject **)__this_01,  Method_System_Collections_Generic_Dictionary<int,_MatchRoster_Report>_TryGetValue__);
			if (!bVar6) {
				auVar19 = func_0x02600c80(Wardraft_Match_MatchRoster_Report_TypeInfo);
				__this_01 = auVar19._0_8_;
				Wardraft_Match_MatchRoster_Report.ctor(__this_01,auVar19._8_8_);
				pWStack_78 = __this_01;
				if (this.reports == null) goto LAB_028008a4;
				pMVar14 = Method_System_Collections_Generic_Dictionary<int,_MatchRoster_Report>_set_Item__;
				System_Collections_Generic_Dictionary<int,_object>.set_Item(this.reports,reporterUid,__this_01,  Method_System_Collections_Generic_Dictionary<int,_MatchRoster_Report>_set_Item__);
			}
			if (pWStack_78 != null) {
				pSVar15 = (pWStack_78._1).namespaze;
				*(float *)&(pWStack_78._1).name = now;
				if (pSVar15 != null) {
					pSVar15._size = 0;
					pSVar15._version = pSVar15._version + 1;
					if (list != null) {
						if (0 < list._size) {
							iVar17 = 0;
							do {
								__this_01 =  Method_System_Collections_Generic_List<RosterEntry>_get_Item__;
								pIVar9 = System_Collections_Generic_List<object>.get_Item(list,iVar17,  Method_System_Collections_Generic_List<RosterEntry>_get_Item__);
								if (pIVar9 == null) goto LAB_028008a4;
								if (0 < *(int *)&pIVar9[1].klass) {
									if (pWStack_78 == null) goto LAB_028008a4;
									pSVar15 =  (pWStack_78._1).namespaze;
									pIVar9 = System_Collections_Generic_List<object>.get_Item(list,iVar17,  Method_System_Collections_Generic_List<RosterEntry>_get_Item__);
									if (pIVar9 == null) goto LAB_028008a4;
									uVar1 = *(undefined4 *)&pIVar9[1].klass;
									pIVar9 = System_Collections_Generic_List<object>.get_Item(list,iVar17,  Method_System_Collections_Generic_List<RosterEntry>_get_Item__);
									if (pIVar9 == null) goto LAB_028008a4;
									uVar2 = *(undefined4 *)&pIVar9[2].klass;
									pIVar9 = System_Collections_Generic_List<object>.get_Item(list,iVar17,  Method_System_Collections_Generic_List<RosterEntry>_get_Item__);
									pMVar5 = Method_System_Collections_Generic_List<MatchRoster_Claim>_Add__;
									if ((pIVar9 == null) || (pSVar15 == null)) goto LAB_028008a4;
									uVar3 = *(uint *)((long)&pIVar9[2].klass + 4);
									__this_01 = (ulong)uVar3;
									pWVar16 = pSVar15._items;
									pSVar15._version = pSVar15._version + 1;
									if (pWVar16 == null) goto LAB_028008a4;
									uVar4 = pSVar15._size;
									WVar20.kills = uVar2;
									WVar20.uid = uVar1;
									if (uVar4 < (uint)pWVar16.Length) {
										pSVar15._size = uVar4 + 1;
										pWVar16[(int)uVar4].uid = uVar1;
										pWVar16[(int)uVar4].kills = uVar2;
										pWVar16[(int)uVar4].deaths = uVar3;
									}
									else {
										pMVar14 = *(MethodInfo **)(*(long *)(*(long *)(pMVar5 + 0x20) + 0xc0) + 0x70);
										WVar20.deaths = uVar3;
										System_Collections_Generic_List<MatchRoster_Claim>.AddWithResize(pSVar15,WVar20,pMVar14);
									}
								}
								iVar17 = iVar17 + 1;
							} while (iVar17 < list._size);
						}
						__this_00 = this.entries;
						if (__this_00 != null) {
							iVar17 = 0;
							iVar18 = 0;
							do {
								if (__this_00._size <= iVar18) {
									pWVar10 = Wardraft_Match_MatchRoster.ByUid(this,reporterUid,__this_01);
									if (pWStack_78 != null) {
										iVar18 = 0;
										pMVar14 = extraout_x1;
										goto LAB_02800870;
									}
									break;
								}
								__this_01 =  Method_System_Collections_Generic_List<RosterEntry>_get_Item__;
								pIVar9 = System_Collections_Generic_List<object>.get_Item(__this_00,iVar18,  Method_System_Collections_Generic_List<RosterEntry>_get_Item__);
								if (pIVar9 == null) break;
								if (0 < *(int *)&pIVar9[1].klass) {
									iVar7 = Wardraft_Match_MatchRoster.SecondHighest(this,*(int *)&pIVar9[1].klass,true,now,pMVar14);
									__this_01 = 0x0;
									iVar8 = Wardraft_Match_MatchRoster.SecondHighest(this,*(int *)&pIVar9[1].klass,false,now,pMVar14);
									if (*(int *)&pIVar9[2].klass < iVar7) {
										iVar17 = iVar17 + 1;
										*(int *)&pIVar9[2].klass = iVar7;
									}
									if (*(int *)((long)&pIVar9[2].klass + 4) < iVar8) {
										iVar17 = iVar17 + 1;
										*(int *)((long)&pIVar9[2].klass + 4) = iVar8;
									}
								}
								__this_00 = this.entries;
								iVar18 = iVar18 + 1;
							} while (__this_00 != null);
						}
					}
				}
			}
		}
		LAB_028008a4:
		ThrowNullReferenceException();
		LAB_02800870:
		pSVar15 = (pWStack_78._1).namespaze;
		if (pSVar15 == null) goto LAB_028008a4;
		if (pSVar15._size <= iVar18) {
			iVar18 = -1;
			if (pWVar10 == null) goto LAB_02800c14;
		LAB_028008e0:
			if (iVar18 < pWVar10.kills + 10) goto LAB_02800c14;
			if (this.spoofFlagged != null) {
				bVar6 = System_Collections_Generic_HashSet<int>.Contains(this.spoofFlagged,reporterUid,  Method_System_Collections_Generic_HashSet<int>_Contains__);
				pMVar14 = extraout_x1_00;
				if (bVar6) goto LAB_02800c14;
				if (this.reports != null) {
					System_Collections_Generic_Dictionary<int,_object>.GetEnumerator(&SStack_c8, this.reports,  Method_System_Collections_Generic_Dictionary<int,_MatchRoster_Report>_GetEnumerator__);
					SStack_a0._dictionary =  CONCAT44(SStack_c8._dictionary._4_4_,(int)SStack_c8._dictionary);
					uStack_e0 = 0xffffffff;
					iVar7 = 0;
					SStack_a0._version = SStack_c8._version;
					SStack_a0._index = SStack_c8._index;
					SStack_a0._current.value = SStack_c8._current.value;
					SStack_a0._current.key = SStack_c8._current.key;
					SStack_a0._getEnumeratorRetType = SStack_c8._getEnumeratorRetType;
					SStack_a0._36_4_ = SStack_c8._36_4_;
					goto LAB_02800958;
				}
			}
			goto LAB_028008a4;
		}
		WVar20 = System_Collections_Generic_List<MatchRoster_Claim>.get_Item(pSVar15,iVar18,  Method_System_Collections_Generic_List<MatchRoster_Claim>_get_Item__);
		pMVar14 = CONCAT44(extraout_var,WVar20.deaths);
		if (WVar20.uid == reporterUid) {
			if ((pWStack_78 != null) && (pSVar15 = (pWStack_78._1).namespaze, pSVar15 != null)) {
				WVar20 = System_Collections_Generic_List<MatchRoster_Claim>.get_Item(pSVar15,iVar18,  Method_System_Collections_Generic_List<MatchRoster_Claim>_get_Item__);
				pMVar14 = CONCAT44(extraout_var_00,WVar20.deaths);
				iVar18 = WVar20.kills;
				if (pWVar10 != null) goto LAB_028008e0;
				goto LAB_02800c14;
			}
			goto LAB_028008a4;
		}
		iVar18 = iVar18 + 1;
		if (pWStack_78 == null) goto LAB_028008a4;
		goto LAB_02800870;
		LAB_02800958:
		bVar6 = System_Collections_Generic_Dictionary_Enumerator<int,_object>.MoveNext(&SStack_a0,  Method_System_Collections_Generic_Dictionary_Enumerator<int,_MatchRoster_Report>_MoveNext__);
		pIVar9 = SStack_a0._current.value;
		iVar8 = (int)uStack_e0;
		if (bVar6) {
			if ((int)SStack_a0._current.key != reporterUid) {
				if (now - *(float *)&SStack_a0._current.value[1].klass <= 6.0) {
					pSVar15 = SStack_a0._current.value[1].monitor;
					if (pSVar15 == null) {
		LAB_02800c4c:
						ThrowNullReferenceException();
					}
					index = 0;
					while (index < pSVar15._size) {
						WVar20 = System_Collections_Generic_List<MatchRoster_Claim>.get_Item(pSVar15,index,  Method_System_Collections_Generic_List<MatchRoster_Claim>_get_Item__);
						if (WVar20.uid == reporterUid) {
							iVar7 = iVar7 + 1;
							if (pIVar9[1].monitor == null) {
								ThrowNullReferenceException(0,WVar20.deaths);
							}
							WVar20 = System_Collections_Generic_List<MatchRoster_Claim>.get_Item(pIVar9[1].monitor,index,  Method_System_Collections_Generic_List<MatchRoster_Claim>_get_Item__);
							if (iVar8 < WVar20.kills) {
								if (pIVar9[1].monitor == null)
								{
									ThrowNullReferenceException(0,WVar20.deaths);
								}
								WVar20 = System_Collections_Generic_List<MatchRoster_Claim>.get_Item(pIVar9[1].monitor,index,  Method_System_Collections_Generic_List<MatchRoster_Claim>_get_Item__);
								uStack_e0 = WVar20._0_8_ >> 0x20;
							}
							break;
						}
						pSVar15 = pIVar9[1].monitor;
						index = index + 1;
						if (pSVar15 == null) goto LAB_02800c4c;
					}
				}
			}
			goto LAB_02800958;
		}
		System_Collections_Generic_Dictionary_Enumerator<int,_object>.Dispose(&SStack_a0,  Method_System_Collections_Generic_Dictionary_Enumerator<int,_MatchRoster_Report>_Dispose__);
		pMVar14 = extraout_x1_01;
		if ((iVar18 + -2 <= iVar8) || (iVar7 < 2)) {
		LAB_02800c14:
			if (0 < iVar17) {
				Wardraft_Match_MatchRoster.Changed(this,pMVar14);
			}
			return iVar17;
		}
		if (this.spoofFlagged != null) {
			System_Collections_Generic_HashSet<int>.Add(this.spoofFlagged,reporterUid, Method_System_Collections_Generic_HashSet<int>_Add__);
			args = func_0x02600adc(object___TypeInfo,5);
			SStack_c8._dictionary._0_4_ = reporterUid;
			pIVar9 = func_0x02600b74(int_TypeInfo,&SStack_c8);
			if (args != null) {
				if ((pIVar9 != null) && (lVar11 = func_0x02600b70(pIVar9,(((args.obj).klass)._1).element_class), lVar11 == 0)) {
		LAB_02800c5c:
					uVar13 = func_0x02600cac();
					FUN_02600b5c(uVar13,0);
				}
				if ((int)args.Length != 0) {
					args[0] = pIVar9;
					func_0x026009b8(args.m_Items,pIVar9);
					iStack_cc = iVar18;
					pIVar9 = func_0x02600b74(int_TypeInfo,&iStack_cc);
					if ((pIVar9 != null) && (lVar11 = func_0x02600b70(pIVar9,(((args.obj).klass)._1).element_class), lVar11 == 0)) goto LAB_02800c5c;
					if (1 < (uint)args.Length) {
						args[1] = pIVar9;
						func_0x026009b8(args.m_Items + 1,pIVar9);
						iStack_d0 = pWVar10.kills;
						pIVar9 = func_0x02600b74(int_TypeInfo,&iStack_d0);
						if ((pIVar9 != null) && (lVar11 = func_0x02600b70(pIVar9,(((args.obj).klass)._1).element_class), lVar11 == 0)) goto LAB_02800c5c;
						if (2 < (uint)args.Length) {
							args[2] = pIVar9;
							func_0x026009b8(args.m_Items + 2,pIVar9);
							iStack_d4 = iVar7;
							pIVar9 = func_0x02600b74(int_TypeInfo,&iStack_d4);
							if ((pIVar9 != null) && (lVar11 = func_0x02600b70(pIVar9,(((args.obj).klass)._1).element_class), lVar11 == 0)) goto LAB_02800c5c;
							if (3 < (uint)args.Length) {
								args[3] = pIVar9;
								func_0x026009b8(args.m_Items + 3,pIVar9);
								iStack_d8 = iVar8;
								pIVar9 = func_0x02600b74(int_TypeInfo,&iStack_d8);
								if ((pIVar9 != null) && (lVar11 = func_0x02600b70(pIVar9,(((args.obj).klass)._1).element_class), lVar11 == 0)) goto LAB_02800c5c;
								if (4 < (uint)args.Length) {
									args[4] = pIVar9;
									func_0x026009b8(args.m_Items + 4,pIVar9);
									pSVar12 = System_String.Format("uid {0} claims {1} kills for itself; authority has {2}, best of {3} other reports {4}",args);
									*spoofDetail = pSVar12;
									func_0x026009b8(spoofDetail,pSVar12);
									pMVar14 = extraout_x1_02;
									goto LAB_02800c14;
								}
							}
						}
					}
				}
				ThrowIndexOutOfRangeException();
			}
		}
		goto LAB_028008a4;
	}

	private int SecondHighest(int uid, bool kills, float now)
	{
		uint uVar1;
		MethodInfo *pMVar2;
		Il2CppObject *pIVar3;
		bool bVar4;
		int iVar5;
		System_Collections_Generic_List_int__o *pSVar6;
		System_Collections_Generic_List_MatchRoster_Claim__o *pSVar7;
		System_Int32_array *pSVar8;
		Wardraft_Match_MatchRoster_Claim_o WVar9;
		Wardraft_Match_MatchRoster_Claim_o WVar10;
		System_Collections_Generic_Dictionary_Enumerator_TKey__TValue__o SStack_c8;
		System_Collections_Generic_Dictionary_Enumerator_TKey__TValue__o SStack_a0;

		SStack_a0._getEnumeratorRetType = 0;
		SStack_a0._36_4_ = 0;
		SStack_a0._version = 0;
		SStack_a0._index = 0;
		SStack_a0._dictionary = 0x0;
		SStack_a0._current.value = 0x0;
		SStack_a0._current.key = 0x0;
		pSVar6 = this.claimScratch;
		if (pSVar6 != null) {
			pSVar6._size = 0;
			pSVar6._version = pSVar6._version + 1;
			if (this.reports != null)
			{
				System_Collections_Generic_Dictionary<int,_object>.GetEnumerator(&SStack_c8,this.reports,  Method_System_Collections_Generic_Dictionary<int,_MatchRoster_Report>_GetEnumerator__);
				SStack_a0._version = SStack_c8._version;
				SStack_a0._index = SStack_c8._index;
				SStack_a0._dictionary = SStack_c8._dictionary;
				SStack_a0._current.value = SStack_c8._current.value;
				SStack_a0._current.key = SStack_c8._current.key;
				SStack_a0._getEnumeratorRetType = SStack_c8._getEnumeratorRetType;
				SStack_a0._36_4_ = SStack_c8._36_4_;
		LAB_02800ed0:
				bVar4 = System_Collections_Generic_Dictionary_Enumerator<int,_object>.MoveNext(&SStack_a0,  Method_System_Collections_Generic_Dictionary_Enumerator<int,_MatchRoster_Report>_MoveNext__);
				pIVar3 = SStack_a0._current.value;
				if (bVar4) {
					if (now - *(float *)&SStack_a0._current.value[1].klass <= 30.0) {
						pSVar7 = SStack_a0._current.value[1].monitor;
						if (pSVar7 == null) {
		LAB_02801044:
							ThrowNullReferenceException();
						}
						iVar5 = 0;
						while (iVar5 < pSVar7._size) {
							WVar9 = System_Collections_Generic_List<MatchRoster_Claim>.get_Item(pSVar7,iVar5,  Method_System_Collections_Generic_List<MatchRoster_Claim>_get_Item__);
							if (WVar9.uid == uid) {
								pSVar6 = this.claimScratch;
								pSVar7 = pIVar3[1].monitor;
								if (kills) {
									if (pSVar7 == null) {
										ThrowNullReferenceException(0,WVar9.deaths);
									}
									WVar10 = System_Collections_Generic_List<MatchRoster_Claim>.get_Item(pSVar7,iVar5,  Method_System_Collections_Generic_List<MatchRoster_Claim>_get_Item__);
									WVar9.deaths = WVar10.kills;
									WVar9.uid = (int)WVar10._0_8_;
									WVar9.kills = (int)((ulong)WVar10._0_8_ >> 0x20);
								}
								else {
									if (pSVar7 == null) {
										ThrowNullReferenceException(0,WVar9.deaths);
									}
									WVar9 = System_Collections_Generic_List<MatchRoster_Claim>.get_Item(pSVar7,iVar5,  Method_System_Collections_Generic_List<MatchRoster_Claim>_get_Item__);
								}
								pMVar2 = Method_System_Collections_Generic_List<int>_Add__;
								if (pSVar6 == null) {
									ThrowNullReferenceException(WVar9._0_8_);
								}
								pSVar8 = pSVar6._items;
								pSVar6._version = pSVar6._version + 1;
								if (pSVar8 == null) {
									ThrowNullReferenceException(WVar9._0_8_);
								}
								uVar1 = pSVar6._size;
								if (uVar1 < (uint)pSVar8.Length) {
									pSVar6._size = uVar1 + 1;
									pSVar8[(int)uVar1] = WVar9.deaths;
								}
								else {
									System_Collections_Generic_List<int>.AddWithResize(pSVar6,WVar9.deaths, *(MethodInfo_34F3304 **) (*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
								}
								break;
							}
							pSVar7 = pIVar3[1].monitor;
							iVar5 = iVar5 + 1;
							if (pSVar7 == null) goto LAB_02801044;
						}
					}
					goto LAB_02800ed0;
				}
				System_Collections_Generic_Dictionary_Enumerator<int,_object>.Dispose(&SStack_a0,  Method_System_Collections_Generic_Dictionary_Enumerator<int,_MatchRoster_Report>_Dispose__);
				pSVar6 = this.claimScratch;
				if (pSVar6 != null) {
					if (pSVar6._size < 2) {
						iVar5 = -1;
					}
					else {
						System_Collections_Generic_List<int>.Sort(pSVar6,Method_System_Collections_Generic_List<int>_Sort__);
						pSVar6 = this.claimScratch;
						if (pSVar6 == null) goto LAB_0280105c;
						iVar5 = System_Collections_Generic_List<int>.get_Item(pSVar6,pSVar6._size + -2,  Method_System_Collections_Generic_List<int>_get_Item__);
					}
					return iVar5;
				}
			}
		}
		LAB_0280105c:
		ThrowNullReferenceException();
	}

	public void .ctor()
	{
		System_Collections_Generic_List_RosterEntry__o *pSVar1;
		System_Collections_Generic_Dictionary_int__MatchRoster_Report__o *__this_00;
		System_Collections_Generic_List_int__o *__this_01;
		System_Collections_Generic_HashSet_int__o *__this_02;
		MethodInfo *extraout_x1;

		pSVar1 =  func_0x02600c80(System_Collections_Generic_List<RosterEntry>_TypeInfo,method);
		System_Collections_Generic_List<object>.ctor(pSVar1, Method_System_Collections_Generic_List<RosterEntry>__ctor__);
		this.entries = pSVar1;
		func_0x026009b8(&this.entries,pSVar1);
		pSVar1 =  func_0x02600c80(System_Collections_Generic_List<RosterEntry>_TypeInfo);
		System_Collections_Generic_List<object>.ctor(pSVar1, Method_System_Collections_Generic_List<RosterEntry>__ctor__);
		this.ranked = pSVar1;
		func_0x026009b8(&this.ranked,pSVar1);
		this.rankDirty = true;
		this.lastPresence = -0x80000000;
		__this_00 =  func_0x02600c80(System_Collections_Generic_Dictionary<int,_MatchRoster_Report>_TypeInfo);
		System_Collections_Generic_Dictionary<int,_object>.ctor(__this_00,  Method_System_Collections_Generic_Dictionary<int,_MatchRoster_Report>__ctor__);
		this.reports = __this_00;
		func_0x026009b8(&this.reports,__this_00);
		__this_01 =  func_0x02600c80(System_Collections_Generic_List<int>_TypeInfo);
		System_Collections_Generic_List<int>.ctor(__this_01,0x10, Method_System_Collections_Generic_List<int>__ctor__);
		this.claimScratch = __this_01;
		func_0x026009b8(&this.claimScratch,__this_01);
		__this_02 =  func_0x02600c80(System_Collections_Generic_HashSet<int>_TypeInfo);
		System_Collections_Generic_HashSet<int>.ctor(__this_02,Method_System_Collections_Generic_HashSet<int>__ctor__);
		this.spoofFlagged = __this_02;
		func_0x026009b8(&this.spoofFlagged,__this_02);
		return;
	}

	private static void .cctor()
	{
		System_Collections_Generic_List_RosterEntry__o *this;
		System_Collections_Generic_List_RosterEntry__o **ppSVar1;
		Wardraft_Match_MatchRoster_StaticFields *pWVar2;

		this =  func_0x02600c80(System_Collections_Generic_List<RosterEntry>_TypeInfo);
		System_Collections_Generic_List<object>.ctor(this, Method_System_Collections_Generic_List<RosterEntry>__ctor__);
		ppSVar1 = &Wardraft_Match_MatchRoster.readScratch;
		*ppSVar1 = this;
		func_0x026009b8(ppSVar1,this);
		pWVar2 = Wardraft_Match_MatchRoster_TypeInfo.static_fields;
		pWVar2.MergeScores = true;
		pWVar2.lastKeptLog = -100.0;
		return;
	}
}

