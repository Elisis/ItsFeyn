using System;

namespace ItsFeyn;

public class CanvasData
{
	string DataString {  get; set; }

	public CanvasData(string dataString)
	{
		this.DataString = dataString; 

	}

	public CanvasData()
	{
		this.DataString = "";
	}

}
