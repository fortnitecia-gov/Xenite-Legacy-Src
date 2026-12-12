using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using paWaV1S4wtmMraWlK52;

namespace Xenite_Legacy;

public class MainWindow : Window, IComponentConnector
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCheckVersion_003Ed__3 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		public MainWindow _003C_003E4__this;

		private int _003Cattempt_003E5__2;

		private HttpClient _003Cclient_003E5__3;

		private TaskAwaiter<HttpResponseMessage> _003C_003Eu__1;

		private TaskAwaiter<string> _003C_003Eu__2;

		private TaskAwaiter _003C_003Eu__3;

		private static object oPOju5JFOIrO3kQZSxv;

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
		static _003CCheckVersion_003Ed__3()
		{
			zOBjNXSawZepQHpS3Rb.tBZynn57VJ();
			zOBjNXSawZepQHpS3Rb.PdDS6K7nC5();
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		internal static bool voJ9frJooq7kDsC32Us()
		{
			return true;
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		internal static object frdCZ5JG5nwoJmZV7F5()
		{
			return null;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CMainWindow_Loaded_003Ed__2 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncVoidMethodBuilder _003C_003Et__builder;

		public MainWindow _003C_003E4__this;

		private TaskAwaiter _003C_003Eu__1;

		private static object s9XBCiJtuR7Rq9B82c0;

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
		static _003CMainWindow_Loaded_003Ed__2()
		{
			zOBjNXSawZepQHpS3Rb.tBZynn57VJ();
			zOBjNXSawZepQHpS3Rb.PdDS6K7nC5();
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		internal static bool irKxviJKt138dl2xNER()
		{
			return true;
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		internal static object XdIx09JpK94RIIkOXL7()
		{
			return null;
		}
	}

	internal GameplayOptionsDialog Myowz9MAqr;

	internal Border RootOutline;

	internal Border RootChrome;

	internal Button HomeButton;

	internal Button SettingsButton;

	internal Button CodeButton;

	internal Border HomePanel;

	internal Button StartButton;

	internal Grid LaunchSpinner;

	internal RotateTransform LaunchSpinnerRotate;

	internal TextBlock LaunchSpinnerText;

	internal ProgressBar DownloadProgress;

	internal TextBlock DownloadStatus;

	internal Border StatChangerPanel;

	internal Border MoreFeaturesPanel;

	internal Border ItemPreviewerPanel;

	internal Border GameplayPanel;

	internal GameplayOptionsDialog GameplayOptionsHost;

	internal Border KeyPanel;

	internal KeyManagerDialog KeyManager;

	private bool bKSDx1e901;

	internal static MainWindow Cjpdy5JiJA5iDXS4WqB;

	[MethodImpl(MethodImplOptions.NoInlining)]
	public MainWindow()
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[AsyncStateMachine(typeof(_003CMainWindow_Loaded_003Ed__2))]
	private void e6ywmZk2r2(object P_0, RoutedEventArgs P_1)
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[AsyncStateMachine(typeof(_003CCheckVersion_003Ed__3))]
	private Task lqfwuQ6BsF()
	{
		return null;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void Jfbwhe5lCt(object P_0, RoutedEventArgs P_1)
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void SnQwja1SAm(object P_0, RoutedEventArgs P_1)
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void SRFwX4lWKj(object P_0, RoutedEventArgs P_1)
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void e9IwRE2dWB(object P_0, MouseButtonEventArgs P_1)
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void S49wELhAs4(UIElement P_0)
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private bool Fr3wkfEJd9()
	{
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void KVhwdqB55G(object P_0, RoutedEventArgs P_1)
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void XLbwM9ZRL2(object P_0, RoutedEventArgs P_1)
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void m1DwqYY9RR(object P_0, RoutedEventArgs P_1)
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void ndYwv9syJR(object P_0, RoutedEventArgs P_1)
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private void z3jwIe49cP(object P_0, RoutedEventArgs P_1)
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[GeneratedCode("PresentationBuildTasks", "9.0.17.0")]
	[DebuggerNonUserCode]
	public void InitializeComponent()
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[EditorBrowsable(EditorBrowsableState.Never)]
	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "9.0.17.0")]
	void IComponentConnector.Connect(int connectionId, object target)
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[CompilerGenerated]
	private void RYhwHA3PQF(object? _, EventArgs P_1)
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[CompilerGenerated]
	private void axhwe4okMO(object? _, EventArgs P_1)
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[CompilerGenerated]
	private void notwN4oniA(object? _, EventArgs P_1)
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	[CompilerGenerated]
	private void nX2wY195HA(object? _, EventArgs P_1)
	{
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	static MainWindow()
	{
		zOBjNXSawZepQHpS3Rb.tBZynn57VJ();
		zOBjNXSawZepQHpS3Rb.PdDS6K7nC5();
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static bool kNwFq6J3utFXkKjLFtq()
	{
		return true;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static MainWindow yUxqTxJUX982QhKinnO()
	{
		return null;
	}
}
