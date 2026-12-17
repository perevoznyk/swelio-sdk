//===============================================================================
// Copyright (c) Serhiy Perevoznyk.  All rights reserved.
// THIS CODE AND INFORMATION IS PROVIDED "AS IS" WITHOUT WARRANTY
// OF ANY KIND, EITHER EXPRESSED OR IMPLIED, INCLUDING BUT NOT
// LIMITED TO THE IMPLIED WARRANTIES OF MERCHANTABILITY AND
// FITNESS FOR A PARTICULAR PURPOSE.
//===============================================================================

using System;
using System.Runtime.InteropServices;
using System.Text;

namespace Swelio.Engine
{

    [UnmanagedFunctionPointer(CallingConvention.Winapi, CharSet = CharSet.Unicode)]
    public delegate void ReaderCallbackDelegate(ref int readerNumber, ref int eventCode, IntPtr userContext);

    [UnmanagedFunctionPointer(CallingConvention.Winapi, CharSet = CharSet.Auto)]
    internal delegate IntPtr WndProcDelegate(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);

    [UnmanagedFunctionPointer(CallingConvention.Winapi, CharSet = CharSet.Unicode)]
    public delegate void FolderEnumProcDelegate([MarshalAs(UnmanagedType.LPWStr)] string fileName, IntPtr lParam);

    [StructLayout(LayoutKind.Sequential)]
    public struct SIZE
    {
        public int cx;
        public int cy;
    }

    internal static class NativeMethods
    {
#if WIN64
        public const string DLL_FILE_NAME = "Swelio64.dll";
#else
        public const string DLL_FILE_NAME = "Swelio32.dll";
#endif

        [DllImport("gdi32.dll", CharSet = CharSet.Auto, CallingConvention = CallingConvention.StdCall, SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool DeleteObject(IntPtr hObject);

        [DllImport("shlwapi.dll", CharSet = CharSet.Unicode)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool PathUnExpandEnvStrings([MarshalAs(UnmanagedType.LPWStr)] string pszPath, [Out] StringBuilder pszBuf, int cchBuf);

        [DllImport(DLL_FILE_NAME, EntryPoint = "GetCardVersion", CharSet = CharSet.Unicode, CallingConvention = CallingConvention.StdCall)]
        public static extern int GetCardVersion(int readerNumber);

        [DllImport(DLL_FILE_NAME, EntryPoint = "IsCardActivatedEx", CharSet = CharSet.Unicode, CallingConvention = CallingConvention.StdCall)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool IsCardActivatedEx(int readerNumber);

        [DllImport(DLL_FILE_NAME, EntryPoint = "IsCardStillInsertedEx", CharSet = CharSet.Unicode, CallingConvention = CallingConvention.StdCall)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool IsCardStillInsertedEx(int readerNumber);

        [DllImport(DLL_FILE_NAME, EntryPoint = "FileIsLink", CharSet = CharSet.Unicode, CallingConvention = CallingConvention.StdCall)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool FileIsLink([MarshalAs(UnmanagedType.LPWStr)] string fileName);

        [DllImport(DLL_FILE_NAME, EntryPoint = "RecycleBinEmpty", CharSet = CharSet.Unicode, CallingConvention = CallingConvention.StdCall)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool RecycleBinEmpty();

        [DllImport(DLL_FILE_NAME, EntryPoint = "ActivateCardEx", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool ActivateCardEx(int readerNumber);

        [DllImport(DLL_FILE_NAME, EntryPoint = "CardDecryptFileW", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool CardDecryptFile([MarshalAs(UnmanagedType.LPWStr)] string Source, [MarshalAs(UnmanagedType.LPWStr)] string Destination);

        [DllImport(DLL_FILE_NAME, EntryPoint = "CardEncryptFileW", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool CardEncryptFile([MarshalAs(UnmanagedType.LPWStr)] string Source, [MarshalAs(UnmanagedType.LPWStr)] string Destination);

        [DllImport(DLL_FILE_NAME, EntryPoint = "CheckMD5", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool CheckMD5(byte[] source, int sourceSize, byte[] buffer, int bufferSize);

        [DllImport(DLL_FILE_NAME, EntryPoint = "CheckSHA1", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool CheckSHA1(byte[] source, int sourceSize, byte[] buffer, int bufferSize);

        [DllImport(DLL_FILE_NAME, EntryPoint = "ClearFileAttributesW", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        public static extern void ClearFileAttributes([MarshalAs(UnmanagedType.LPWStr)] string fileName);

        [DllImport(DLL_FILE_NAME, EntryPoint = "ClearUnusedMemory", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        public static extern void ClearUnusedMemory();

        [DllImport(DLL_FILE_NAME, EntryPoint = "CreateUnicodeFileW", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        public static extern void CreateUnicodeFile([MarshalAs(UnmanagedType.LPWStr)] string fileName);

        [DllImport(DLL_FILE_NAME, EntryPoint = "CurrentIPAddressW", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        public static extern void CurrentIPAddress(StringBuilder Address, uint Len);

        [DllImport(DLL_FILE_NAME, EntryPoint = "DeactivateCardEx", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        public static extern void DeactivateCardEx(int readerNumber);

        [DllImport(DLL_FILE_NAME, EntryPoint = "DecryptFileAESW", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool DecryptFileAES([MarshalAs(UnmanagedType.LPWStr)] string Source, [MarshalAs(UnmanagedType.LPWStr)] string Destination, [MarshalAs(UnmanagedType.LPWStr)] string Password);

        [DllImport(DLL_FILE_NAME, EntryPoint = "DeleteToRecycleBinW", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        public static extern void DeleteToRecycleBin([MarshalAs(UnmanagedType.LPWStr)] string fileName, [MarshalAs(UnmanagedType.Bool)] bool Silent);

        [DllImport(DLL_FILE_NAME, EntryPoint = "DirectoryExistsW", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool DirectoryExists([MarshalAs(UnmanagedType.LPWStr)] string fileName);

        [DllImport(DLL_FILE_NAME, EntryPoint = "DisplayCertificate", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        public static extern void DisplayCertificate([In, Out] EIDCertificate Certificate);

        [DllImport(DLL_FILE_NAME, EntryPoint = "ReadAuthenticationCertificate", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool ReadAuthenticationCertificate([In, Out] EIDCertificate Certificate);

        [DllImport(DLL_FILE_NAME, EntryPoint = "ReadNonRepudiationCertificate", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool ReadNonRepudiationCertificate([In, Out] EIDCertificate Certificate);

        [DllImport(DLL_FILE_NAME, EntryPoint = "ReadCaCertificate", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool ReadCaCertificate([In, Out] EIDCertificate Certificate);

        [DllImport(DLL_FILE_NAME, EntryPoint = "ReadRootCaCertificate", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool ReadRootCaCertificate([In, Out] EIDCertificate Certificate);

        [DllImport(DLL_FILE_NAME, EntryPoint = "ReadRrnCertificate", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool ReadRrnCertificate([In, Out] EIDCertificate Certificate);

        [DllImport(DLL_FILE_NAME, EntryPoint = "EmptyRecycleBin", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        public static extern void EmptyRecycleBin();

        [DllImport(DLL_FILE_NAME, EntryPoint = "EncodeCertificate", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        public static extern int EncodeCertificate([In, Out] EIDCertificate Certificate, byte[] buffer, int bufferSize);

        [DllImport(DLL_FILE_NAME, EntryPoint = "EncodePhoto", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        public static extern int EncodePhoto([In, Out] EIDPicture Photo, byte[] buffer, int bufferSize);

        [DllImport(DLL_FILE_NAME, EntryPoint = "LoadPhotoW", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        public static extern void LoadPhoto([In, Out] EIDPicture Photo, [MarshalAs(UnmanagedType.LPWStr)] string fileName);

        [DllImport(DLL_FILE_NAME, EntryPoint = "EncryptFileAESW", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool EncryptFileAES([MarshalAs(UnmanagedType.LPWStr)] string Source, [MarshalAs(UnmanagedType.LPWStr)] string Destination, [MarshalAs(UnmanagedType.LPWStr)] string Password);

        [DllImport(DLL_FILE_NAME, EntryPoint = "FileCopyW", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool FileCopy([MarshalAs(UnmanagedType.LPWStr)] string OldName, [MarshalAs(UnmanagedType.LPWStr)] string NewName);

        [DllImport(DLL_FILE_NAME, EntryPoint = "FileDeleteW", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        public static extern void FileDelete([MarshalAs(UnmanagedType.LPWStr)] string fileName);

        [DllImport(DLL_FILE_NAME, EntryPoint = "FileExistsW", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool FileExists([MarshalAs(UnmanagedType.LPWStr)] string fileName);

        [DllImport(DLL_FILE_NAME, EntryPoint = "FileExtensionIsW", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool FileExtensionIs([MarshalAs(UnmanagedType.LPWStr)] string fileName, [MarshalAs(UnmanagedType.LPWStr)] string Ext);

        [DllImport(DLL_FILE_NAME, EntryPoint = "FileGetSizeW", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        public static extern int FileGetSize([MarshalAs(UnmanagedType.LPWStr)] string fileName);

        [DllImport(DLL_FILE_NAME, EntryPoint = "FileIsExeW", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool FileIsExe([MarshalAs(UnmanagedType.LPWStr)] string fileName);

        [DllImport(DLL_FILE_NAME, EntryPoint = "FileIsIconW", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool FileIsIcon([MarshalAs(UnmanagedType.LPWStr)] string fileName);

        [DllImport(DLL_FILE_NAME, EntryPoint = "FileIsImageW", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool FileIsImage([MarshalAs(UnmanagedType.LPWStr)] string fileName);

        [DllImport(DLL_FILE_NAME, EntryPoint = "FileOrFolderExistsW", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool FileOrFolderExists([MarshalAs(UnmanagedType.LPWStr)] string fileName);

        [DllImport(DLL_FILE_NAME, EntryPoint = "FileRenameW", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool FileRename([MarshalAs(UnmanagedType.LPWStr)] string OldName, [MarshalAs(UnmanagedType.LPWStr)] string NewName);

        [DllImport(DLL_FILE_NAME, EntryPoint = "FullPathW", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool FullPath([MarshalAs(UnmanagedType.LPWStr)] string fileName, StringBuilder sb);

        [DllImport(DLL_FILE_NAME, EntryPoint = "GenerateBMPW", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        public static extern void GenerateBMP([MarshalAs(UnmanagedType.LPWStr)] string fileName, [MarshalAs(UnmanagedType.LPWStr)] string Text, int Margin, int Size, int Level);

        [DllImport(DLL_FILE_NAME, EntryPoint = "GenerateAuthenticationSignatureExW", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool GenerateAuthenticationSignatureEx(int readerNumber, [MarshalAs(UnmanagedType.LPWStr)] string pinCode, byte[] dataHash, int hashSize, byte[] signature, ref int signatureSize);

        [DllImport(DLL_FILE_NAME, EntryPoint = "GenerateNonRepudiationSignatureExW", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool GenerateNonRepudiationSignatureEx(int readerNumber, [MarshalAs(UnmanagedType.LPWStr)] string pinCode, byte[] dataHash, int hashSize, byte[] signature, ref int signatureSize);

        [DllImport(DLL_FILE_NAME, EntryPoint = "NonRepudiationSignatureAlgoW", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool GenerateNonRepudiationSignatureAlgo(int readerNumber, [MarshalAs(UnmanagedType.LPWStr)] string pinCode, byte[] dataHash, int hashSize, byte[] signature, ref int signatureSize, byte algorithm);

        [DllImport(DLL_FILE_NAME, EntryPoint = "GeneratePNGW", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        public static extern void GeneratePNG([MarshalAs(UnmanagedType.LPWStr)] string fileName, [MarshalAs(UnmanagedType.LPWStr)] string Text, int Margin, int Size, int Level);

        [DllImport(DLL_FILE_NAME, EntryPoint = "GenerateQRCodeExW", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool GenerateQRCodeEx(int readerNumber, [MarshalAs(UnmanagedType.LPWStr)] string fileName);

        [DllImport(DLL_FILE_NAME, EntryPoint = "GetEncodedCertificateSize", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        public static extern int GetEncodedCertificateSize([In, Out] EIDCertificate Certificate);

        [DllImport(DLL_FILE_NAME, EntryPoint = "GetEncodedPhotoSize", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        public static extern int GetEncodedPhotoSize([In, Out] EIDPicture Photo);

        [DllImport(DLL_FILE_NAME, EntryPoint = "GetFilesCountW", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        public static extern int GetFilesCount([MarshalAs(UnmanagedType.LPWStr)] string FolderName);

        [DllImport(DLL_FILE_NAME, EntryPoint = "GetHBitmapW", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        public static extern IntPtr GetHBitmap([MarshalAs(UnmanagedType.LPWStr)] string Text, int Margin, int Size, int Level);

        [DllImport(DLL_FILE_NAME, EntryPoint = "GetISOCodeW", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool GetISOCode([MarshalAs(UnmanagedType.LPWStr)] string Nationality, StringBuilder IsoCode, int BufferSize);

        [DllImport(DLL_FILE_NAME, EntryPoint = "GetMD5", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool GetMD5(byte[] source, int sourceSize, byte[] buffer, int bufferSize);

        [DllImport(DLL_FILE_NAME, EntryPoint = "GetSHA1", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool GetSHA1(byte[] source, int sourceSize, byte[] buffer, int bufferSize);

        [DllImport(DLL_FILE_NAME, EntryPoint = "GetSHA256", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool GetSHA256(byte[] source, int sourceSize, byte[] buffer, int bufferSize);

        [DllImport(DLL_FILE_NAME, EntryPoint = "GetSHA384", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool GetSHA384(byte[] source, int sourceSize, byte[] buffer, int bufferSize);

        [DllImport(DLL_FILE_NAME, EntryPoint = "GetSHA512", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool GetSHA512(byte[] source, int sourceSize, byte[] buffer, int bufferSize);

        [DllImport(DLL_FILE_NAME, EntryPoint = "GetFileSHA1W", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool GetFileSHA1([MarshalAs(UnmanagedType.LPWStr)] string fileName, byte[] buffer, int bufferSize);

        [DllImport(DLL_FILE_NAME, EntryPoint = "GetFileSHA256W", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool GetFileSHA256([MarshalAs(UnmanagedType.LPWStr)] string fileName, byte[] buffer, int bufferSize);

        [DllImport(DLL_FILE_NAME, EntryPoint = "GetFileSHA384W", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool GetFileSHA384([MarshalAs(UnmanagedType.LPWStr)] string fileName, byte[] buffer, int bufferSize);

        [DllImport(DLL_FILE_NAME, EntryPoint = "GetFileSHA512W", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool GetFileSHA512([MarshalAs(UnmanagedType.LPWStr)] string fileName, byte[] buffer, int bufferSize);

        [DllImport(DLL_FILE_NAME, EntryPoint = "GetFileMD5W", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool GetFileMD5([MarshalAs(UnmanagedType.LPWStr)] string fileName, byte[] buffer, int bufferSize);

        [DllImport(DLL_FILE_NAME, EntryPoint = "GetReaderIndexW", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        public static extern int GetReaderIndex([MarshalAs(UnmanagedType.LPWStr)] string ReaderName);

        [DllImport(DLL_FILE_NAME, EntryPoint = "GetReaderNameW", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        public static extern int GetReaderName(int readerNumber, StringBuilder StrDest, int Count);

        [DllImport(DLL_FILE_NAME, EntryPoint = "GetReaderNameLenW", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        public static extern int GetReaderNameLen(int readerNumber);

        [DllImport(DLL_FILE_NAME, EntryPoint = "GetReadersCount", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        public static extern int GetReadersCount();

        [DllImport(DLL_FILE_NAME, EntryPoint = "GetSelectedReaderIndex", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        public static extern int GetSelectedReaderIndex();

        [DllImport(DLL_FILE_NAME, EntryPoint = "GetStartupW", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool GetStartup([MarshalAs(UnmanagedType.LPWStr)] string AppName);

        [DllImport(DLL_FILE_NAME, EntryPoint = "HibernateWindows", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool HibernateWindows();

        [DllImport(DLL_FILE_NAME, EntryPoint = "IsAnimatedGIFW", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool IsAnimatedGIF([MarshalAs(UnmanagedType.LPWStr)] string fileName);

        [DllImport(DLL_FILE_NAME, EntryPoint = "IsCardPresentEx", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool IsCardPresentEx(int readerNumber);

        [DllImport(DLL_FILE_NAME, EntryPoint = "IsConnectedToInternet", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool IsConnectedToInternet();

        [DllImport(DLL_FILE_NAME, EntryPoint = "IsDirectoryW", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool IsDirectory([MarshalAs(UnmanagedType.LPWStr)] string FolderName);

        [DllImport(DLL_FILE_NAME, EntryPoint = "IsEIDCardEx", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool IsEIDCardEx(int readerNumber);

        [DllImport(DLL_FILE_NAME, EntryPoint = "IsEngineActive", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool IsEngineActive();

        [DllImport(DLL_FILE_NAME, EntryPoint = "IsMaleW", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool IsMale([In, Out] EIDIdentity Identity);

        [DllImport(DLL_FILE_NAME, EntryPoint = "IsMediaCenter", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool IsMediaCenter();

        [DllImport(DLL_FILE_NAME, EntryPoint = "IsMetroActive", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool IsMetroActive();

        [DllImport(DLL_FILE_NAME, EntryPoint = "IsMultiTouchReady", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool IsMultiTouchReady();

        [DllImport(DLL_FILE_NAME, EntryPoint = "IsTabletPC", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool IsTabletPC();

        [DllImport(DLL_FILE_NAME, EntryPoint = "IsUnicodeFileW", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool IsUnicodeFile([MarshalAs(UnmanagedType.LPWStr)] string fileName);

        [DllImport(DLL_FILE_NAME, EntryPoint = "IsValidFileNameW", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool IsValidFileName([MarshalAs(UnmanagedType.LPWStr)] string fileName);

        [DllImport(DLL_FILE_NAME, EntryPoint = "IsValidPathNameW", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool IsValidPathName([MarshalAs(UnmanagedType.LPWStr)] string fileName);

        [DllImport(DLL_FILE_NAME, EntryPoint = "IsWindows7", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool IsWindows7();

        [DllImport(DLL_FILE_NAME, EntryPoint = "IsWindows10", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool IsWindows10();

        [DllImport(DLL_FILE_NAME, EntryPoint = "IsWindows8", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool IsWindows8();

        [DllImport(DLL_FILE_NAME, EntryPoint = "IsWindowsVista", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool IsWindowsVista();

        [DllImport(DLL_FILE_NAME, EntryPoint = "IsWindowsXP", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool IsWindowsXP();

        [DllImport(DLL_FILE_NAME, EntryPoint = "LoadCertificateW", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        public static extern void LoadCertificate([MarshalAs(UnmanagedType.LPWStr)] string fileName, [In, Out] EIDCertificate Certificate);

        [DllImport(DLL_FILE_NAME, EntryPoint = "PortAvailable", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool PortAvailable(int portNumber);

        [DllImport(DLL_FILE_NAME, EntryPoint = "GetCardSerialNumber", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool GetCardSerialNumber(int readerNumber, byte[] serialNumber, ref int serialNumberSize);

        [DllImport(DLL_FILE_NAME, EntryPoint = "ReadAddressExW", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool ReadAddressEx(int readerNumber, [In, Out] EIDAddress address);

        [DllImport(DLL_FILE_NAME, EntryPoint = "ReadIdentityExW", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool ReadIdentityEx(int readerNumber, [In, Out] EIDIdentity identity);

        [DllImport(DLL_FILE_NAME, EntryPoint = "ReadPhotoEx", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool ReadPhotoEx(int readerNumber, [In, Out] EIDPicture Photo);

        [DllImport(DLL_FILE_NAME, EntryPoint = "ReloadReadersList", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        public static extern void ReloadReadersList();

        [DllImport(DLL_FILE_NAME, EntryPoint = "AddReaderToIgnoreList", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        public static extern void AddReaderToIgnoreList([MarshalAs(UnmanagedType.LPWStr)] string readerName);

        [DllImport(DLL_FILE_NAME, EntryPoint = "RemoveCallback", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        public static extern void RemoveCallback();

        [DllImport(DLL_FILE_NAME, EntryPoint = "IgnoreServiceEvents", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        public static extern void IgnoreServiceEvents(bool value);

        [DllImport(DLL_FILE_NAME, EntryPoint = "IgnoreHardwareEvents", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        public static extern void IgnoreHardwareEvents(bool value);

        [DllImport(DLL_FILE_NAME, EntryPoint = "IgnoreUnknownCards", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        public static extern void IgnoreUnknownCards(bool value);

        [DllImport(DLL_FILE_NAME, EntryPoint = "RemoveStartupW", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        public static extern void RemoveStartup([MarshalAs(UnmanagedType.LPWStr)] string AppName);

        [DllImport(DLL_FILE_NAME, EntryPoint = "SaveCardToXmlExW", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool SaveCardToXmlEx(int readerNumber, [MarshalAs(UnmanagedType.LPWStr)] string fileName);

        [DllImport(DLL_FILE_NAME, EntryPoint = "SavePersonToCsvExW", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool SavePersonToCsvEx(int readerNumber, [MarshalAs(UnmanagedType.LPWStr)] string fileName);

        [DllImport(DLL_FILE_NAME, EntryPoint = "SaveCardToXmlExA", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi, BestFitMapping = false, ThrowOnUnmappableChar = true, ExactSpelling = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool SaveCardToXmlExAnsi(int readerNumber, [MarshalAs(UnmanagedType.LPStr)] string fileName);

        [DllImport(DLL_FILE_NAME, EntryPoint = "SavePersonToCsvExA", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi, BestFitMapping = false, ThrowOnUnmappableChar = true, ExactSpelling = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool SavePersonToCsvExAnsi(int readerNumber, [MarshalAs(UnmanagedType.LPStr)] string fileName);

        [DllImport(DLL_FILE_NAME, EntryPoint = "SavePhotoAsBitmapExW", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool SavePhotoAsBitmapEx(int readerNumber, [MarshalAs(UnmanagedType.LPWStr)] string fileName);

        [DllImport(DLL_FILE_NAME, EntryPoint = "SavePhotoAsJpegExW", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool SavePhotoAsJpegEx(int readerNumber, [MarshalAs(UnmanagedType.LPWStr)] string fileName);

        [DllImport(DLL_FILE_NAME, EntryPoint = "SelectReader", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool SelectReader(int readerNumber);

        [DllImport(DLL_FILE_NAME, EntryPoint = "SelectReaderByNameW", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool SelectReaderByName([MarshalAs(UnmanagedType.LPWStr)] string ReaderName);

        [DllImport(DLL_FILE_NAME, EntryPoint = "SetCallback", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        public static extern void SetCallback(ReaderCallbackDelegate callback, IntPtr userContext);

        [DllImport(DLL_FILE_NAME, EntryPoint = "SetStartupW", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        public static extern void SetStartup([MarshalAs(UnmanagedType.LPWStr)] string AppName, [MarshalAs(UnmanagedType.LPWStr)] string AppPath);

        [DllImport(DLL_FILE_NAME, EntryPoint = "ShellCopyFileW", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        public static extern void ShellCopyFile([MarshalAs(UnmanagedType.LPWStr)] string oldName, [MarshalAs(UnmanagedType.LPWStr)] string NewName);

        [DllImport(DLL_FILE_NAME, EntryPoint = "ShowError", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        public static extern void ShowError(int ErrorCode);

        [DllImport(DLL_FILE_NAME, EntryPoint = "ShutdownWindows", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool ShutdownWindows(int Flags);

        [DllImport(DLL_FILE_NAME, EntryPoint = "StartEngine", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool StartEngine();

        [DllImport(DLL_FILE_NAME, EntryPoint = "StopEngine", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        public static extern void StopEngine();

        [DllImport(DLL_FILE_NAME, EntryPoint = "StripFileNameW", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        public static extern void StripFileName([MarshalAs(UnmanagedType.LPWStr)] string fileName, StringBuilder sb);

        [DllImport(DLL_FILE_NAME, EntryPoint = "SuspendWindows", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool SuspendWindows();

        [DllImport(DLL_FILE_NAME, EntryPoint = "TurnMonitorOff", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        public static extern void TurnMonitorOff();

        [DllImport(DLL_FILE_NAME, EntryPoint = "TurnMonitorOn", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        public static extern void TurnMonitorOn();

        [DllImport(DLL_FILE_NAME, EntryPoint = "VerifyPinExW", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool VerifyPinEx(int readerNumber, [MarshalAs(UnmanagedType.LPWStr)] string Value);

        [DllImport(DLL_FILE_NAME, EntryPoint = "VerifySignature", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool VerifySignature([In, Out] EIDCertificate Certificate, byte[] dataHash, int hashSize, byte[] signature, int signatureSize);

        [DllImport(DLL_FILE_NAME, EntryPoint = "SaveAuthenticationCertificateExW", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        public static extern void SaveAuthenticationCertificateEx([MarshalAs(UnmanagedType.LPWStr)] string fileName, int readerNumber);

        [DllImport(DLL_FILE_NAME, EntryPoint = "SaveCaCertificateExW", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        public static extern void SaveCaCertificateEx([MarshalAs(UnmanagedType.LPWStr)] string fileName, int readerNumber);

        [DllImport(DLL_FILE_NAME, EntryPoint = "SaveNonRepudiationCertificateExW", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        public static extern void SaveNonRepudiationCertificateEx([MarshalAs(UnmanagedType.LPWStr)] string fileName, int readerNumber);

        [DllImport(DLL_FILE_NAME, EntryPoint = "SaveRootCaCertificateExW", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        public static extern void SaveRootCaCertificateEx([MarshalAs(UnmanagedType.LPWStr)] string fileName, int readerNumber);

        [DllImport(DLL_FILE_NAME, EntryPoint = "SaveRrnCertificateExW", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        public static extern void SaveRrnCertificateEx([MarshalAs(UnmanagedType.LPWStr)] string fileName, int readerNumber);

        [DllImport(DLL_FILE_NAME, EntryPoint = "SaveCardToToXMLStreamExW", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool SaveCardToToXMLStreamExW(int readerNumber, IntPtr buffer);

        [DllImport(DLL_FILE_NAME, EntryPoint = "SaveCardToToXMLStreamExA", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi, BestFitMapping = false, ThrowOnUnmappableChar = true, ExactSpelling = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool SaveCardToToXMLStreamExA(int readerNumber, IntPtr buffer);

        [DllImport(DLL_FILE_NAME, EntryPoint = "GetCardBufferSize", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        public static extern int GetCardBufferSize(IntPtr buffer);

        [DllImport(DLL_FILE_NAME, EntryPoint = "GetCardBufferA", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi, BestFitMapping = false, ThrowOnUnmappableChar = true, ExactSpelling = true)]
        public static extern void GetCardBufferA(IntPtr buffer, StringBuilder strDest, int count);

        [DllImport(DLL_FILE_NAME, EntryPoint = "GetCardBufferW", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        public static extern void GetCardBufferW(IntPtr buffer, StringBuilder strDest, int count);

        [DllImport(DLL_FILE_NAME, EntryPoint = "DeleteCardBuffer", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        public static extern void DeleteCardBuffer(IntPtr buffer);

        [DllImport(DLL_FILE_NAME, EntryPoint = "CreateCardBuffer", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        public static extern IntPtr CreateCardBuffer();

        [DllImport(DLL_FILE_NAME, EntryPoint = "SavePersonCsvToStreamW", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool SavePersonCsvToStreamW(int readerNumber, IntPtr buffer);

        [DllImport(DLL_FILE_NAME, EntryPoint = "SavePersonCsvToStreamA", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi, BestFitMapping = false, ThrowOnUnmappableChar = true, ExactSpelling = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool SavePersonCsvToStreamA(int readerNumber, IntPtr buffer);

        [DllImport(DLL_FILE_NAME, EntryPoint = "SendAPDU", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi, BestFitMapping = false, ThrowOnUnmappableChar = true, ExactSpelling = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool SendAPDU(int readerNumber, byte[] apdu, int apduLen, byte[] result, ref int len);

        [DllImport(DLL_FILE_NAME, EntryPoint = "InitializeContainer", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        public static extern IntPtr InitializeContainer();

        [DllImport(DLL_FILE_NAME, EntryPoint = "FreeContainer", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        public static extern void FreeContainer(IntPtr container);

        [DllImport(DLL_FILE_NAME, EntryPoint = "SaveContainer", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool SaveContainer(IntPtr container, [MarshalAs(UnmanagedType.LPWStr)] string fileName);

        [DllImport(DLL_FILE_NAME, EntryPoint = "VerifyContainer", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool VerifyContainer(IntPtr container, [MarshalAs(UnmanagedType.LPWStr)] string fileName);

        [DllImport(DLL_FILE_NAME, EntryPoint = "SetContainerCanonization", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool SetContainerCanonization(IntPtr container, [MarshalAs(UnmanagedType.LPWStr)] string canonization);

        [DllImport(DLL_FILE_NAME, EntryPoint = "SetContainerTimeServer", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool SetContainerTimeServer(IntPtr container, [MarshalAs(UnmanagedType.LPWStr)] string timeServer);

        [DllImport(DLL_FILE_NAME, EntryPoint = "GetContainerErrorsCount", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        public static extern int GetContainerErrorsCount(IntPtr container);

        [DllImport(DLL_FILE_NAME, EntryPoint = "GetContainerError", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool GetContainerError(IntPtr container, int index, byte[] buffer, int bufferSize);

        [DllImport(DLL_FILE_NAME, EntryPoint = "SignPdfFile", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool SignPdfFile(int readerNumber, [MarshalAs(UnmanagedType.LPWStr)] string fileName);

        [DllImport(DLL_FILE_NAME, EntryPoint = "SignPdfFileEx", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool SignPdfFileEx(IntPtr container, [MarshalAs(UnmanagedType.LPWStr)] string fileName);

        [DllImport(DLL_FILE_NAME, EntryPoint = "AddFileToContainer", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool AddFileToContainer(IntPtr container, [MarshalAs(UnmanagedType.LPStr)] string fileName);

        [DllImport(DLL_FILE_NAME, EntryPoint = "ContainerCertificate", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool ContainerCertificate(IntPtr container, [MarshalAs(UnmanagedType.LPWStr)] string fileName, [MarshalAs(UnmanagedType.LPWStr)] string password);

        [DllImport(DLL_FILE_NAME, EntryPoint = "ContainerPickCertificate", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool ContainerPickCertificate(IntPtr container);

        [DllImport(DLL_FILE_NAME, EntryPoint = "ContainerEidCertificate", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool ContainerEidCertificate(IntPtr container, int readerNumber);

        [DllImport(DLL_FILE_NAME, EntryPoint = "CardSignCMS", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool CardSignCMS(int readerNumber, byte[] data, int dataLen, byte[] signature, ref int signatureLen);

        [DllImport(DLL_FILE_NAME, EntryPoint = "CardSignCMSEx", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool CardSignCMSEx(int readerNumber, byte[] data, int dataLen, byte[] signature, ref int signatureLen, [In, Out] EIDError error);

        [DllImport(DLL_FILE_NAME, EntryPoint = "CardSignCadesT", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool CardSignCadesT(int readerNumber, byte[] data, int dataLen, byte[] signature, ref int signatureLen);

        [DllImport(DLL_FILE_NAME, EntryPoint = "CardSignCadesTEx", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool CardSignCadesTEx(int readerNumber, byte[] data, int dataLen, byte[] signature, ref int signatureLen, [In, Out] EIDError error);

        [DllImport(DLL_FILE_NAME, EntryPoint = "CardSignWithPin", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool CardSignWithPin(int readerNumber, [MarshalAs(UnmanagedType.LPWStr)] string pinCode, byte[] data, int dataLen, byte[] signature, ref int signatureLen);

        [DllImport(DLL_FILE_NAME, EntryPoint = "CardSignWithPinEx", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool CardSignWithPinEx(int readerNumber, [MarshalAs(UnmanagedType.LPWStr)] string pinCode, byte[] data, int dataLen, byte[] signature, ref int signatureLen, [In, Out] EIDError error);

        [DllImport(DLL_FILE_NAME, EntryPoint = "CertSignCMS", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool CertSignCMS(string certificate, string password, byte[] data, int dataLen, byte[] signature, ref int signatureLen);

        [DllImport(DLL_FILE_NAME, EntryPoint = "CertSignCMSEx", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool CertSignCMSEx(string certificate, string password, byte[] data, int dataLen, byte[] signature, ref int signatureLen, [In, Out] EIDError error);

        [DllImport(DLL_FILE_NAME, EntryPoint = "CertSignCadesT", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool CertSignCadesT(string certificate, string password, byte[] data, int dataLen, byte[] signature, ref int signatureLen);

        [DllImport(DLL_FILE_NAME, EntryPoint = "CertSignCadesTEx", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool CertSignCadesTEx(string certificate, string password, byte[] data, int dataLen, byte[] signature, ref int signatureLen, [In, Out] EIDError error);

        [DllImport(DLL_FILE_NAME, EntryPoint = "CertSignCMSData", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool CertSignCMSData(byte[] certificate, int certLen, string password, byte[] data, int dataLen, byte[] signature, ref int signatureLen, [In, Out] EIDError error);

        [DllImport(DLL_FILE_NAME, EntryPoint = "CertSignCadesTData", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool CertSignCadesTData(byte[] certificate, int certLen, string password, byte[] data, int dataLen, byte[] signature, ref int signatureLen, [In, Out] EIDError error);

        // System and window operations
        [DllImport(DLL_FILE_NAME, EntryPoint = "BringWindowToFront", CallingConvention = CallingConvention.StdCall)]
        public static extern void BringWindowToFront(IntPtr window);

        [DllImport(DLL_FILE_NAME, EntryPoint = "UpdateWindowPosition", CallingConvention = CallingConvention.StdCall)]
        public static extern void UpdateWindowPosition(IntPtr handle, int x, int y);

        [DllImport(DLL_FILE_NAME, EntryPoint = "AddRemoveMessageFilter", CallingConvention = CallingConvention.StdCall)]
        public static extern void AddRemoveMessageFilter(uint message, uint dwFlags);

        [DllImport(DLL_FILE_NAME, EntryPoint = "DrawLayeredWindow", CallingConvention = CallingConvention.StdCall)]
        public static extern void DrawLayeredWindow(IntPtr handle, int left, int top, int width, int height, IntPtr buffer, int colorKey, byte alpha, [MarshalAs(UnmanagedType.Bool)] bool redrawOnly);

        [DllImport(DLL_FILE_NAME, EntryPoint = "AllocateDefaultHWNDA", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
        public static extern IntPtr AllocateDefaultHWNDA();

        [DllImport(DLL_FILE_NAME, EntryPoint = "AllocateDefaultHWNDW", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        public static extern IntPtr AllocateDefaultHWNDW();

        [DllImport(DLL_FILE_NAME, EntryPoint = "AllocateHWNDA", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
        public static extern IntPtr AllocateHWNDA(IntPtr method);

        [DllImport(DLL_FILE_NAME, EntryPoint = "AllocateHWNDW", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        public static extern IntPtr AllocateHWNDW(IntPtr method);

        [DllImport(DLL_FILE_NAME, EntryPoint = "DeallocateHWNDA", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool DeallocateHWNDA(IntPtr hwnd);

        [DllImport(DLL_FILE_NAME, EntryPoint = "DeallocateHWNDW", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        [return: MarshalAs(UnmanagedType.Bool)] public static extern bool DeallocateHWNDW(IntPtr hwnd);
        [DllImport(DLL_FILE_NAME, EntryPoint = "RestoreWindowSubclassA", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
        public static extern void RestoreWindowSubclassA(IntPtr hwnd);

        [DllImport(DLL_FILE_NAME, EntryPoint = "RestoreWindowSubclassW", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        public static extern void RestoreWindowSubclassW(IntPtr hwnd);

        [DllImport(DLL_FILE_NAME, EntryPoint = "LayeredWndProcA", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
        public static extern IntPtr LayeredWndProcA(IntPtr hWnd, uint message, IntPtr wParam, IntPtr lParam);

        [DllImport(DLL_FILE_NAME, EntryPoint = "LayeredWndProcW", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        public static extern IntPtr LayeredWndProcW(IntPtr hWnd, uint message, IntPtr wParam, IntPtr lParam);

        [DllImport(DLL_FILE_NAME, EntryPoint = "GetStartupA", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool GetStartupA([MarshalAs(UnmanagedType.LPStr)] string appName);

        [DllImport(DLL_FILE_NAME, EntryPoint = "SetStartupA", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
        public static extern void SetStartupA([MarshalAs(UnmanagedType.LPStr)] string appName, [MarshalAs(UnmanagedType.LPWStr)] string appPath);

        [DllImport(DLL_FILE_NAME, EntryPoint = "RemoveStartupA", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
        public static extern void RemoveStartupA([MarshalAs(UnmanagedType.LPStr)] string appName);

        [DllImport(DLL_FILE_NAME, EntryPoint = "AllocateWindowClassA", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
        public static extern IntPtr AllocateWindowClassA([MarshalAs(UnmanagedType.LPStr)] string className);

        [DllImport(DLL_FILE_NAME, EntryPoint = "AllocateWindowClassW", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        public static extern IntPtr AllocateWindowClassW([MarshalAs(UnmanagedType.LPWStr)] string className);

        [DllImport(DLL_FILE_NAME, EntryPoint = "AllocateLayeredWindowA", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
        public static extern IntPtr AllocateLayeredWindowA([MarshalAs(UnmanagedType.LPStr)] string className);

        [DllImport(DLL_FILE_NAME, EntryPoint = "AllocateLayeredWindowW", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)] public static extern IntPtr AllocateLayeredWindowW([MarshalAs(UnmanagedType.LPWStr)] string className);

        [DllImport(DLL_FILE_NAME, EntryPoint = "MakeSoundFromFileA", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
        public static extern void MakeSoundFromFileA([MarshalAs(UnmanagedType.LPStr)] string soundName);

        [DllImport(DLL_FILE_NAME, EntryPoint = "MakeSoundFromFileW", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        public static extern void MakeSoundFromFileW([MarshalAs(UnmanagedType.LPWStr)] string soundName);

        [DllImport(DLL_FILE_NAME, EntryPoint = "MakeSoundFromResourceA", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
        public static extern void MakeSoundFromResourceA(IntPtr hModule, [MarshalAs(UnmanagedType.LPStr)] string soundName);

        [DllImport(DLL_FILE_NAME, EntryPoint = "MakeSoundFromResourceW", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        public static extern void MakeSoundFromResourceW(IntPtr hModule, [MarshalAs(UnmanagedType.LPWStr)] string soundName);

        [DllImport(DLL_FILE_NAME, EntryPoint = "fpreset", CallingConvention = CallingConvention.Cdecl)]
        public static extern void fpreset();

        // System information
        [DllImport(DLL_FILE_NAME, EntryPoint = "IsWindows11", CallingConvention = CallingConvention.StdCall)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool IsWindows11();

        [DllImport(DLL_FILE_NAME, EntryPoint = "IsWindowsXPSP2", CallingConvention = CallingConvention.StdCall)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool IsWindowsXPSP2();

        [DllImport(DLL_FILE_NAME, EntryPoint = "IsNativeWin64", CallingConvention = CallingConvention.StdCall)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool IsNativeWin64();

        [DllImport(DLL_FILE_NAME, EntryPoint = "IsRemoteSession", CallingConvention = CallingConvention.StdCall)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool IsRemoteSession();

        [DllImport(DLL_FILE_NAME, EntryPoint = "IsCitrixSession", CallingConvention = CallingConvention.StdCall)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool IsCitrixSession();

        [DllImport(DLL_FILE_NAME, EntryPoint = "IsWow64", CallingConvention = CallingConvention.StdCall)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool IsWow64();

        [DllImport(DLL_FILE_NAME, EntryPoint = "CurrentIPAddressA", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
        public static extern void CurrentIPAddressA(StringBuilder address, uint len);

        // File operations
        [DllImport(DLL_FILE_NAME, EntryPoint = "AllocateBuffer", CallingConvention = CallingConvention.StdCall)]
        public static extern IntPtr AllocateBuffer(int bufferSize);

        [DllImport(DLL_FILE_NAME, EntryPoint = "DeallocateBuffer", CallingConvention = CallingConvention.StdCall)]
        public static extern void DeallocateBuffer(IntPtr buffer);

        // Encryption and ANSI file operations
        [DllImport(DLL_FILE_NAME, EntryPoint = "CardDecryptFileA", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool CardDecryptFileA([MarshalAs(UnmanagedType.LPStr)] string source, [MarshalAs(UnmanagedType.LPStr)] string destination);

        [DllImport(DLL_FILE_NAME, EntryPoint = "CardEncryptFileA", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool CardEncryptFileA([MarshalAs(UnmanagedType.LPStr)] string source, [MarshalAs(UnmanagedType.LPStr)] string destination);

        [DllImport(DLL_FILE_NAME, EntryPoint = "CheckSHA256", CallingConvention = CallingConvention.StdCall)]
        [return: MarshalAs(UnmanagedType.Bool)] public static extern bool CheckSHA256(byte[] source, int sourceSize, byte[] buffer, int bufferSize);

        [DllImport(DLL_FILE_NAME, EntryPoint = "DecryptFileAESA", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool DecryptFileAESA([MarshalAs(UnmanagedType.LPStr)] string source, [MarshalAs(UnmanagedType.LPStr)] string destination, [MarshalAs(UnmanagedType.LPStr)] string password);

        [DllImport(DLL_FILE_NAME, EntryPoint = "EncryptFileAESA", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool EncryptFileAESA([MarshalAs(UnmanagedType.LPStr)] string source, [MarshalAs(UnmanagedType.LPStr)] string destination, [MarshalAs(UnmanagedType.LPStr)] string password);

        [DllImport(DLL_FILE_NAME, EntryPoint = "GetFileMD5A", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool GetFileMD5A([MarshalAs(UnmanagedType.LPStr)] string fileName, byte[] buffer, int bufferSize);

        [DllImport(DLL_FILE_NAME, EntryPoint = "GetFileSHA1A", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool GetFileSHA1A([MarshalAs(UnmanagedType.LPStr)] string fileName, byte[] buffer, int bufferSize);

        [DllImport(DLL_FILE_NAME, EntryPoint = "GetFileSHA256A", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool GetFileSHA256A([MarshalAs(UnmanagedType.LPStr)] string fileName, byte[] buffer, int bufferSize);

        [DllImport(DLL_FILE_NAME, EntryPoint = "GetFileSHA384A", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool GetFileSHA384A([MarshalAs(UnmanagedType.LPStr)] string fileName, byte[] buffer, int bufferSize);

        [DllImport(DLL_FILE_NAME, EntryPoint = "GetFileSHA512A", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool GetFileSHA512A([MarshalAs(UnmanagedType.LPStr)] string fileName, byte[] buffer, int bufferSize);

        [DllImport(DLL_FILE_NAME, EntryPoint = "NonRepudiationSignatureAlgoA", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool NonRepudiationSignatureAlgoA(int readerNumber, [MarshalAs(UnmanagedType.LPStr)] string pinCode, byte[] dataHash, int hashSize, byte[] signature, ref uint signatureSize, byte algorithm);


        [DllImport(DLL_FILE_NAME, EntryPoint = "WriteBufferToFileA", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
        public static extern void WriteBufferToFileA([MarshalAs(UnmanagedType.LPStr)] string fileName, byte[] buffer, int bufferSize);

        [DllImport(DLL_FILE_NAME, EntryPoint = "WriteBufferToFileW", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        public static extern void WriteBufferToFileW([MarshalAs(UnmanagedType.LPWStr)] string fileName, byte[] buffer, int bufferSize);

        [DllImport(DLL_FILE_NAME, EntryPoint = "ReadBufferFromFileA", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
        public static extern void ReadBufferFromFileA([MarshalAs(UnmanagedType.LPStr)] string fileName, byte[] buffer, int bufferSize);

        [DllImport(DLL_FILE_NAME, EntryPoint = "ReadBufferFromFileW", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        public static extern void ReadBufferFromFileW([MarshalAs(UnmanagedType.LPWStr)] string fileName, byte[] buffer, int bufferSize);

        [DllImport(DLL_FILE_NAME, EntryPoint = "CreateUnicodeFileA", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
        public static extern void CreateUnicodeFileA([MarshalAs(UnmanagedType.LPStr)] string fileName);

        [DllImport(DLL_FILE_NAME, EntryPoint = "IsUnicodeFileA", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool IsUnicodeFileA([MarshalAs(UnmanagedType.LPStr)] string fileName);

        [DllImport(DLL_FILE_NAME, EntryPoint = "DeleteToRecycleBinA", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
        public static extern void DeleteToRecycleBinA([MarshalAs(UnmanagedType.LPStr)] string fileName, [MarshalAs(UnmanagedType.Bool)] bool silent);

        [DllImport(DLL_FILE_NAME, EntryPoint = "ShellCopyFileA", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
        public static extern void ShellCopyFileA([MarshalAs(UnmanagedType.LPStr)] string oldName, [MarshalAs(UnmanagedType.LPStr)] string newName);

        [DllImport(DLL_FILE_NAME, EntryPoint = "FileGetSizeA", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
        public static extern uint FileGetSizeA([MarshalAs(UnmanagedType.LPStr)] string fileName);

        [DllImport(DLL_FILE_NAME, EntryPoint = "FileExistsA", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool FileExistsA([MarshalAs(UnmanagedType.LPStr)] string fileName);

        [DllImport(DLL_FILE_NAME, EntryPoint = "FileExtensionIsA", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool FileExtensionIsA([MarshalAs(UnmanagedType.LPStr)] string fileName, [MarshalAs(UnmanagedType.LPStr)] string ext);

        [DllImport(DLL_FILE_NAME, EntryPoint = "FileIsImageA", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool FileIsImageA([MarshalAs(UnmanagedType.LPStr)] string fileName);

        [DllImport(DLL_FILE_NAME, EntryPoint = "FileDeleteA", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
        public static extern void FileDeleteA([MarshalAs(UnmanagedType.LPStr)] string fileName);

        [DllImport(DLL_FILE_NAME, EntryPoint = "ClearFileAttributesA", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
        public static extern void ClearFileAttributesA([MarshalAs(UnmanagedType.LPStr)] string fileName);

        [DllImport(DLL_FILE_NAME, EntryPoint = "FileCreateRewriteA", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
        public static extern IntPtr FileCreateRewriteA([MarshalAs(UnmanagedType.LPStr)] string fileName);

        [DllImport(DLL_FILE_NAME, EntryPoint = "FileCreateRewriteW", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        public static extern IntPtr FileCreateRewriteW([MarshalAs(UnmanagedType.LPWStr)] string fileName);

        [DllImport(DLL_FILE_NAME, EntryPoint = "FileCloseA", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
        public static extern void FileCloseA(IntPtr handle);

        [DllImport(DLL_FILE_NAME, EntryPoint = "FileCloseW", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        public static extern void FileCloseW(IntPtr handle);

        [DllImport(DLL_FILE_NAME, EntryPoint = "FileWriteA", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
        public static extern void FileWriteA(IntPtr handle, [MarshalAs(UnmanagedType.LPStr)] string text);

        [DllImport(DLL_FILE_NAME, EntryPoint = "FileWriteW", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        public static extern void FileWriteW(IntPtr handle, [MarshalAs(UnmanagedType.LPWStr)] string text);

        [DllImport(DLL_FILE_NAME, EntryPoint = "FileWriteCharA", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
        public static extern void FileWriteCharA(IntPtr handle, char text);

        [DllImport(DLL_FILE_NAME, EntryPoint = "FileWriteCharW", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        public static extern void FileWriteCharW(IntPtr handle, char text);

        [DllImport(DLL_FILE_NAME, EntryPoint = "FileWriteNewLineA", CallingConvention = CallingConvention.StdCall)]
        public static extern void FileWriteNewLineA(IntPtr handle);

        [DllImport(DLL_FILE_NAME, EntryPoint = "FileWriteNewLineW", CallingConvention = CallingConvention.StdCall)]
        public static extern void FileWriteNewLineW(IntPtr handle);

        [DllImport(DLL_FILE_NAME, EntryPoint = "IsAnimatedGIFA", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool IsAnimatedGIFA([MarshalAs(UnmanagedType.LPStr)] string fileName);

        [DllImport(DLL_FILE_NAME, EntryPoint = "FileRenameA", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool FileRenameA([MarshalAs(UnmanagedType.LPStr)] string oldName, [MarshalAs(UnmanagedType.LPStr)] string newName);

        [DllImport(DLL_FILE_NAME, EntryPoint = "StripFileNameA", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
        public static extern void StripFileNameA([MarshalAs(UnmanagedType.LPStr)] string fileName, StringBuilder fullName);

        [DllImport(DLL_FILE_NAME, EntryPoint = "FileCopyA", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool FileCopyA([MarshalAs(UnmanagedType.LPStr)] string oldName, [MarshalAs(UnmanagedType.LPStr)] string newName);

        [DllImport(DLL_FILE_NAME, EntryPoint = "FullPathA", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool FullPathA([MarshalAs(UnmanagedType.LPStr)] string fileName, StringBuilder fullName);

        [DllImport(DLL_FILE_NAME, EntryPoint = "FileOrFolderExistsA", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool FileOrFolderExistsA([MarshalAs(UnmanagedType.LPStr)] string fileName);

        [DllImport(DLL_FILE_NAME, EntryPoint = "DirectoryExistsA", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool DirectoryExistsA([MarshalAs(UnmanagedType.LPStr)] string fileName);

        [DllImport(DLL_FILE_NAME, EntryPoint = "IsDirectoryA", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool IsDirectoryA([MarshalAs(UnmanagedType.LPStr)] string folderName);

        [DllImport(DLL_FILE_NAME, EntryPoint = "FileIsExeA", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool FileIsExeA([MarshalAs(UnmanagedType.LPStr)] string fileName);

        [DllImport(DLL_FILE_NAME, EntryPoint = "FileIsIconA", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool FileIsIconA([MarshalAs(UnmanagedType.LPStr)] string fileName);

        [DllImport(DLL_FILE_NAME, EntryPoint = "IsValidFileNameA", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool IsValidFileNameA([MarshalAs(UnmanagedType.LPStr)] string fileName);

        [DllImport(DLL_FILE_NAME, EntryPoint = "IsValidPathNameA", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool IsValidPathNameA([MarshalAs(UnmanagedType.LPStr)] string fileName);

        [DllImport(DLL_FILE_NAME, EntryPoint = "GetFilesCountA", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
        [return: MarshalAs(UnmanagedType.I4)]
        public static extern int GetFilesCountA([MarshalAs(UnmanagedType.LPStr)] string folderName);

        // QR, graphics and image operations
        [DllImport(DLL_FILE_NAME, EntryPoint = "GenerateBMPA", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
        public static extern void GenerateBMPA([MarshalAs(UnmanagedType.LPStr)] string fileName, [MarshalAs(UnmanagedType.LPStr)] string text, int margin, int size, int level);

        [DllImport(DLL_FILE_NAME, EntryPoint = "GeneratePNGA", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
        public static extern void GeneratePNGA([MarshalAs(UnmanagedType.LPStr)] string fileName, [MarshalAs(UnmanagedType.LPStr)] string text, int margin, int size, int level);

        [DllImport(DLL_FILE_NAME, EntryPoint = "GetHBitmapA", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
        [return: MarshalAs(UnmanagedType.SysInt)]
        public static extern IntPtr GetHBitmapA([MarshalAs(UnmanagedType.LPStr)] string text, int margin, int size, int level);

        [DllImport(DLL_FILE_NAME, EntryPoint = "GetPNGA", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
        public static extern void GetPNGA([MarshalAs(UnmanagedType.LPStr)] string text, int margin, int size, int level, ref int bufferSize, out IntPtr buffer);

        [DllImport(DLL_FILE_NAME, EntryPoint = "GetPNGW", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)] 
        public static extern void GetPNGW([MarshalAs(UnmanagedType.LPWStr)] string text, int margin, int size, int level, ref int bufferSize, out IntPtr buffer);

        [DllImport(DLL_FILE_NAME, EntryPoint = "DestroyImageBuffer", CallingConvention = CallingConvention.StdCall)] 
        public static extern void DestroyImageBuffer(IntPtr buffer);

        [DllImport(DLL_FILE_NAME, EntryPoint = "GenerateQRCodeA", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
        [return: MarshalAs(UnmanagedType.Bool)] 
        public static extern bool GenerateQRCodeA([MarshalAs(UnmanagedType.LPStr)] string fileName);

        [DllImport(DLL_FILE_NAME, EntryPoint = "GenerateQRCodeW", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        [return: MarshalAs(UnmanagedType.Bool)] 
        public static extern bool GenerateQRCodeW([MarshalAs(UnmanagedType.LPWStr)] string fileName);

        [DllImport(DLL_FILE_NAME, EntryPoint = "GenerateQRCodeExA", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
        [return: MarshalAs(UnmanagedType.Bool)] 
        public static extern bool GenerateQRCodeExA(int readerNumber, [MarshalAs(UnmanagedType.LPStr)] string fileName);

        [DllImport(DLL_FILE_NAME, EntryPoint = "DpiY", CallingConvention = CallingConvention.StdCall)] 
        public static extern int DpiY();

        [DllImport(DLL_FILE_NAME, EntryPoint = "EmToPixels", CallingConvention = CallingConvention.StdCall)] 
        public static extern int EmToPixels(int em);

        [DllImport(DLL_FILE_NAME, EntryPoint = "PointsToPixels", CallingConvention = CallingConvention.StdCall)] 
        public static extern int PointsToPixels(int points);

        [DllImport(DLL_FILE_NAME, EntryPoint = "GetTextSize", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)] 
        public static extern SIZE GetTextSize([MarshalAs(UnmanagedType.LPWStr)] string text, IntPtr hFont, uint flags);

        [DllImport(DLL_FILE_NAME, EntryPoint = "GetTextSizeEx", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)] 
        public static extern SIZE GetTextSizeEx([MarshalAs(UnmanagedType.LPWStr)] string text, IntPtr hFont, uint proposedWidth, uint flags, [MarshalAs(UnmanagedType.Bool)] bool margins);

        [DllImport(DLL_FILE_NAME, EntryPoint = "GetTextLineSize", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)] 
        public static extern SIZE GetTextLineSize([MarshalAs(UnmanagedType.LPWStr)] string text, IntPtr hFont);

        [DllImport(DLL_FILE_NAME, EntryPoint = "CreateWindowsFont", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)] 
        public static extern IntPtr CreateWindowsFont([MarshalAs(UnmanagedType.LPWStr)] string fontFamily, int size, int fontStyle, int fontQuality);

        [DllImport(DLL_FILE_NAME, EntryPoint = "CloneFont", CallingConvention = CallingConvention.StdCall)] 
        public static extern IntPtr CloneFont(IntPtr hFont);

        [DllImport(DLL_FILE_NAME, EntryPoint = "DestroyFont", CallingConvention = CallingConvention.StdCall)] 
        public static extern void DestroyFont(IntPtr hFont);

        [DllImport(DLL_FILE_NAME, EntryPoint = "MakeCompatibleBitmap", CallingConvention = CallingConvention.StdCall)] 
        public static extern IntPtr MakeCompatibleBitmap(IntPtr source, int width, int height);

        [DllImport(DLL_FILE_NAME, EntryPoint = "CreateNativeBitmap", CallingConvention = CallingConvention.StdCall)] 
        public static extern IntPtr CreateNativeBitmap(int width, int height, out IntPtr bits);

        [DllImport(DLL_FILE_NAME, EntryPoint = "LoadBitmapPNG", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)] 
        public static extern IntPtr LoadBitmapPNG([MarshalAs(UnmanagedType.LPWStr)] string fileName, ref int width, ref int height, out IntPtr bits);

        [DllImport(DLL_FILE_NAME, EntryPoint = "LoadBitmapJPG", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)] 
        public static extern IntPtr LoadBitmapJPG([MarshalAs(UnmanagedType.LPWStr)] string fileName, ref int width, ref int height, out IntPtr bits);

        [DllImport(DLL_FILE_NAME, EntryPoint = "LoadPNGResource", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        public static extern IntPtr LoadPNGResource(IntPtr handle, [MarshalAs(UnmanagedType.LPWStr)] string name, ref int width, ref int height, out IntPtr bits);

        [DllImport(DLL_FILE_NAME, EntryPoint = "DrawTextDirect", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)] 
        public static extern void DrawTextDirect(IntPtr hDC, [MarshalAs(UnmanagedType.LPWStr)] string text, IntPtr hFont, int color, int left, int top);

        [DllImport(DLL_FILE_NAME, EntryPoint = "DrawTextDirectEx", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)] 
        public static extern void DrawTextDirectEx(IntPtr hDC, [MarshalAs(UnmanagedType.LPWStr)] string text, IntPtr hFont, int color, int background, int left, int top);

        [DllImport(DLL_FILE_NAME, EntryPoint = "DrawAlphaText", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)] 
        public static extern void DrawAlphaText(IntPtr hDC, [MarshalAs(UnmanagedType.LPWStr)] string text, IntPtr hFont, int color, int width, int height, uint flags);

        [DllImport(DLL_FILE_NAME, EntryPoint = "DrawAlphaTextRect", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)] 
        public static extern void DrawAlphaTextRect(IntPtr hDC, [MarshalAs(UnmanagedType.LPWStr)] string text, IntPtr hFont, int color, IntPtr lpRect, uint flags);

        [DllImport(DLL_FILE_NAME, EntryPoint = "DrawTextLine", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)] 
        public static extern void DrawTextLine(IntPtr hDC, [MarshalAs(UnmanagedType.LPWStr)] string text, IntPtr hFont, int color, int left, int top);

        [DllImport(DLL_FILE_NAME, EntryPoint = "DrawTextOutline", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)] 
        public static extern void DrawTextOutline(IntPtr hDC, [MarshalAs(UnmanagedType.LPWStr)] string text, IntPtr hFont, int foreColor, int backColor, int left, int top);

        [DllImport(DLL_FILE_NAME, EntryPoint = "DrawTextGlow", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)] 
        public static extern void DrawTextGlow(IntPtr hDC, [MarshalAs(UnmanagedType.LPWStr)] string text, IntPtr hFont, int foreColor, int left, int top);

        [DllImport(DLL_FILE_NAME, EntryPoint = "DrawTextRect", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)] 
        public static extern void DrawTextRect(IntPtr hDC, [MarshalAs(UnmanagedType.LPWStr)] string text, IntPtr hFont, int color, int background, IntPtr lpRect, uint flags);

        [DllImport(DLL_FILE_NAME, EntryPoint = "DrawNativeBitmap", CallingConvention = CallingConvention.StdCall)] 
        public static extern void DrawNativeBitmap(IntPtr src, IntPtr dst, int width, int height);

        [DllImport(DLL_FILE_NAME, EntryPoint = "StretchNativeBitmap", CallingConvention = CallingConvention.StdCall)]
        [return: MarshalAs(UnmanagedType.Bool)] 
        public static extern bool StretchNativeBitmap(IntPtr src, IntPtr dst, int srcWidth, int srcHeight, int dstWidth, int dstHeight);

        [DllImport(DLL_FILE_NAME, EntryPoint = "AlphaBlendBitmap", CallingConvention = CallingConvention.StdCall)] 
        public static extern void AlphaBlendBitmap(IntPtr src, IntPtr hdc, int left, int top, int width, int height, int alpha);

        [DllImport(DLL_FILE_NAME, EntryPoint = "AlphaBlendNative", CallingConvention = CallingConvention.StdCall)] 
        public static extern void AlphaBlendNative(IntPtr hdcDest, int xDest, int yDest, int wDest, int hDest, IntPtr hdcSrc, int xSrc, int ySrc, int wSrc, int hSrc, byte alpha);

        [DllImport(DLL_FILE_NAME, EntryPoint = "CopyNativeBitmap", CallingConvention = CallingConvention.StdCall)] 
        public static extern void CopyNativeBitmap(IntPtr src, IntPtr dstDC, int width, int height, int left, int top);

        // Engine and card operations
        [DllImport(DLL_FILE_NAME, EntryPoint = "ActivateCard", CallingConvention = CallingConvention.StdCall)]
        [return: MarshalAs(UnmanagedType.Bool)] 
        public static extern bool ActivateCard();

        [DllImport(DLL_FILE_NAME, EntryPoint = "DeactivateCard", CallingConvention = CallingConvention.StdCall)] 
        public static extern void DeactivateCard();

        [DllImport(DLL_FILE_NAME, EntryPoint = "SetMWCompatibility", CallingConvention = CallingConvention.StdCall)] 
        public static extern void SetMWCompatibility();

        [DllImport(DLL_FILE_NAME, EntryPoint = "SetSupportSIS", CallingConvention = CallingConvention.StdCall)] 
        public static extern void SetSupportSIS([MarshalAs(UnmanagedType.Bool)] bool value);

        [DllImport(DLL_FILE_NAME, EntryPoint = "GetSupportSIS", CallingConvention = CallingConvention.StdCall)]
        [return: MarshalAs(UnmanagedType.Bool)] 
        public static extern bool GetSupportSIS();

        [DllImport(DLL_FILE_NAME, EntryPoint = "IsCardPresent", CallingConvention = CallingConvention.StdCall)]
        [return: MarshalAs(UnmanagedType.Bool)] 
        public static extern bool IsCardPresent();

        [DllImport(DLL_FILE_NAME, EntryPoint = "IsCardActivated", CallingConvention = CallingConvention.StdCall)]
        [return: MarshalAs(UnmanagedType.Bool)] 
        public static extern bool IsCardActivated();

        [DllImport(DLL_FILE_NAME, EntryPoint = "IsCardStillInserted", CallingConvention = CallingConvention.StdCall)]
        [return: MarshalAs(UnmanagedType.Bool)] 
        public static extern bool IsCardStillInserted();

        [DllImport(DLL_FILE_NAME, EntryPoint = "IsEIDCard", CallingConvention = CallingConvention.StdCall)]
        [return: MarshalAs(UnmanagedType.Bool)] 
        public static extern bool IsEIDCard();

        [DllImport(DLL_FILE_NAME, EntryPoint = "IsSISCard", CallingConvention = CallingConvention.StdCall)]
        [return: MarshalAs(UnmanagedType.Bool)] 
        public static extern bool IsSISCard();

        [DllImport(DLL_FILE_NAME, EntryPoint = "IsSISCardEx", CallingConvention = CallingConvention.StdCall)]
        [return: MarshalAs(UnmanagedType.Bool)] 
        public static extern bool IsSISCardEx(int readerNumber);

        // Card data, certificates and signatures
        [DllImport(DLL_FILE_NAME, EntryPoint = "CanUseRepudiationCertificate", CallingConvention = CallingConvention.StdCall)]
        [return: MarshalAs(UnmanagedType.Bool)] 
        public static extern bool CanUseRepudiationCertificate(int readerNumber);

        [DllImport(DLL_FILE_NAME, EntryPoint = "IsCertificateRevoked", CallingConvention = CallingConvention.StdCall)]
        [return: MarshalAs(UnmanagedType.Bool)] 
        public static extern bool IsCertificateRevoked([In, Out] EIDCertificate certificate);

        [DllImport(DLL_FILE_NAME, EntryPoint = "IsCertificateExpired", CallingConvention = CallingConvention.StdCall)]
        [return: MarshalAs(UnmanagedType.Bool)] 
        public static extern bool IsCertificateExpired([In, Out] EIDCertificate certificate);

        [DllImport(DLL_FILE_NAME, EntryPoint = "ReadAddressA", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
        [return: MarshalAs(UnmanagedType.Bool)] 
        public static extern bool ReadAddressA([In, Out] EIDAddress address);

        [DllImport(DLL_FILE_NAME, EntryPoint = "ReadAddressW", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        [return: MarshalAs(UnmanagedType.Bool)] 
        public static extern bool ReadAddressW([In, Out] EIDAddress address);

        [DllImport(DLL_FILE_NAME, EntryPoint = "ReadAddressExA", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
        [return: MarshalAs(UnmanagedType.Bool)] 
        public static extern bool ReadAddressExA(int readerNumber, [In, Out] EIDAddress address);

        [DllImport(DLL_FILE_NAME, EntryPoint = "ReadIdentityA", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
        [return: MarshalAs(UnmanagedType.Bool)] public static extern bool ReadIdentityA([In, Out] EIDIdentity identity);

        [DllImport(DLL_FILE_NAME, EntryPoint = "ReadIdentityW", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        [return: MarshalAs(UnmanagedType.Bool)] public static extern bool ReadIdentityW([In, Out] EIDIdentity identity);

        [DllImport(DLL_FILE_NAME, EntryPoint = "ReadIdentityExA", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
        [return: MarshalAs(UnmanagedType.Bool)] public static extern bool ReadIdentityExA(int readerNumber, [In, Out] EIDIdentity identity);

        [DllImport(DLL_FILE_NAME, EntryPoint = "LoadAddressA", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)] 
        public static extern void LoadAddressA([MarshalAs(UnmanagedType.LPStr)] string fileName, [In, Out] EIDAddress address);

        [DllImport(DLL_FILE_NAME, EntryPoint = "LoadAddressW", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)] 
        public static extern void LoadAddressW([MarshalAs(UnmanagedType.LPWStr)] string fileName, [In, Out] EIDAddress address);

        [DllImport(DLL_FILE_NAME, EntryPoint = "LoadIdentityA", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)] 
        public static extern void LoadIdentityA([MarshalAs(UnmanagedType.LPStr)] string fileName, [In, Out] EIDIdentity identity);

        [DllImport(DLL_FILE_NAME, EntryPoint = "LoadIdentityW", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)] 
        public static extern void LoadIdentityW([MarshalAs(UnmanagedType.LPWStr)] string fileName, [In, Out] EIDIdentity identity);

        [DllImport(DLL_FILE_NAME, EntryPoint = "LoadCertificateA", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)] 
        public static extern void LoadCertificateA([MarshalAs(UnmanagedType.LPStr)] string fileName, [In, Out] EIDCertificate certificate);

        [DllImport(DLL_FILE_NAME, EntryPoint = "LoadPhotoA", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)] 
        public static extern void LoadPhotoA([In, Out] EIDPicture photo, [MarshalAs(UnmanagedType.LPStr)] string fileName);

        [DllImport(DLL_FILE_NAME, EntryPoint = "ReadPhoto", CallingConvention = CallingConvention.StdCall)]
        [return: MarshalAs(UnmanagedType.Bool)] 
        public static extern bool ReadPhoto([In, Out] EIDPicture photo);

        [DllImport(DLL_FILE_NAME, EntryPoint = "ReadPhotoAsBitmap", CallingConvention = CallingConvention.StdCall)] 
        public static extern IntPtr ReadPhotoAsBitmap();

        [DllImport(DLL_FILE_NAME, EntryPoint = "ReadPhotoAsBitmapEx", CallingConvention = CallingConvention.StdCall)] 
        public static extern IntPtr ReadPhotoAsBitmapEx(int readerNumber);

        [DllImport(DLL_FILE_NAME, EntryPoint = "ReadAuthenticationCertificateEx", CallingConvention = CallingConvention.StdCall)]
        [return: MarshalAs(UnmanagedType.Bool)] 
        public static extern bool ReadAuthenticationCertificateEx(int readerNumber, [In, Out] EIDCertificate certificate);

        [DllImport(DLL_FILE_NAME, EntryPoint = "ReadNonRepudiationCertificateEx", CallingConvention = CallingConvention.StdCall)]
        [return: MarshalAs(UnmanagedType.Bool)] 
        public static extern bool ReadNonRepudiationCertificateEx(int readerNumber, [In, Out] EIDCertificate certificate);

        [DllImport(DLL_FILE_NAME, EntryPoint = "ReadCaCertificateEx", CallingConvention = CallingConvention.StdCall)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool ReadCaCertificateEx(int readerNumber, [In, Out] EIDCertificate certificate);

        [DllImport(DLL_FILE_NAME, EntryPoint = "ReadRootCaCertificateEx", CallingConvention = CallingConvention.StdCall)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool ReadRootCaCertificateEx(int readerNumber, [In, Out] EIDCertificate certificate);

        [DllImport(DLL_FILE_NAME, EntryPoint = "ReadRrnCertificateEx", CallingConvention = CallingConvention.StdCall)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool ReadRrnCertificateEx(int readerNumber, [In, Out] EIDCertificate certificate);

        [DllImport(DLL_FILE_NAME, EntryPoint = "IsFemaleA", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool IsFemaleA([In, Out] EIDIdentity identity);

        [DllImport(DLL_FILE_NAME, EntryPoint = "IsFemaleW", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool IsFemaleW([In, Out] EIDIdentity identity);

        [DllImport(DLL_FILE_NAME, EntryPoint = "IsMaleA", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool IsMaleA([In, Out] EIDIdentity identity);

        [DllImport(DLL_FILE_NAME, EntryPoint = "ReadSISCardA", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool ReadSISCardA(IntPtr identity);

        [DllImport(DLL_FILE_NAME, EntryPoint = "ReadSISCardW", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool ReadSISCardW(IntPtr identity);

        [DllImport(DLL_FILE_NAME, EntryPoint = "ReadSISCardExA", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool ReadSISCardExA(int readerNumber, IntPtr identity);

        [DllImport(DLL_FILE_NAME, EntryPoint = "ReadSISCardExW", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool ReadSISCardExW(int readerNumber, IntPtr identity);

        [DllImport(DLL_FILE_NAME, EntryPoint = "GenerateAuthenticationSignatureW", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool GenerateAuthenticationSignatureW([MarshalAs(UnmanagedType.LPWStr)] string pinCode, byte[] dataHash, int hashSize, byte[] signature, ref int signatureSize);

        [DllImport(DLL_FILE_NAME, EntryPoint = "GenerateAuthenticationSignatureA", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool GenerateAuthenticationSignatureA([MarshalAs(UnmanagedType.LPStr)] string pinCode, byte[] dataHash, int hashSize, byte[] signature, ref int signatureSize);

        [DllImport(DLL_FILE_NAME, EntryPoint = "GenerateAuthenticationSignatureExA", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool GenerateAuthenticationSignatureExA(int readerNumber, [MarshalAs(UnmanagedType.LPStr)] string pinCode, byte[] dataHash, int hashSize, byte[] signature, ref int signatureSize);

        [DllImport(DLL_FILE_NAME, EntryPoint = "GenerateNonRepudiationSignatureW", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool GenerateNonRepudiationSignatureW([MarshalAs(UnmanagedType.LPWStr)] string pinCode, byte[] dataHash, int hashSize, byte[] signature, ref int signatureSize);

        [DllImport(DLL_FILE_NAME, EntryPoint = "GenerateNonRepudiationSignatureA", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool GenerateNonRepudiationSignatureA([MarshalAs(UnmanagedType.LPStr)] string pinCode, byte[] dataHash, int hashSize, byte[] signature, ref int signatureSize);

        [DllImport(DLL_FILE_NAME, EntryPoint = "GenerateNonRepudiationSignatureExA", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool GenerateNonRepudiationSignatureExA(int readerNumber, [MarshalAs(UnmanagedType.LPStr)] string pinCode, byte[] dataHash, int hashSize, byte[] signature, ref int signatureSize);

        [DllImport(DLL_FILE_NAME, EntryPoint = "VerifyPinA", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool VerifyPinA([MarshalAs(UnmanagedType.LPStr)] string value);

        [DllImport(DLL_FILE_NAME, EntryPoint = "VerifyPinW", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool VerifyPinW([MarshalAs(UnmanagedType.LPWStr)] string value);

        [DllImport(DLL_FILE_NAME, EntryPoint = "VerifyPinExA", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool VerifyPinExA(int readerNumber, [MarshalAs(UnmanagedType.LPStr)] string value);

        [DllImport(DLL_FILE_NAME, EntryPoint = "SaveAddressA", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
        public static extern void SaveAddressA([MarshalAs(UnmanagedType.LPStr)] string fileName);

        [DllImport(DLL_FILE_NAME, EntryPoint = "SaveAddressW", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        public static extern void SaveAddressW([MarshalAs(UnmanagedType.LPWStr)] string fileName);

        [DllImport(DLL_FILE_NAME, EntryPoint = "SaveIdentityA", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
        public static extern void SaveIdentityA([MarshalAs(UnmanagedType.LPStr)] string fileName);

        [DllImport(DLL_FILE_NAME, EntryPoint = "SaveIdentityW", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        public static extern void SaveIdentityW([MarshalAs(UnmanagedType.LPWStr)] string fileName);

        [DllImport(DLL_FILE_NAME, EntryPoint = "SaveAuthenticationCertificateA", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
        public static extern void SaveAuthenticationCertificateA([MarshalAs(UnmanagedType.LPStr)] string fileName);

        [DllImport(DLL_FILE_NAME, EntryPoint = "SaveAuthenticationCertificateW", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        public static extern void SaveAuthenticationCertificateW([MarshalAs(UnmanagedType.LPWStr)] string fileName);

        [DllImport(DLL_FILE_NAME, EntryPoint = "SaveNonRepudiationCertificateA", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
        public static extern void SaveNonRepudiationCertificateA([MarshalAs(UnmanagedType.LPStr)] string fileName);

        [DllImport(DLL_FILE_NAME, EntryPoint = "SaveNonRepudiationCertificateW", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        public static extern void SaveNonRepudiationCertificateW([MarshalAs(UnmanagedType.LPWStr)] string fileName);

        [DllImport(DLL_FILE_NAME, EntryPoint = "SaveCaCertificateA", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
        public static extern void SaveCaCertificateA([MarshalAs(UnmanagedType.LPStr)] string fileName);

        [DllImport(DLL_FILE_NAME, EntryPoint = "SaveCaCertificateW", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        public static extern void SaveCaCertificateW([MarshalAs(UnmanagedType.LPWStr)] string fileName);

        [DllImport(DLL_FILE_NAME, EntryPoint = "SaveRootCaCertificateA", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
        public static extern void SaveRootCaCertificateA([MarshalAs(UnmanagedType.LPStr)] string fileName);

        [DllImport(DLL_FILE_NAME, EntryPoint = "SaveRootCaCertificateW", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        public static extern void SaveRootCaCertificateW([MarshalAs(UnmanagedType.LPWStr)] string fileName);

        [DllImport(DLL_FILE_NAME, EntryPoint = "SaveRrnCertificateA", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
        public static extern void SaveRrnCertificateA([MarshalAs(UnmanagedType.LPStr)] string fileName);

        [DllImport(DLL_FILE_NAME, EntryPoint = "SaveRrnCertificateW", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        public static extern void SaveRrnCertificateW([MarshalAs(UnmanagedType.LPWStr)] string fileName);

        [DllImport(DLL_FILE_NAME, EntryPoint = "SaveCardToXmlA", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool SaveCardToXmlA([MarshalAs(UnmanagedType.LPStr)] string fileName);

        [DllImport(DLL_FILE_NAME, EntryPoint = "SaveCardToXmlW", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool SaveCardToXmlW([MarshalAs(UnmanagedType.LPWStr)] string fileName);

        [DllImport(DLL_FILE_NAME, EntryPoint = "SavePersonToCsvA", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool SavePersonToCsvA([MarshalAs(UnmanagedType.LPStr)] string fileName);

        [DllImport(DLL_FILE_NAME, EntryPoint = "SavePersonToCsvW", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool SavePersonToCsvW([MarshalAs(UnmanagedType.LPWStr)] string fileName);

        [DllImport(DLL_FILE_NAME, EntryPoint = "SavePhotoA", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
        public static extern void SavePhotoA([In, Out] EIDPicture photo, [MarshalAs(UnmanagedType.LPStr)] string fileName);

        [DllImport(DLL_FILE_NAME, EntryPoint = "SavePhotoW", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)] public static extern void SavePhotoW([In, Out] EIDPicture photo, [MarshalAs(UnmanagedType.LPWStr)] string fileName);

        [DllImport(DLL_FILE_NAME, EntryPoint = "SavePhotoAsBitmapA", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool SavePhotoAsBitmapA([MarshalAs(UnmanagedType.LPStr)] string fileName);

        [DllImport(DLL_FILE_NAME, EntryPoint = "SavePhotoAsBitmapW", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool SavePhotoAsBitmapW([MarshalAs(UnmanagedType.LPWStr)] string fileName);

        [DllImport(DLL_FILE_NAME, EntryPoint = "SavePhotoAsBitmapExA", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool SavePhotoAsBitmapExA(int readerNumber, [MarshalAs(UnmanagedType.LPStr)] string fileName);

        [DllImport(DLL_FILE_NAME, EntryPoint = "SavePhotoAsJpegA", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)][return: MarshalAs(UnmanagedType.Bool)] public static extern bool SavePhotoAsJpegA([MarshalAs(UnmanagedType.LPStr)] string fileName);

        [DllImport(DLL_FILE_NAME, EntryPoint = "SavePhotoAsJpegW", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool SavePhotoAsJpegW([MarshalAs(UnmanagedType.LPWStr)] string fileName);

        [DllImport(DLL_FILE_NAME, EntryPoint = "SavePhotoAsJpegExA", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)][return: MarshalAs(UnmanagedType.Bool)] public static extern bool SavePhotoAsJpegExA(int readerNumber, [MarshalAs(UnmanagedType.LPStr)] string fileName);

        [DllImport(DLL_FILE_NAME, EntryPoint = "SelectReaderByNameA", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool SelectReaderByNameA([MarshalAs(UnmanagedType.LPStr)] string readerName);

        [DllImport(DLL_FILE_NAME, EntryPoint = "GetReaderIndexA", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
        public static extern int GetReaderIndexA([MarshalAs(UnmanagedType.LPStr)] string readerName);

        [DllImport(DLL_FILE_NAME, EntryPoint = "GetReaderNameLenA", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
        public static extern int GetReaderNameLenA(int readerNumber);

        [DllImport(DLL_FILE_NAME, EntryPoint = "GetReaderNameA", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)] public static extern int GetReaderNameA(int readerNumber, StringBuilder destination, int count);

        [DllImport(DLL_FILE_NAME, EntryPoint = "GetISOCodeA", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool GetISOCodeA([MarshalAs(UnmanagedType.LPStr)] string nationality, StringBuilder iso, int bufferSize);

        [DllImport(DLL_FILE_NAME, EntryPoint = "SetTimeServer", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool SetTimeServer([MarshalAs(UnmanagedType.LPWStr)] string timeServer);

        [DllImport(DLL_FILE_NAME, EntryPoint = "GetTimeServer", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool GetTimeServer(StringBuilder buffer, uint size);

        [DllImport(DLL_FILE_NAME, EntryPoint = "ServerAccessible", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool ServerAccessible([MarshalAs(UnmanagedType.LPWStr)] string name);

        [DllImport(DLL_FILE_NAME, EntryPoint = "GetAllFiles", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
        public static extern void GetAllFiles(FolderEnumProcDelegate callback, [MarshalAs(UnmanagedType.LPWStr)] string folderName, [MarshalAs(UnmanagedType.LPWStr)] string searchMask, IntPtr lParam);

        [DllImport(DLL_FILE_NAME, EntryPoint = "GetPictureFromBitmap", CallingConvention = CallingConvention.StdCall)]
        public static extern IntPtr GetPictureFromBitmap(IntPtr bitmap);


        [DllImport(DLL_FILE_NAME, EntryPoint = "DllRegisterServer", CallingConvention = CallingConvention.StdCall)]
        [PreserveSig]
        public static extern int DllRegisterServer();

        [DllImport(DLL_FILE_NAME, EntryPoint = "DllUnregisterServer", CallingConvention = CallingConvention.StdCall)]
        [PreserveSig]
        public static extern int DllUnregisterServer();

    }



}
