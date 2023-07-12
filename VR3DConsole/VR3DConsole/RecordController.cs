using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NAudio;
using NAudio.Wave;

namespace VR3DConsole
{
	public class RecordController
	{
		public WaveIn mWavIn;
		public WaveFileWriter mWavWriter;
		/// <summary>
		/// 开始录音
		/// </summary>
		/// <param name="filePath"></param>
		public void StartRecord(string filePath, int SamplingRate, int Bit, int Thoroughfare)
		{
			mWavIn = new WaveIn();
			mWavIn.DataAvailable += MWavIn_DataAvailable;
			// mWavIn.RecordingStopped += MWavIn_RecordingStopped; 有冲突
			mWavIn.WaveFormat = new WaveFormat(SamplingRate, Bit, Thoroughfare);
			mWavWriter = new WaveFileWriter(filePath, mWavIn.WaveFormat);
			mWavIn.StartRecording();
		}
		/// <summary>
		/// 停止录音
		/// </summary>
		public void StopRecord()
		{
			mWavIn?.StopRecording();
			mWavIn?.Dispose();
			mWavIn = null;
			mWavWriter?.Close();
			mWavWriter = null;
		}
		//这个方法在调用关闭时会有冲突
		private void MWavIn_RecordingStopped(object sender, StoppedEventArgs e)
		{
			//mWavIn?.Dispose();
			//mWavIn = null;
			//mWavWriter?.Close();
			//mWavWriter = null;
		}
		private void MWavIn_DataAvailable(object sender, WaveInEventArgs e)
		{
			mWavWriter.Write(e.Buffer, 0, e.BytesRecorded);
			int secondsRecorded = (int)mWavWriter.Length / mWavWriter.WaveFormat.AverageBytesPerSecond;
		}
	}
}
