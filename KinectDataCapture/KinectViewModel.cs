using Microsoft.Azure.Kinect.Sensor;
using Microsoft.Win32.SafeHandles;
using OpenCvSharp;
using OpenCvSharp.XFeatures2D;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
//using System.Windows;
//using System.Windows.Documents;
// using System.Windows.Media;

namespace KinectDataCapture
{
    public class KinectViewModel : INotifyPropertyChanged
    {
        public static bool WriteFile(IntPtr hFile, IntPtr lpBuffer, int NumberOfBytesToWrite, out int lpNumberOfBytesWritten, IntPtr lpOverlapped)
        {
            lpNumberOfBytesWritten = 0;
            try
            {
                byte[] buffer = new byte[NumberOfBytesToWrite];
                Marshal.Copy(lpBuffer, buffer, 0, NumberOfBytesToWrite);

                using (FileStream fileStream = new FileStream(GetSafeFileHandle(hFile), FileAccess.Write))
                {
                    fileStream.Write(buffer, 0, NumberOfBytesToWrite);
                    lpNumberOfBytesWritten = NumberOfBytesToWrite;
                }
                return true;
            }
            catch (Exception e)
            {
                Console.WriteLine($"Error writing to file: {e.Message}");
                return false;
            }
        }
        #region Events
        private static SafeFileHandle GetSafeFileHandle(IntPtr hFile)
        {
            // On Windows, a SafeFileHandle can be created directly from the IntPtr.
            // On Linux, we need to convert the IntPtr to a Unix file descriptor (int) first.
            int fileDescriptor = (int)hFile;
            return new SafeFileHandle(fileDescriptor, ownsHandle: false);
        }
        public event PropertyChangedEventHandler PropertyChanged;
        public void OnPropertyChanged(PropertyChangedEventArgs e)
        {
            if (PropertyChanged != null)
            {
                PropertyChanged(this, e);
            }
        }
        #endregion Events

        #region trans
        public void SaveRGB(string rawfile, string dstfile, int width, int height, bool isBGRA = true)
        {
            Console.WriteLine("trans raw file " + rawfile + " to " + dstfile);
            byte[] srcdata = File.ReadAllBytes(rawfile);
            Console.WriteLine("read data done");
            // todo: stuck here, cannot transfer raw to rgba
            Mat image = new Mat(height, width, MatType.CV_8UC4, srcdata);
            Console.WriteLine("new Mat done " + height + " " + width);
            bool flag = Cv2.ImWrite(dstfile, image);
            Console.WriteLine("ImWrite done");
            Console.WriteLine("flag " + flag);
            image.Dispose();
        }

        private void SaveDepthTiff(string rawfile, string dstfile, int width, int height, bool isDepth = true)
        {
            byte[] srcdata = File.ReadAllBytes(rawfile);
            // todo: stuck here
            Mat image = new Mat(height, width, MatType.CV_16UC1, srcdata);
            Mat dstdata = new Mat(image.Rows, image.Cols, MatType.CV_16UC3);
            for (int i = 0; i < image.Rows; i++)
            {
                for (int j = 0; j < image.Cols; j++)
                {
                    dstdata.At<Vec3s>(i, j).Item0 = 0;
                    dstdata.At<Vec3s>(j, i).Item1 = 0;
                    dstdata.At<Vec3s>(i, j).Item2 = 0;
                    short depth = image.At<short>(i, j);
                    if (depth > 0 && depth < 2000)
                    {
                        dstdata.At<Vec3s>(i, j).Item0 = (short)(65535 - depth);
                    }

                    if (depth >= 2000 && depth < 5000)
                    {
                        dstdata.At<Vec3s>(i, j).Item1 = (short)(65535 - depth);
                    }

                    if (depth >= 5000)
                    {
                        dstdata.At<Vec3s>(i, j).Item2 = (short)(65535 - depth);
                    }
                }
            }
            //Mat dstdata = new Mat();
            //Cv2.CvtColor(image, dstdata, ColorConversionCodes.BayerRG2BGRA);
            //dstdata.SaveImage(dstfile);
            Cv2.ImWrite(dstfile, dstdata);
            image.Dispose();
            dstdata.Dispose();
        }
        #endregion trans
        #region Member vars

        private Device _device;
        private Transformation _transformation;
        private int _colourWidth;
        private int _colourHeight;
        private int _depthWidth;
        private int _depthHeight;
        private SynchronizationContext _uiContext;
        // private ImageSource _bitmap;
        int colorindex = 0, irindex = 0, depthindex = 0;
        string basepath = @"E:\Datas";
        string captruredir = null;
        string colorpath = string.Empty, depthpath = string.Empty, IRPath = string.Empty;
        string colornum = "0", depthnum = "0";
        bool isopen = false;
        bool isgrabing = false;
        Thread thread_capture;
        int colorwidth = 1280, colorheight = 720;

        public ColorResolution colorResolution = ColorResolution.R720p;
        public DepthMode depthMode = DepthMode.WFOV_2x2Binned;
        
        public string SN
        {
            get { return _device.SerialNum; }
        }
        public bool m_bIsOpen
        {
            get { return isopen; }
        }
        public bool m_bGrabbing
        {
            get { return isgrabing; }
        }
        //public Thread Thread_Capture
        //{
        //    get { return thread_capture; }
        //}
        #endregion Member vars

        #region Constructors

        public KinectViewModel(Device _device, string basepath)
        {
            this._device = _device;
            this.basepath = basepath;
            Outputs = new ObservableCollection<OutputOption>
            {
                new OutputOption{Name = "Colour", OutputType = OutputType.Colour},
                new OutputOption{Name = "Depth", OutputType = OutputType.Depth},
                new OutputOption{Name = "IR", OutputType = OutputType.IR}
            };

            SelectedOutput = Outputs.First();
            ColorNum = "0";
            DepthNum = "0";
        }

        #endregion Constructors

        #region VM Properties

        private OutputOption _selectedOutput;
        private bool _applicationIsRunning = true;
        public bool isPreviewing = false;

        public OutputOption SelectedOutput
        {
            get => _selectedOutput;
            set
            {
                _selectedOutput = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("SelectedOutput"));
            }
        }

        public string CaptureDir
        {
            get { return captruredir; }
            set { captruredir = value; }
        }

        public string ColorPath
        {
            get { return colorpath; }
            set { colorpath = value; }
        }

        public string DepthPath
        {
            get { return depthpath; }
            set { depthpath = value; }
        }

        public string ColorNum
        {
            get { return colornum; }
            set
            {
                colornum = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("ColorNum"));
            }
        }
        public string DepthNum
        {
            get { return depthnum; }
            set
            {
                depthnum = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("DepthNum"));
            }
        }

        public ObservableCollection<OutputOption> Outputs { get; set; }

        public ObservableCollection<CameraDetailItem> CameraDetails { get; set; } = new ObservableCollection<CameraDetailItem>();


        // public ImageSource CurrentCameraImage => _bitmap;

        #endregion VM Properties

        #region Camera control

        internal void Dispose()
        {
            _device.Dispose();
        }
        internal void StopCapture()
        {
            _applicationIsRunning = false;
            if (thread_capture.IsAlive)
            {
                try
                {
                    thread_capture.Abort();
                }
                catch { }
            }
            isgrabing = false;
            //Task.WaitAny(Task.Delay(0));
        }
        internal void StopPreview()
        {
            isPreviewing = false;
            Task.WaitAny(Task.Delay(0));
            _device.StopCameras();
            isopen = false;
        }
        internal void StopIMU()
        {
            _device.StopImu();
        }
        internal void StopCamera()
        {

            _device.StopCameras();
            isopen = false;
            //_device.Dispose();
        }

        //internal void StartPreview()
        //{
        //    var configuration = new DeviceConfiguration
        //    {
        //        ColorFormat = ImageFormat.ColorBGRA32,
        //        ColorResolution = ColorResolution.R1080p,
        //        DepthMode = DepthMode.WFOV_2x2Binned,
        //        SynchronizedImagesOnly = true,
        //        CameraFPS = FPS.FPS30
        //        ,
        //        WiredSyncMode = WiredSyncMode.Standalone
        //    };

        //    _device.StartCameras(configuration);

        //    //_device.StartImu();

        //    var calibration = _device.GetCalibration(configuration.DepthMode, configuration.ColorResolution);
        //    _transformation = calibration.CreateTransformation();
        //    _colourWidth = calibration.ColorCameraCalibration.ResolutionWidth;
        //    _colourHeight = calibration.ColorCameraCalibration.ResolutionHeight;

        //    _uiContext = SynchronizationContext.Current;
        //    colorindex = 0;
        //    irindex = 0;
        //    depthindex = 0;

        //    Task.Run(() => { CameraPreview(); });
        //    isopen = true;
        //}
        internal void StartCamera(bool isSub)
        {
            //if (Device.GetInstalledCount() == 0)
            //{
            //	Application.Current.Shutdown();
            //}

            //_device = Device.Open();
            // colorpath = captruredir + "\\Color";
            colorpath = System.IO.Path.Combine(captruredir, "Color");
            if (!Directory.Exists(colorpath)) Directory.CreateDirectory(colorpath);
            // depthpath = captruredir + "\\Depth";
            depthpath = System.IO.Path.Combine(captruredir + "Depth");
            if (!Directory.Exists(depthpath)) Directory.CreateDirectory(depthpath);
            
            try{
            if (isSub)
            {
                var configurationSub = new DeviceConfiguration
                {
                    ColorFormat = ImageFormat.ColorBGRA32,
                    ColorResolution = colorResolution,
                    DepthMode = depthMode,
                    SynchronizedImagesOnly = true,
                    CameraFPS = FPS.FPS30,
                    WiredSyncMode = WiredSyncMode.Subordinate
                };
                if(colorResolution == ColorResolution.R1440p || depthMode == DepthMode.WFOV_Unbinned){
                    configurationSub.CameraFPS = FPS.FPS15;
                }
                if(colorResolution == ColorResolution.R3072p || colorResolution == ColorResolution.R2160p){
                    configurationSub.CameraFPS = FPS.FPS5;
                }
                _device.StartCameras(configurationSub);
                var calibration = _device.GetCalibration(configurationSub.DepthMode, configurationSub.ColorResolution);
                _transformation = calibration.CreateTransformation();
                _colourWidth = calibration.ColorCameraCalibration.ResolutionWidth;
                _colourHeight = calibration.ColorCameraCalibration.ResolutionHeight;
                _depthWidth=calibration.DepthCameraCalibration.ResolutionWidth;
                _depthHeight=calibration.DepthCameraCalibration.ResolutionHeight;
            }
            else
            {
                var configuration = new DeviceConfiguration
                {
                    ColorFormat = ImageFormat.ColorBGRA32,
                    ColorResolution = colorResolution,
                    DepthMode = depthMode,
                    SynchronizedImagesOnly = true,
                    CameraFPS = FPS.FPS30
                    //,
                    //WiredSyncMode = WiredSyncMode.Subordinate
                };
                if(colorResolution == ColorResolution.R3072p || depthMode == DepthMode.WFOV_Unbinned){
                    configuration.CameraFPS = FPS.FPS15;
                }

                _device.StartCameras(configuration);
                var calibration = _device.GetCalibration(configuration.DepthMode, configuration.ColorResolution);
                _transformation = calibration.CreateTransformation();
                _colourWidth = calibration.ColorCameraCalibration.ResolutionWidth;
                _colourHeight = calibration.ColorCameraCalibration.ResolutionHeight;
                _depthWidth = calibration.DepthCameraCalibration.ResolutionWidth;
                _depthHeight = calibration.DepthCameraCalibration.ResolutionHeight;
            }

            isopen = true;
            //_device.StartImu();

            _uiContext = SynchronizationContext.Current;
            colorindex = 0;
            irindex = 0;
            depthindex = 0;

            _applicationIsRunning = true;
            //Task.Run(() => { ImuCapture(); });
            //Task.Run(() => { CameraCapture(); });
            //thread_capture = new Thread(new ThreadStart(CameraCapture));
            //thread_capture.IsBackground = true;
            //thread_capture.Start();
            isgrabing = true;
            Console.WriteLine("colorpath " + colorpath + " isgrabing");
            }
            catch (Exception ex)
            {
                _applicationIsRunning = false;
                isgrabing = false;
                Console.WriteLine("colorpath " + colorpath + " wrong");
            }
            
        }

        internal void StartCapture()
        {
            //_applicationIsRunning = true;
            //Task.Run(() => { ImuCapture(); });
            //Task.Run(() => { CameraCapture(); });
            thread_capture = new Thread(new ThreadStart(CameraCapture));
            thread_capture.IsBackground = true;
            thread_capture.Start();
            //isgrabing = true;
        }

        //private void CameraPreview()
        //{
        //    while (isPreviewing)
        //    {
        //        try
        //        {
        //            using (var capture = _device.GetCapture())
        //            {
        //                switch (SelectedOutput.OutputType)
        //                {
        //                    case OutputType.Depth:
        //                        PresentDepth(capture);
        //                        break;
        //                    case OutputType.IR:
        //                        PresentIR(capture);
        //                        break;
        //                    case OutputType.Colour:
        //                    default:
        //                        PreviewColour(capture);
        //                        break;
        //                }
        //                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("CurrentCameraImage"));
        //            }
        //        }
        //        catch (Exception ex)
        //        {
        //            _applicationIsRunning = false;
        //            MessageBox.Show($"An error occurred {ex.Message}");
        //        }
        //    }

        //}

        private void CameraCapture()
        {
            while (_applicationIsRunning)
            {
                try
                {
                    // Console.WriteLine("_device.GetCapture() before capture");
                    Capture capture = _device.GetCapture();
                    // Console.WriteLine("_device.GetCapture() after capture");
                    //switch (SelectedOutput.OutputType)
                    //{
                    //	case OutputType.Depth:
                    //		PresentDepth(capture);
                    //		break;
                    //	case OutputType.IR:
                    //		PresentIR(capture);
                    //		break;
                    //	case OutputType.Colour:
                    //	default:
                    //		PresentColour(capture);
                    //		break;
                    //}
                    PresentColour(capture);
                    //PresentIR(capture);
                    PresentDepth(capture);
                    //PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("CurrentCameraImage"));
                    //capture.Dispose();

                }
                catch (Exception ex)
                {
                    _applicationIsRunning = false;
                    Console.WriteLine("EX IN _device.GetCapture() ");
                }
            }

        }

        // private void PreviewColour(Capture capture)
        // {
        //    _uiContext.Send(x =>
        //    {
        //        _bitmap = capture.Color.CreateBitmapSource();
        //        _bitmap.Freeze();
        //    }, null);
        // }

        private void PresentColour(Capture capture)
        {
           //_uiContext.Send(x =>
           //{
           //	_bitmap = capture.Color.CreateBitmapSource();
           //	var encoder = new PngBitmapEncoder();
           //	encoder.Frames.Add(BitmapFrame.Create((BitmapSource)_bitmap));
           //	FileStream file = new FileStream(@"E:\test\20230328\" + index.ToString("D5") + ".png", FileMode.Create);
           //	encoder.Save(file);
           //	file.Close();
           //	index++;
           //	_bitmap.Freeze();
           //}, null);
           unsafe
           {
               Image color = capture.Color;
               //_bitmap = color.CreateBitmapSource();
               //var encoder = new PngBitmapEncoder();
               //encoder.Frames.Add(BitmapFrame.Create((BitmapSource)_bitmap));
               //string colorpath = basepath + "\\" + SN + "\\Color";
               //if (!Directory.Exists(colorpath)) Directory.CreateDirectory(colorpath);
               //string filepath = colorpath + "\\" + index.ToString("D5") + ".raw";
            //    string filepath = string.Format("{0}\\Colour_{1}_{2}.raw", colorpath, SN, colorindex.ToString("D5"));
               string filepath = string.Format("{0}{1}Colour_{2}_{3}.raw", colorpath, System.IO.Path.DirectorySeparatorChar,SN, colorindex.ToString("D5"));
               Memory<byte> memory = color.Memory;
               IntPtr ptr = (IntPtr)memory.Pin().Pointer;
               int writton;
               FileStream file = new FileStream(filepath, FileMode.Create);
               //encoder.Save(file);
               WriteFile(file.SafeFileHandle.DangerousGetHandle(), ptr, (int)memory.Length, out writton, IntPtr.Zero);
               file.Close();
               //Marshal.FreeHGlobal(ptr);
               colorindex++;
               color.Dispose();
           }
        }

        private void PresentColour_MJPG(Capture capture)
        {
           
           unsafe
           {
               Image color = capture.Color;
               string filepath = string.Format("{0}{1}Colour_{2}_{3}.jpg", colorpath, System.IO.Path.DirectorySeparatorChar,SN, colorindex.ToString("D5"));
               Memory<byte> memory = color.Memory;
               IntPtr ptr = (IntPtr)memory.Pin().Pointer;
               int writton;
               FileStream file = new FileStream(filepath, FileMode.Create);
               //encoder.Save(file);
               WriteFile(file.SafeFileHandle.DangerousGetHandle(), ptr, (int)memory.Length, out writton, IntPtr.Zero);
               file.Close();
               //Marshal.FreeHGlobal(ptr);
               colorindex++;
               color.Dispose();
           }
        }

        private void PresentIR(Capture capture)
        {
           //_uiContext.Send(x =>
           //{
           //	_bitmap = capture.IR.CreateBitmapSource();
           //	_bitmap.Freeze();
           //}, null);
           unsafe
           {
               Image ir = capture.IR;
               //_bitmap = ir.CreateBitmapSource();
               //var encoder = new PngBitmapEncoder();
               //encoder.Frames.Add(BitmapFrame.Create((BitmapSource)_bitmap));
            //    string irpath = basepath + "\\" + SN + "\\IR";
               string irpath = System.IO.Path.Combine(basepath, SN, "IR");
               if (!Directory.Exists(irpath)) Directory.CreateDirectory(irpath);
               //string filepath = irpath + "\\" + index.ToString("D5") + ".raw";
            //    string filepath = string.Format("{0}\\IR_{1}_{2}.raw", irpath, SN, irindex.ToString("D5"));
               string filepath = string.Format("{0}{1}IR_{2}_{3}.raw", irpath, System.IO.Path.DirectorySeparatorChar,SN, irindex.ToString("D5"));
               Memory<byte> memory = ir.Memory;
               IntPtr ptr = (IntPtr)memory.Pin().Pointer;
               int writton;
               FileStream file = new FileStream(filepath, FileMode.Create);
               //encoder.Save(file);
               WriteFile(file.SafeFileHandle.DangerousGetHandle(), ptr, (int)memory.Length, out writton, IntPtr.Zero);
               file.Close();
               //Marshal.FreeHGlobal(ptr);
               irindex++;
               ir.Dispose();
           }
        }

        private void PresentDepth(Capture capture)
        {
           //using (Image outputImage = new Image(ImageFormat.ColorBGRA32, _colourWidth, _colourHeight))
           //using (Image transformedDepth = new Image(ImageFormat.Depth16, _colourWidth, _colourHeight, _colourWidth * sizeof(UInt16)))
           //{
           //    // Transform the depth image to the colour capera perspective.
           //    _transformation.DepthImageToColorCamera(capture, transformedDepth);

           //    _uiContext.Send(x =>
           //    {
           //        // Get the transformed pixels (colour camera perspective but depth pixels).
           //        Span<ushort> depthBuffer = transformedDepth.GetPixels<ushort>().Span;

           //        // Colour camera pixels.
           //        Span<BGRA> colourBuffer = capture.Color.GetPixels<BGRA>().Span;

           //        // What we'll output.
           //        Span<BGRA> outputBuffer = outputImage.GetPixels<BGRA>().Span;

           //        // Create a new image with data from the depth and colour image.
           //        for (int i = 0; i < colourBuffer.Length; i++)
           //        {
           //            // We'll use the colour image if the depth is less than 1 metre. 
           //            outputBuffer[i] = colourBuffer[i];
           //            var depth = depthBuffer[i];

           //            if (depth == 0) // No depth image.
           //            {
           //                outputBuffer[i].R = 0;
           //                outputBuffer[i].G = 0;
           //                outputBuffer[i].B = 0;
           //            }

           //            if (depth >= 1000 && depth < 1200) // More than a meter away.
           //            {
           //                outputBuffer[i].R = Convert.ToByte(255 - (255 / (depth - 999)));
           //            }

           //            if (depth >= 1200 && depth < 1500)
           //            {
           //                outputBuffer[i].G = Convert.ToByte(255 - (255 / (depth - 1199)));
           //            }

           //            if (depth >= 1500 && depth < 2000)
           //            {
           //                outputBuffer[i].B = Convert.ToByte(255 - (255 / (depth - 1499)));
           //            }

           //            if (depth >= 2000)
           //            {
           //                outputBuffer[i].Value = 0;
           //            }
           //        }

           //        //_bitmap = outputImage.CreateBitmapSource();
           //        //_bitmap.Freeze();
           //        unsafe
           //        {
           //            string filepath = string.Format("{0}\\{1}X{2}_{3}.raw", depthpath, outputImage.WidthPixels, outputImage.HeightPixels, depthindex.ToString("D5"));
           //            Memory<byte> memory = outputImage.Memory;
           //            IntPtr ptr = (IntPtr)memory.Pin().Pointer;
           //            int writton;
           //            FileStream file = new FileStream(filepath, FileMode.Create);
           //            //encoder.Save(file);
           //            WriteFile(file.SafeFileHandle.DangerousGetHandle(), ptr, (int)memory.Length, out writton, IntPtr.Zero);
           //            file.Close();
           //            //Marshal.FreeHGlobal(ptr);
           //            depthindex++;
           //            //outputImage.Dispose();
           //            //transformedDepth.Dispose();
           //        }
           //    }, null);
           //}
           unsafe
           {
               Image depth = capture.Depth;
               Image transformedDepth = new Image(ImageFormat.Depth16, _colourWidth, _colourHeight, _colourWidth * sizeof(UInt16));
            //    Console.WriteLine("In PresentDepth , before _transformation.DepthImageToColorCamera");
               _transformation.DepthImageToColorCamera(capture, transformedDepth);
            //    Console.WriteLine("In PresentDepth , after _transformation.DepthImageToColorCamera");
               //_bitmap = depth.CreateBitmapSource();
               //var encoder = new PngBitmapEncoder();
               //encoder.Frames.Add(BitmapFrame.Create((BitmapSource)_bitmap));
               //string depthpath = basepath + "\\" + SN + "\\Depth";
               //if (!Directory.Exists(depthpath)) Directory.CreateDirectory(depthpath);
               //string filepath = irpath + "\\" + index.ToString("D5") + ".raw";
            //    string filepath = string.Format("{0}\\Depth_{1}_{2}_{3}x{4}.raw", depthpath, SN, depthindex.ToString("D5"), _depthWidth, _depthHeight);
               string filepath = string.Format("{0}{1}Depth_{2}_{3}_{4}x{5}.raw", depthpath, System.IO.Path.DirectorySeparatorChar, SN, depthindex.ToString("D5"), _colourWidth, _colourHeight);
               Memory<byte> memory = transformedDepth.Memory;
            //    Memory<byte> memory = depth.Memory;
               IntPtr ptr = (IntPtr)memory.Pin().Pointer;
               int writton;
               FileStream file = new FileStream(filepath, FileMode.Create);
               //encoder.Save(file);
               WriteFile(file.SafeFileHandle.DangerousGetHandle(), ptr, (int)memory.Length, out writton, IntPtr.Zero);
               file.Close();
               //Marshal.FreeHGlobal(ptr);
               depthindex++;
               depth.Dispose();
            //    transformedDepth.Dispose();
           }
        }

        private void ImuCapture()
        {
            while (_applicationIsRunning)
            {
                try
                {
                    var imu = _device.GetImuSample();

                    AddOrUpdateDeviceData("Accelerometer: Timestamp", imu.AccelerometerTimestamp.ToString(@"hh\:mm\:ss"));
                    AddOrUpdateDeviceData("Accelerometer: X", (Math.Round(imu.AccelerometerSample.X, 1)).ToString());
                    AddOrUpdateDeviceData("Accelerometer: Y", (Math.Round(imu.AccelerometerSample.Y, 1)).ToString());
                    AddOrUpdateDeviceData("Accelerometer: Z", (Math.Round(imu.AccelerometerSample.Z, 1)).ToString());
                    AddOrUpdateDeviceData("Gyro: Timestamp", imu.GyroTimestamp.ToString(@"hh\:mm\:ss"));
                    AddOrUpdateDeviceData("Gyro: X", (Math.Round(imu.GyroSample.X, 0)).ToString());
                    AddOrUpdateDeviceData("Gyro: Y", (Math.Round(imu.GyroSample.Y, 0)).ToString());
                    AddOrUpdateDeviceData("Gyro: Z", (Math.Round(imu.GyroSample.Z, 0)).ToString());
                    AddOrUpdateDeviceData("Temperature: ", (Math.Round(imu.Temperature, 1)).ToString());
                }
                catch (Exception ex)
                {
                    _applicationIsRunning = false;
                }
            }
        }

        internal void TransAllRGB()
        {
            Console.WriteLine("trasnfer rgb");
            string[] files = Directory.GetFiles(colorpath);
            foreach (string file in files)            
            {
                if (System.IO.Path.GetExtension(file).ToLower().Equals(".raw"))
                {
                    // string dstdir = captruredir + "\\ColorPNG";
                    string dstdir = System.IO.Path.Combine(captruredir, "ColorPNG");
                    if (!Directory.Exists(dstdir)) Directory.CreateDirectory(dstdir);
                    // string dstfile = dstdir + "\\" + Path.GetFileNameWithoutExtension(file) + ".png";
                    string dstfile = dstdir + System.IO.Path.DirectorySeparatorChar + Path.GetFileNameWithoutExtension(file) + ".png";
                    SaveRGB(file, dstfile, _colourWidth, _colourHeight);
                }
            }
        }

        internal void TransAllDepth()
        {
            string[] files = Directory.GetFiles(depthpath);
            foreach (string file in files)
            {
                if (System.IO.Path.GetExtension(file).ToLower().Equals(".raw"))
                {
                    // string dstdir = captruredir + "\\DepthPNG";
                    string dstdir = System.IO.Path.Combine(captruredir, "DepthPNG");
                    if (!Directory.Exists(dstdir)) Directory.CreateDirectory(dstdir);
                    // string dstfile = dstdir + "\\" + Path.GetFileNameWithoutExtension(file) + ".png";
                    string dstfile = dstdir + System.IO.Path.DirectorySeparatorChar + Path.GetFileNameWithoutExtension(file) + ".png";
                    // SaveDepthTransformed(file, dstfile, _depthWidth, _depthHeight);
                    SaveDepthTiff(file, dstfile, _depthWidth, _depthHeight);
                }
            }
        }

        private void AddOrUpdateDeviceData(string key, string value)
        {
            var detail = CameraDetails.FirstOrDefault(i => i.Name == key);

            if (detail == null)
            {
                detail = new CameraDetailItem { Name = key, Value = value };

                _uiContext.Send(x => CameraDetails.Add(detail), null);
            }

            detail.Value = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("CameraDetails"));
        }

        #endregion Camera control
    }

    public enum OutputType
    {
        Colour,
        Depth,
        IR
    }

    public class OutputOption
    {
        public string Name { get; set; }

        public OutputType OutputType { get; set; }
    }

    /// <summary>
	/// Represents a single value from IMU or device property.
	/// </summary>
	public class CameraDetailItem : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        public string Name { get; set; }

        private string _value;

        public string Value
        {
            get => _value; set
            {
                _value = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("Value"));
            }
        }
    }
}
