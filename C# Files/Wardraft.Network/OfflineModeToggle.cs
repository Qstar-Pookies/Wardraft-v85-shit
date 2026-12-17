// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Network
[DefaultExecutionOrder(-1000)]
public class OfflineModeToggle : MonoBehaviour // TypeDefIndex: 449
{
	// Fields
	[Tooltip("On = play offline (no server). Off = connect to Photon like normal. Untick before saving: while ticked, the editor can't join Quest players.")]
	public bool playOffline; // 0x20
	public const string Warning = "######## [OfflineModeToggle] OFFLINE MODE IS ON ########\nYou are NOT connected to Photon. Quest players can\'t see you and you can\'t see them.\nUntick \'Play Offline\' on the OfflineModeToggle (on the PhotonVRManager object) to play online.";

	// Methods

	private void Awake()
	{
		this.playOffline = false;
		return;
	}

	private void Update()
	{
		bool bVar1;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		Wardraft_Network_FusionSession_o *pWVar2;
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder_o *__this_00;
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder_o SStack_b8;
		Wardraft_Network_FusionSession__StartSession_d__191_o WStack_a0;

		if (this.playOffline != false) {
			if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Network_FusionSession_TypeInfo,method);
				method = extraout_x1_00;
			}
			if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Network_FusionSession_TypeInfo,method);
				method = extraout_x1_02;
			}
			pWVar2 = Wardraft_Network_FusionSession._Main_k__BackingField;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
			}
			bVar1 = UnityEngine_Object.op_Equality(pWVar2,null);
			if (!bVar1) {
				UnityEngine_Behaviour.set_enabled(this,false);
				if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar2 = Wardraft_Network_FusionSession._Main_k__BackingField;
				if (pWVar2 != null) {
					bVar1 = Wardraft_Network_FusionSession.get_InAnySession(pWVar2);
					if (bVar1) {
						return;
					}
					if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					UnityEngine_Debug.LogWarning("[OfflineModeToggle] Playing in Fusion SINGLE PLAYER (offline) mode (nobody can join you).",this);
					if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pWVar2 = Wardraft_Network_FusionSession._Main_k__BackingField;
					if (pWVar2 != null) {
						WStack_a0.rejoinSession = 0x0;
						WStack_a0.privateRoom = 0x0;
						WStack_a0.__u__1.m_task = 0x0;
						WStack_a0.mayCreate = false;
						WStack_a0._65_3_ = 0;
						WStack_a0._change_5__2 = 0;
						WStack_a0.__t__builder.m_builder.m_task = 0x0;
						WStack_a0.__t__builder.m_builder.m_coreState.m_defaultContextAction = 0x0;
						WStack_a0.mode = 0;
						WStack_a0._44_4_ = 0;
						WStack_a0.__4__this = 0x0;
						WStack_a0.__t__builder.m_builder.m_coreState.m_stateMachine = 0x0;
						WStack_a0.__1__state = 0;
						WStack_a0._4_4_ = 0;
						if ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						System_Runtime_CompilerServices_AsyncTaskMethodBuilder.Create(&SStack_b8);
						__this_00 =  ((ulong)&WStack_a0 | 8);
						WStack_a0.__t__builder.m_builder.m_coreState.m_defaultContextAction = SStack_b8.m_builder.m_coreState.m_defaultContextAction;
						WStack_a0.__t__builder.m_builder.m_coreState.m_stateMachine = SStack_b8.m_builder.m_coreState.m_stateMachine;
						WStack_a0.__t__builder.m_builder.m_task = SStack_b8.m_builder.m_task;
						func_0x026009b8(__this_00,0);
						WStack_a0.__4__this = pWVar2;
						func_0x026009b8(&WStack_a0.__4__this,pWVar2);
						WStack_a0.mode = 1;
						WStack_a0.privateRoom = 0x0;
						func_0x026009b8(&WStack_a0.privateRoom,0);
						WStack_a0.rejoinSession = 0x0;
						func_0x026009b8(&WStack_a0.rejoinSession,0);
						WStack_a0.mayCreate = true;
						WStack_a0.__1__state = -1;
						System_Runtime_CompilerServices_AsyncTaskMethodBuilder.Start<FusionSession_<StartSession>d__191>(__this_00,&WStack_a0,  Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder_Start<FusionSession_<StartSession>d__191>__);
						System_Runtime_CompilerServices_AsyncTaskMethodBuilder.get_Task(__this_00);
						return;
					}
				}
				ThrowNullReferenceException();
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

