using System;
using System.Collections.Generic;
using UnityEngine;

namespace AdvancedInputFieldPlugin.Samples
{
	/// <summary>Example View class that underlines invalid words</summary>
	public class SpellCheckerView: MonoBehaviour
	{
		[SerializeField]
		private AdvancedInputField inputField;

		public AdvancedInputField InputField { get { return inputField; } }

		public void UpdateUnderlinedWords(List<TextRange> invalidRanges)
		{
			TextRenderer textRenderer = InputField.TextRenderer;
			if(textRenderer != null)
			{
				TMProTextUnderlineRenderer underlineRenderer = textRenderer.GetComponentInChildren<TMProTextUnderlineRenderer>();
				underlineRenderer.UpdateTextRanges(invalidRanges);
			}
		}

		public void UpdateSuggestions(List<string> suggestions)
		{
#if UNITY_ANDROID || UNITY_IOS || UNITY_WSA
			List<ActionBarAction> replaceActions = new List<ActionBarAction>();
			int length = suggestions.Count;
			for(int i = 0; i < length; i++)
			{
				replaceActions.Add(new ActionBarAction(ActionBarActionType.REPLACE, suggestions[i]));
			}
			inputField.ActionBar.UpdateReplaceActions(replaceActions);
#endif
		}

		public void AddGoogleSearchAction(Action<ActionBarAction> clickListener)
		{
#if UNITY_ANDROID || UNITY_IOS || UNITY_WSA
			List<ActionBarAction> customActions = new List<ActionBarAction>();
			customActions.Add(new ActionBarAction(ActionBarActionType.CUSTOM, "Google", clickListener));
			inputField.ActionBar.UpdateCustomActions(customActions);
#endif
		}

		public void ClearCustomActions()
		{
#if UNITY_ANDROID || UNITY_IOS || UNITY_WSA
			inputField.ActionBar.UpdateCustomActions(new List<ActionBarAction>()); //Just provide it an empty list
#endif
		}
	}
}
