using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Windows.Interop;

namespace LaoWuCat
{
    // The sole input path. Read the break flag only, never the virtual key or characters.
    // A long key repeat has a single release. The callback deliberately carries no data.
    internal sealed class PressCounter:IDisposable
    {
        const int Input=0x00FF;
        const uint ReadInput=0x10000003, Sink=0x100, Remove=1;
        [StructLayout(LayoutKind.Sequential)]
        struct Device { public ushort Page,Usage; public uint Flags; public IntPtr Target; }
        [DllImport("user32.dll",SetLastError=true)]static extern bool RegisterRawInputDevices([In]Device[] devices,uint count,uint size);
        [DllImport("user32.dll",SetLastError=true)]static extern uint GetRawInputData(IntPtr input,uint cmd,IntPtr data,ref uint length,uint headerSize);
        readonly uint headerSize=(uint)(8+IntPtr.Size*2);
        HwndSource sink;
        IntPtr buffer;
        public event Action Released;
        public bool Active {get{return sink!=null;}}
        public void Start()
        {
            if(Active)return;
            // A message-only window survives hiding both the pet and the control panel.
            var p=new HwndSourceParameters("LaoWuCat.Counter"){ParentWindow=new IntPtr(-3),WindowStyle=0,Height=0,Width=0};
            sink=new HwndSource(p);buffer=Marshal.AllocHGlobal(128);sink.AddHook(OnInput);
            if(!RegisterRawInputDevices(new[]{new Device{Page=1,Usage=6,Flags=Sink,Target=sink.Handle}},1,(uint)Marshal.SizeOf(typeof(Device)))){
                int code=Marshal.GetLastWin32Error();CloseSink();throw new Win32Exception(code);
            }
        }
        static bool IsRelease(short flags){return (flags&1)!=0;}
        IntPtr OnInput(IntPtr window,int message,IntPtr wp,IntPtr lp,ref bool handled)
        {
            if(message==Input&&buffer!=IntPtr.Zero){
                uint count=128;
                uint size=GetRawInputData(lp,ReadInput,buffer,ref count,headerSize);
                if(size>=headerSize+16&&size<=128&&Marshal.ReadInt32(buffer)==1){
                    bool done=IsRelease(Marshal.ReadInt16(buffer,(int)headerSize+2));
                    for(int i=(int)headerSize;i<(int)headerSize+16;i+=4)Marshal.WriteInt32(buffer,i,0);
                    if(done&&Released!=null)Released();
                }
            }
            return IntPtr.Zero;
        }
        void CloseSink()
        {
            if(sink!=null){sink.RemoveHook(OnInput);sink.Dispose();sink=null;}
            if(buffer!=IntPtr.Zero){Marshal.FreeHGlobal(buffer);buffer=IntPtr.Zero;}
        }
        public void Dispose()
        {
            if(!Active)return;
            RegisterRawInputDevices(new[]{new Device{Page=1,Usage=6,Flags=Remove,Target=IntPtr.Zero}},1,(uint)Marshal.SizeOf(typeof(Device)));
            CloseSink();
        }
    }
}