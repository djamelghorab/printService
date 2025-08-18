// (c) Copyright 2025 Swiss Post Ltd.

using Impression.Bo.VotingCard;
using Impression.Business.Utils.Ext;
using Impression.Configuration.Interfaces;
using Impression.Contract;
using Impression.Enums;
using System.Collections.Generic;
using System.IO;
using ZXing;
using ZXing.Datamatrix;
using ZXing.Datamatrix.Encoder;

namespace Impression.Business.DataMatrixCode;

public class DynamicDataMatrixCodeWriter
{
    private Logging.ILogger Logger => Logging.Logger.GetInstance(typeof(DynamicDataMatrixCodeWriter));
    private readonly IDynamicDataMatrixConfig _dynamicDataMatrixConfig;

    private static readonly Dictionary<string, object> _contentLocks = [];
    private static readonly object _globalLock = new();

    public DynamicDataMatrixCodeWriter(IDynamicDataMatrixConfig dynamicDataMatrixConfig)
    {
        _dynamicDataMatrixConfig = dynamicDataMatrixConfig;
    }

    public void Write(VotingCardLayout votingCardLayout, DynamicDataMatrixCode dynamicDataMatrixCode)
    {
        dynamicDataMatrixCode.VotingCardId = votingCardLayout.VotingCardId;

        if (dynamicDataMatrixCode.IsOutGoingMailDynamic)
        {
            CheckAndWrite(votingCardLayout, dynamicDataMatrixCode, true);
        }

        if (dynamicDataMatrixCode.IsReturnMailDynamic)
        {
            CheckAndWrite(votingCardLayout, dynamicDataMatrixCode, false);
        }
    }

    private static object GetContentLock(string content)
    {
        lock (_globalLock)
        {
            if (!_contentLocks.TryGetValue(content, out object contentLock))
            {
                contentLock = new object();
                _contentLocks[content] = contentLock;
            }

            return contentLock;
        }
    }

    private void CheckAndWrite(VotingCardLayout votingCardLayout, DynamicDataMatrixCode dynamicDataMatrixCode, bool isOutgoing)
    {
        CheckDataMatrixValidity(dynamicDataMatrixCode, isOutgoing);
        string content = GetDmcContent(dynamicDataMatrixCode, isOutgoing);
        string dmcFilePath = GetDmcFilePath(votingCardLayout, content);

        object contentLock = GetContentLock(content);

        lock (contentLock)
        {
            if (!File.Exists(dmcFilePath))
            {
                WriteDataMatrix(content, dmcFilePath);
            }
        }

        if (isOutgoing)
        {
            votingCardLayout.ImageDataMatrixFileOutgoingMail = dmcFilePath.FopFilePath();
            votingCardLayout.OutgoingDmcWidth = "14mm";
        }
        else
        {
            votingCardLayout.ImageDataMatrixFileReturnMail = dmcFilePath.FopFilePath();
            votingCardLayout.ReturnDmcWidth = "14mm";
        }
    }

    internal void CheckDataMatrixValidity(DynamicDataMatrixCode dynamicDataMatrixCode, bool isOutgoing)
    {
        string senderInvoiceReferenceNumber = isOutgoing ? dynamicDataMatrixCode.OutgoingSenderInvoiceReferenceNumber : dynamicDataMatrixCode.ReturnSenderInvoiceReferenceNumber;
        var senderInvoiceReferenceNumberInvalid = isOutgoing ? Error.DynamicDataMatrixOutgoingSenderInvoiceReferenceNumberInvalid : Error.DynamicDataMatrixReturnSenderInvoiceReferenceNumberInvalid;

        Ensure.IsNumericAndOfCorrectLength(senderInvoiceReferenceNumber, 8, senderInvoiceReferenceNumberInvalid);
        Ensure.IsAlphanumericAndOfEnoughLength(dynamicDataMatrixCode.VotingCardId, 22, Error.DynamicDataMatrixVotingCardIdInvalid);
    }

    internal string GetDmcFilePath(VotingCardLayout votingCardLayout, string content)
    {
        return $"{_dynamicDataMatrixConfig.DmcGenerationDir}\\{votingCardLayout.EvotingConfigFileName}\\{content}.bmp";
    }

    internal void WriteDataMatrix(string content, string filePath)
    {
        bool[,] bitMatrix = EncodeDmcContent(content);
        byte[] imageMatrix = GenerateOneBitPerPixelBmpFromMatrix(bitMatrix);
        Directory.CreateDirectory(Path.GetDirectoryName(filePath));
        File.WriteAllBytes(filePath, imageMatrix);
    }

    internal string GetDmcContent(DynamicDataMatrixCode dynamicDataMatrixCode, bool isOutgoing)
    {
        string senderInvoiceReferenceNumber = isOutgoing ? dynamicDataMatrixCode.OutgoingSenderInvoiceReferenceNumber : dynamicDataMatrixCode.ReturnSenderInvoiceReferenceNumber;

        // The end of the VotingCardId is always the same (A13ECA37FA) thus it can be removed
        string truncatedVotingCardId = dynamicDataMatrixCode.VotingCardId.Substring(0, 22);

        return string.Format(
            "{0}{1}{2}{3}{4}{5}{6}{7}{8}{9}{10}",
            dynamicDataMatrixCode.ISOCountryCode,
            dynamicDataMatrixCode.GroupUnit,
            _dynamicDataMatrixConfig.DmcType,
            senderInvoiceReferenceNumber,
            _dynamicDataMatrixConfig.DmcOrderNumber,
            _dynamicDataMatrixConfig.DmcConsignmentNumber,
            _dynamicDataMatrixConfig.DmcAddressBlockFunction,
            dynamicDataMatrixCode.ReturnInstructions,
            _dynamicDataMatrixConfig.DmcAddressIdReturnAddress,
            _dynamicDataMatrixConfig.DmcFrankingLicenseNumber,
            truncatedVotingCardId
        );
    }

    /// <summary>
    /// Should only be used with a 75 character string to produce a 26x26 bitMatrix without margins.
    /// </summary>
    internal bool[,] EncodeDmcContent(string content)
    {
        var dataMatrixWriter = new DataMatrixWriter();
        var hints = new Dictionary<EncodeHintType, object>
        {
            { EncodeHintType.DATA_MATRIX_SHAPE, SymbolShapeHint.FORCE_SQUARE},
            { EncodeHintType.MARGIN, 0 }
        };

        var bitMatrix = dataMatrixWriter.encode(content, BarcodeFormat.DATA_MATRIX, 0, 0, hints);
        bool[,] result = new bool[bitMatrix.Height, bitMatrix.Width];

        for (int y = 0; y < bitMatrix.Height; y++)
        {
            for (int x = 0; x < bitMatrix.Width; x++)
            {
                result[y, x] = bitMatrix[x, y];
            }
        }

        return result;
    }

    /// <summary>
    /// Generates a 1-bit-per-pixel (1bpp) BMP image from a 2D boolean matrix.
    /// This ensure efficient storage memory usage.
    /// </summary>
    /// <returns>
    /// A byte array containing the BMP image data, including headers, color palette,
    /// and pixel data in bottom-up format, suitable for saving to a .bmp file.
    /// </returns>
    internal byte[] GenerateOneBitPerPixelBmpFromMatrix(bool[,] matrix)
    {
        int height = matrix.GetLength(0);
        int width = matrix.GetLength(1);

        if (height != 26 || width != 26)
        {
            Logger.Warning(
                Warning.DynamicDataMatrixIncorrectModuleSize,
                "DynamicDataMatrix width and height : [{0}x{1}]",
                width,
                height);
        }

        using var memoryStream = new MemoryStream();
        using var binaryWriter = new BinaryWriter(memoryStream);

        int rowSize = ((width + 31) / 32) * 4; // Must pad to 4 bytes → 4 bytes per row
        int pixelDataSize = rowSize * height;
        int fileSize = 14 + 40 + 8 + pixelDataSize;

        // BMP HEADER
        binaryWriter.Write((ushort)0x4D42); // Signature "BM"
        binaryWriter.Write(fileSize);       // File size
        binaryWriter.Write(0);              // Reserved
        binaryWriter.Write(14 + 40 + 8);    // Offset to pixel data

        // DIB HEADER (BITMAPINFOHEADER)
        binaryWriter.Write(40);             // DIB header size
        binaryWriter.Write(width);          // Width
        binaryWriter.Write(height);         // Height (positive = bottom-up)
        binaryWriter.Write((ushort)1);      // Color planes
        binaryWriter.Write((ushort)1);      // Bits per pixel
        binaryWriter.Write(0);              // Compression (none)
        binaryWriter.Write(pixelDataSize);  // Image size
        binaryWriter.Write(0); binaryWriter.Write(0); // Pixels per meter
        binaryWriter.Write(0); binaryWriter.Write(0); // Color table size / important colors

        // COLOR PALETTE (BLACK/WHITE)
        binaryWriter.Write(0x00000000);     // Black
        binaryWriter.Write(0x00FFFFFF);     // White

        // PIXEL DATA (bottom-up)
        for (int y = height - 1; y >= 0; y--)
        {
            byte[] row = new byte[rowSize];

            for (int x = 0; x < width; x++)
            {
                if (!matrix[y, x])
                {
                    int byteIndex = x / 8;
                    int bit = 7 - (x % 8);
                    row[byteIndex] |= (byte)(1 << bit);
                }
            }

            binaryWriter.Write(row);
        }

        return memoryStream.ToArray();
    }
}