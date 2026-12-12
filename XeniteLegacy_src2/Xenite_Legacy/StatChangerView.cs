using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using paWaV1S4wtmMraWlK52;

namespace Xenite_Legacy;

public class StatChangerView : UserControl, IComponentConnector
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CSendStat_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<string> _003C_003Et__builder;

		public string accountId;

		public int value;

		public string stat;

		private HttpClient _003Cclient_003E5__2;

		private TaskAwaiter<HttpResponseMessage> _003C_003Eu__1;

		internal static object COXjosJW7yOQQmOqMYK;

		[MethodImpl(MethodImplOptions.NoInlining)]
		private void MoveNext()
		{
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		static _003CSendStat_003Ed__6()
		{
			zOBjNXSawZepQHpS3Rb.tBZynn57VJ();
			zOBjNXSawZepQHpS3Rb.PdDS6K7nC5();
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		internal static bool QkDiFgJ873e8kqAPryM()
		{
			return true;
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		internal static object HNFmmPJ6GOCo7mAtGE3()
		{
			return null;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CSubmitButton_Click_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncVoidMethodBuilder _003C_003Et__builder;

		public StatChangerView _003C_003E4__this;

		private TaskAwaiter<string?> _003C_003Eu__1;

		internal static object tSDrHSJ0QiBn4EZSUew;

		[MethodImpl(MethodImplOptions.NoInlining)]
		private void MoveNext()
		{
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		static _003CSubmitButton_Click_003Ed__5()
		{
			zOBjNXSawZepQHpS3Rb.tBZynn57VJ();
			zOBjNXSawZepQHpS3Rb.PdDS6K7nC5();
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		internal static bool hua739J9et4tgPhBSk1()
		{
			return true;
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		internal static object GEH2U8J1wJSmpqIrQpq()
		{
			return null;
		}
	}

	[CompilerGenerated]
	private static string? a6VDCFp1OO;

	internal ComboBox StatTypeCombo;

	internal TextBox ValueInput;

	internal TextBlock StatusText;

	private bool CF4DfOfnHZ;

	internal static StatChangerView O9kZ8OJAhoCPkAxphk7;

	public static string? AccountId
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		get
		{
			return null;
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		set
		{
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public StatChangerView()
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[AsyncStateMachine(typeof(_003CSubmitButton_Click_003Ed__5))]
	private void oVXDSNcDfs(object P_0, RoutedEventArgs P_1)
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[AsyncStateMachine(typeof(_003CSendStat_003Ed__6))]
	private static Task<string?> fQPDymA8Nx(object P_0, int P_1, object P_2)
	{
		return null;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[GeneratedCode("PresentationBuildTasks", "9.0.17.0")]
	[DebuggerNonUserCode]
	public void InitializeComponent()
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[EditorBrowsable(EditorBrowsableState.Never)]
	[GeneratedCode("PresentationBuildTasks", "9.0.17.0")]
	[DebuggerNonUserCode]
	void IComponentConnector.Connect(int connectionId, object target)
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	static StatChangerView()
	{
		zOBjNXSawZepQHpS3Rb.tBZynn57VJ();
		zOBjNXSawZepQHpS3Rb.PdDS6K7nC5();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static bool cRiOEeJJPhygJQvBWAF()
	{
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static StatChangerView NnhSrLJsCIuxNfnfGpP()
	{
		return null;
	}
}
