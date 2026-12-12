using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Windows.Threading;
using Newtonsoft.Json.Linq;
using paWaV1S4wtmMraWlK52;

namespace Xenite_Legacy;

public class KeyManagerDialog : UserControl, IComponentConnector
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoginButton_Click_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncVoidMethodBuilder _003C_003Et__builder;

		public KeyManagerDialog _003C_003E4__this;

		private TaskAwaiter<JObject> _003C_003Eu__1;

		internal static object erxtqbJyQwiOp2RCDWP;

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
		static _003CLoginButton_Click_003Ed__11()
		{
			zOBjNXSawZepQHpS3Rb.tBZynn57VJ();
			zOBjNXSawZepQHpS3Rb.PdDS6K7nC5();
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		internal static bool gEUWFkJChneq7M8fWup()
		{
			return true;
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		internal static object fB7TyjJf0vcFFixPmU1()
		{
			return null;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPollTimer_Tick_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncVoidMethodBuilder _003C_003Et__builder;

		public KeyManagerDialog _003C_003E4__this;

		private TaskAwaiter<JObject> _003C_003Eu__1;

		internal static object PvvOvlJZZNhMdDLgyFQ;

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
		static _003CPollTimer_Tick_003Ed__12()
		{
			zOBjNXSawZepQHpS3Rb.tBZynn57VJ();
			zOBjNXSawZepQHpS3Rb.PdDS6K7nC5();
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		internal static bool BK7nygJgZwEREOIUvDw()
		{
			return true;
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		internal static object StdrtLJVL3TifPQkGC5()
		{
			return null;
		}
	}

	[CompilerGenerated]
	private EventHandler? u7cwPwWZH1;

	[CompilerGenerated]
	private EventHandler? Gknw7BcVUI;

	private DispatcherTimer? YHcwFaqhvN;

	private string? dtjwoAx3Ha;

	private bool CEXwGnUbgR;

	internal TextBox MainKeyBox;

	internal TextBlock MainKeyPlaceholder;

	internal Button LoginButton;

	internal TextBlock StatusText;

	private bool OeYwttb7ex;

	private static KeyManagerDialog pbUaPuJ2LvSfijSNwtH;

	public event EventHandler? KeyAccepted
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		add
		{
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		remove
		{
		}
	}

	public event EventHandler? SignedIn
	{
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		add
		{
		}
		[MethodImpl(MethodImplOptions.NoInlining)]
		[CompilerGenerated]
		remove
		{
		}
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public KeyManagerDialog()
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void ShowSignedInState()
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[AsyncStateMachine(typeof(_003CLoginButton_Click_003Ed__11))]
	private void Tlvw5nJXcy(object P_0, RoutedEventArgs P_1)
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[AsyncStateMachine(typeof(_003CPollTimer_Tick_003Ed__12))]
	private void PCqwiqaExM(object? sender, EventArgs P_1)
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void GWLw3MoMQV(object P_0, RoutedEventArgs P_1)
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void CKTwUG9lrj(object P_0, RoutedEventArgs P_1)
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void IB4wnNlNFq(string P_0, bool P_1)
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void KL8wlZ0dFZ(object P_0, TextChangedEventArgs P_1)
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void uOKwrkGetI(object P_0, RoutedEventArgs P_1)
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void Uf4wQBbiNc(object P_0, RoutedEventArgs P_1)
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "9.0.17.0")]
	public void InitializeComponent()
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[DebuggerNonUserCode]
	[EditorBrowsable(EditorBrowsableState.Never)]
	[GeneratedCode("PresentationBuildTasks", "9.0.17.0")]
	void IComponentConnector.Connect(int connectionId, object target)
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	static KeyManagerDialog()
	{
		zOBjNXSawZepQHpS3Rb.tBZynn57VJ();
		zOBjNXSawZepQHpS3Rb.PdDS6K7nC5();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static bool c89yPHJbAYb5EuL2kKx()
	{
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static KeyManagerDialog oxGikJJSE2UIYNwYY7E()
	{
		return null;
	}
}
