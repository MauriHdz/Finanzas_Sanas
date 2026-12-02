#if WINDOWS
using System.Runtime.InteropServices;

namespace Finanzas_Sanas.Services
{
    public static class Dialog
    {
        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        private struct OpenFileName
        {
            public int lStructSize;
            public IntPtr hwndOwner;
            public IntPtr hInstance;
            public string lpstrFilter;
            public string lpstrCustomFilter;
            public int nMaxCustFilter;
            public int nFilterIndex;
            public string lpstrFile;
            public int nMaxFile;
            public string lpstrFileTitle;
            public int nMaxFileTitle;
            public string lpstrInitialDir;
            public string lpstrTitle;
            public int Flags;
            public short nFileOffset;
            public short nFileExtension;
            public string lpstrDefExt;
            public IntPtr lCustData;
            public IntPtr lpfnHook;
            public string lpTemplateName;
            public IntPtr pvReserved;
            public int dwReserved;
            public int flagsEx;
        }

        [DllImport("comdlg32.dll", SetLastError = true, CharSet = CharSet.Unicode)]
        private static extern bool GetOpenFileNameW(ref OpenFileName ofn);

        public static string? SeleccionarArchivoXml()
        {
            var ofn = new OpenFileName();
            ofn.lStructSize = Marshal.SizeOf(ofn);
            ofn.lpstrFilter = "Archivos XML (*.xml)\0*.xml\0Todos los archivos (*.*)\0*.*\0";
            ofn.lpstrFile = new string('\0', 512);
            ofn.nMaxFile = ofn.lpstrFile.Length;
            ofn.lpstrTitle = "Selecciona tu archivo XML (CFDI)";
            ofn.Flags = 0x00080000 | 0x00001000 | 0x00000800;

            var mauiWindow = Application.Current?.Windows.FirstOrDefault();
            if (mauiWindow?.Handler?.PlatformView is Microsoft.UI.Xaml.Window nativeWindow)
            {
                ofn.hwndOwner = WinRT.Interop.WindowNative.GetWindowHandle(nativeWindow);
            }

            if (GetOpenFileNameW(ref ofn))
            {
                return ofn.lpstrFile.TrimEnd('\0');
            }

            return null;
        }
    }
}
#endif