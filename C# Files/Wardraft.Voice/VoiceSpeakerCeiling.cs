// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Voice
[DisallowMultipleComponent]
public sealed class VoiceSpeakerCeiling : MonoBehaviour // TypeDefIndex: 186
{
	// Fields
	public static int Clamped; // 0x0
	public static int NonFinite; // 0x4

	// Methods

	private void OnAudioFilterRead(float[] data, int channels)
	{
		int iVar1;
		uint uVar2;
		ulong uVar3;
		ulong uVar4;
		float fVar5;

		if (data == null) {
			ThrowNullReferenceException(this);
		}
		if (0 < (int)data.Length) {
			uVar4 = 0;
			uVar3 = data.Length & 0xffffffff;
			do {
				fVar5 = data[uVar4];
				if (fVar5 <= 1.0) {
					if (fVar5 < -1.0) {
						data[uVar4] = -1.0;
						goto LAB_029c1f64;
					}
					if (0x7f800000 < (uint)ABS(fVar5)) {
						data[uVar4] = 0.0;
						iVar1 = Wardraft_Voice_VoiceSpeakerCeiling.NonFinite;
						func_0x02600a90();
						func_0x02600a90();
						Wardraft_Voice_VoiceSpeakerCeiling.NonFinite = iVar1 + 1;
					}
				}
				else {
					data[uVar4] = 1.0;
		LAB_029c1f64:
					iVar1 = Wardraft_Voice_VoiceSpeakerCeiling.Clamped;
					func_0x02600a90();
					func_0x02600a90();
					Wardraft_Voice_VoiceSpeakerCeiling.Clamped = iVar1 + 1;
				}
				uVar2 = (uint)data.Length;
				uVar3 = (ulong)uVar2;
				uVar4 = uVar4 + 1;
			} while ((long)uVar4 < (long)(int)uVar2);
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

