#region Using directives
using System;
using System.Threading;
using UAManagedCore;
using OpcUa = UAManagedCore.OpcUa;
using FTOptix.UI;
using FTOptix.HMIProject;
using FTOptix.NetLogic;
using FTOptix.NativeUI;
using FTOptix.WebUI;
using FTOptix.CoreBase;
using FTOptix.Recipe;
using FTOptix.DataLogger;
using FTOptix.EventLogger;
using FTOptix.SQLiteStore;
using FTOptix.Store;
using FTOptix.RAEtherNetIP;
using FTOptix.System;
using FTOptix.Retentivity;
using FTOptix.CommunicationDriver;
using FTOptix.SerialPort;
using FTOptix.Alarm;
using FTOptix.Core;
#endregion

public class ResetPulseLogic : BaseNetLogic
{
    public override void Start()
    {
        // Insert code to be executed when the user-defined logic is started
    }

    public override void Stop()
    {
        // Insert code to be executed when the user-defined logic is stopped
		PulseTask?.Dispose();
    }

    [ExportMethod]
    public void ButtonPress()
    {
        // Insert code to be executed by the method
		PulseTask?.Dispose();
		PulseTask = new LongRunningTask(PulseTaskFunc, LogicObject);
		PulseTask.Start();
    }
	
	private void PulseTaskFunc(){
		IUAVariable ResetVariable = InformationModel.GetVariable(LogicObject.GetAlias("ResetTag_Alias").NodeId);
		if (ResetVariable == null)
			throw new Exception("Unable to access ResetTag!");
		ResetVariable.Value = true;
		Thread.Sleep((int)LogicObject.GetVariable("PulseWidth").Value);
		ResetVariable.Value = false;
	}
	
	private LongRunningTask PulseTask;
}
