using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Windows.Threading;
using Newtonsoft.Json.Linq;
using paWaV1S4wtmMraWlK52;

namespace Xenite_Legacy;

public class GameplayOptionsDialog : UserControl, IComponentConnector
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CBeginLogin_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		public GameplayOptionsDialog _003C_003E4__this;

		private TaskAwaiter<JObject> _003C_003Eu__1;

		internal static object? KVDNKFAsDaHAO1ZnVu6;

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
		static _003CBeginLogin_003Ed__13()
		{
			zOBjNXSawZepQHpS3Rb.tBZynn57VJ();
			zOBjNXSawZepQHpS3Rb.PdDS6K7nC5();
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		internal static bool eyKWLvATVmGSyvGmGvr()
		{
			return true;
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		internal static object? MqHJdAABUYORA00ju0H()
		{
			return null;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CEpicAccountButton_Click_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncVoidMethodBuilder _003C_003Et__builder;

		public GameplayOptionsDialog _003C_003E4__this;

		private TaskAwaiter _003C_003Eu__1;

		private static object? duNQaOAcUxLWruFaWt7;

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
		static _003CEpicAccountButton_Click_003Ed__12()
		{
			zOBjNXSawZepQHpS3Rb.tBZynn57VJ();
			zOBjNXSawZepQHpS3Rb.PdDS6K7nC5();
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		internal static bool VbB2TdAWyTTI1ZruvZv()
		{
			return true;
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		internal static object? qeKP5UA8NOOqOZlWc34()
		{
			return null;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPollTimer_Tick_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncVoidMethodBuilder _003C_003Et__builder;

		public GameplayOptionsDialog _003C_003E4__this;

		private TaskAwaiter<JObject> _003C_003Eu__1;

		private static object? H34ayNA6taeH1YUpFSk;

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
		static _003CPollTimer_Tick_003Ed__14()
		{
			zOBjNXSawZepQHpS3Rb.tBZynn57VJ();
			zOBjNXSawZepQHpS3Rb.PdDS6K7nC5();
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		internal static bool yyPUlMA059Sy395dw0I()
		{
			return true;
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		internal static object? jWYecwA9B5TuHy9LirB()
		{
			return null;
		}
	}

	[CompilerGenerated]
	private EventHandler? I9rnKmFRL;

	[CompilerGenerated]
	private EventHandler? b3QliQ9gS;

	private DispatcherTimer? WNFrEFWZ2;

	private string? zG9QCHP6P;

	private bool TY1PTUXKg;

	internal Button EpicAccountButton;

	private bool iKl72lYFV;

	private static GameplayOptionsDialog? keWRusApBwXg4aWjVdI;

	public event EventHandler? EpicLoggedOut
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

	public event EventHandler? EpicLoggedIn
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
	public GameplayOptionsDialog()
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	public void RefreshAccount()
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static void sgP5ZmwY3(object P_0, bool P_1, object P_2, object P_3)
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[AsyncStateMachine(typeof(_003CEpicAccountButton_Click_003Ed__12))]
	private void NmUiFmQ3t(object P_0, RoutedEventArgs P_1)
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[AsyncStateMachine(typeof(_003CBeginLogin_003Ed__13))]
	private Task h6S3s9U9D()
	{
		return null;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[AsyncStateMachine(typeof(_003CPollTimer_Tick_003Ed__14))]
	private void nOxUhVAOc(object? sender, EventArgs P_1)
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "9.0.17.0")]
	public void InitializeComponent()
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[GeneratedCode("PresentationBuildTasks", "9.0.17.0")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	[DebuggerNonUserCode]
	void IComponentConnector.Connect(int connectionId, object target)
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	static GameplayOptionsDialog()
	{
		zOBjNXSawZepQHpS3Rb.tBZynn57VJ();
		zOBjNXSawZepQHpS3Rb.PdDS6K7nC5();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static bool AnbwdZAAc5oUwG37QsG()
	{
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static GameplayOptionsDialog? SUlfrsAJbvMcdayrSIy()
	{
		return null;
	}
}
