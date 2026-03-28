// Extracted from Monolith
public class ChatMessageItem : MonoBehaviour
{
	public RuntimeAnimatorController controllerWithBG;

	public RuntimeAnimatorController controllerWithoutBG;

	public Animator animator;

	public float secondsUntilFadeout = 10f;

	public float fadeoutLength = 2f;

	public Color32 myColor;

	public Color32 oppColor;

	public Color32 systemColor;

	public Animator anim;

	public UILabel chatMessageLbl;

	private Coroutine fadeOutCoroutine;

	public void Populate(ChatEntry chatEntry, bool isFadeout, bool isBG)
	{
		animator.runtimeAnimatorController = ((!isBG) ? controllerWithoutBG : controllerWithBG);
		if (chatEntry.player != null)
		{
			Color32 color = ((CGameManager.localPlayerInfo != chatEntry.player) ? oppColor : myColor);
			string text = color.r.ToString("X2") + color.g.ToString("X2") + color.b.ToString("X2");
			chatMessageLbl.text = "[" + text + "]" + chatEntry.player.name + "[-]: " + chatEntry.message;
		}
		else
		{
			string text2 = systemColor.r.ToString("X2") + systemColor.g.ToString("X2") + systemColor.b.ToString("X2");
			chatMessageLbl.text = "[" + text2 + "]" + chatEntry.message + "[-]";
		}
		if (isFadeout)
		{
			float num = secondsUntilFadeout - (Time.time - chatEntry.createdAt);
			if (num > 0f)
			{
				SetTimeout(num);
			}
			else if (0f - num < fadeoutLength)
			{
				float normalizedTime = (0f - num) / fadeoutLength;
				anim.Play("Chat_Message_Show_Fade", 0, normalizedTime);
			}
			else
			{
				base.gameObject.SetActive(value: false);
			}
		}
	}

	public void SetTimeout(float time)
	{
		fadeOutCoroutine = Main.instance.StartCoroutine(FadeOutCo(time));
	}

	private IEnumerator FadeOutCo(float time)
	{
		yield return new WaitForSeconds(time);
		if (anim != null)
		{
			anim.SetTrigger("Chat_Message_Fade");
		}
	}

	public void Clear()
	{
		if (fadeOutCoroutine != null)
		{
			Main.instance.StopCoroutine(fadeOutCoroutine);
		}
	}
}
[ExecuteInEditMode]
