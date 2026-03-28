// Extracted from Monolith
public class CMainReportSubScreen : CMainSubScreen
{
	public UIButton reportButtonSend;

	public UIButton reportButtonPrivacy;

	public UILabel reportFrom;

	public UILabel reportSubject;

	public UILabelAutotranslate reportSubjectAuto;

	public UILabel reportBody;

	public UIInput inputFrom;

	public UIInput inputBody;

	public UIToggle reportSystem;

	public UIToggle reportNewsletter;

	public UIDropdownPopupList reportCatagoryList;

	public string[] catagories;

	public float submitCooldown;

	public string defaultEmail;

	public string defaultCatagoryTag;

	public string defaultDescriptionTag;

	public CConfirmOverlay mpConfirm;

	private bool mbEmailChanged;

	private bool mbCatagoryChanged;

	private bool mbDescriptionChanged;

	private bool mbSendCooldown;

	private bool mbSystem;

	private bool mbNewsletter;

	public override void Initialise()
	{
		base.Initialise();
		EventDelegate.Add(reportButtonSend.onClick, SendPOST);
		EventDelegate.Set(reportButtonPrivacy.onClick, Privacy);
		EventDelegate.Set(reportSystem.onChange, ReportSystem);
		EventDelegate.Set(reportNewsletter.onChange, Newsletter);
		EventDelegate.Set(inputBody.onSubmit, NewLine);
		reportFrom.onChange = ChangeEmail;
		reportSubject.onChange = ChangeCatagory;
		reportBody.onChange = ChangeDescription;
		mbSystem = false;
		mbNewsletter = false;
		reportCatagoryList.AddListElements(null, new List<string>(catagories));
		SetDefaults();
	}

	public override void SetActive(bool b)
	{
		base.SetActive(b);
		if (b)
		{
			mpConfirm = CUIManager.instance.redConfirmOverlay;
		}
		else
		{
			StopAllCoroutines();
		}
	}

	public void SendPOST()
	{
		reportButtonSend.isEnabled = false;
		WWWForm wWWForm = new WWWForm();
		string url = "https://www.ndemiccreations.com/gamesupport.php";
		wWWForm.AddField("email", reportFrom.text);
		wWWForm.AddField("news", (mbNewsletter ? 1 : 0).ToString());
		wWWForm.AddField("cat", reportSubject.text);
		wWWForm.AddField("desc", reportBody.text);
		if (mbSystem)
		{
			string value = "PC OS - " + SystemInfo.operatingSystem.ToString() + "  \nPC CPU - " + SystemInfo.processorType.ToString() + "  \nPC memory - " + SystemInfo.systemMemorySize + "  \ngraphics device - " + SystemInfo.graphicsDeviceName.ToString() + "  \ngraphics texture - " + SystemInfo.maxTextureSize + "  \ngraphics shader - " + SystemInfo.graphicsShaderLevel + "  \ngraphics memory - " + SystemInfo.graphicsMemorySize;
			wWWForm.AddField("sysinfo", value);
		}
		StartCoroutine(POSTCo(url, wWWForm));
	}

	private IEnumerator POSTCo(string url, WWWForm form)
	{
		WWW www = new WWW(url, form);
		yield return www;
		if (www.text != null)
		{
			if (www.text.CompareTo("ok") != 0)
			{
				SendFail();
				yield break;
			}
			inputBody.value = string.Empty;
			inputBody.isSelected = false;
			StartCoroutine(Cooldown());
		}
	}

	public void SetDefaults()
	{
		reportFrom.text = defaultEmail;
		reportSubjectAuto.SetInitialText(defaultCatagoryTag);
		reportBody.text = CLocalisationManager.GetText(defaultDescriptionTag);
		reportButtonSend.isEnabled = false;
		mbEmailChanged = false;
		mbCatagoryChanged = false;
		mbDescriptionChanged = false;
	}

	private void Privacy()
	{
		CUIManager.instance.SaveBreadcrumbCurrent();
		CUIManager.instance.SetSubScreen(gameScreen.GetSubScreen("Menu_Sub_Privacy"));
	}

	private void ReportSystem()
	{
		mbSystem = !mbSystem;
	}

	private void Newsletter()
	{
		mbNewsletter = !mbNewsletter;
	}

	private void ChangeEmail()
	{
		mbEmailChanged = IsValidEmail(inputFrom.value);
		CheckSend();
	}

	private void ChangeCatagory()
	{
		mbCatagoryChanged = true;
		CheckSend();
	}

	private void ChangeDescription()
	{
		mbDescriptionChanged = inputBody.value.Length > 0;
		CheckSend();
	}

	private void NewLine()
	{
		inputBody.value += Environment.NewLine;
		StartCoroutine(InputFocus(inputBody));
	}

	private IEnumerator InputFocus(UIInput input)
	{
		yield return new WaitForEndOfFrame();
		UIInput.current = input;
		UICamera.selectedObject = input.gameObject;
	}

	private static bool IsValidEmail(string email)
	{
		return Regex.IsMatch(email, "\\A[a-z0-9]+([-._][a-z0-9]+)*@([a-z0-9]+(-[a-z0-9]+)*\\.)+[a-z]{2,4}\\z") && Regex.IsMatch(email, "^(?=.{1,64}@.{4,64}$)(?=.{6,100}$).*");
	}

	private void CheckSend()
	{
		reportButtonSend.isEnabled = mbEmailChanged && mbCatagoryChanged && mbDescriptionChanged && !mbSendCooldown;
	}

	private IEnumerator Cooldown()
	{
		mpConfirm.ShowLocalised("FE_Bug_Report_Title", "FE_Bug_Report_Text", null, "OK");
		mbSendCooldown = true;
		reportButtonSend.isEnabled = false;
		yield return new WaitForSeconds(submitCooldown);
		mbSendCooldown = false;
		reportButtonSend.isEnabled = true;
		CheckSend();
	}

	private void SendFail()
	{
		reportButtonSend.isEnabled = true;
		mpConfirm.ShowLocalised("FE_Bug_Send_Error_Title", "FE_Bug_Send_Error_Text", null, "OK");
	}
}
