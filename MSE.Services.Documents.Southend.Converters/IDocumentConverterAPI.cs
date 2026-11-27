using System.Collections.Generic;

namespace MSE.Services.Documents.Southend.Converters
{
    public interface IDocumentConverterAPI
    {
        KeyValuePair<bool,byte[]> DocumentToPDF(byte[] document, string fileExtension);

        KeyValuePair<bool, byte[]> AppendDocumentToPDF(byte[] document, string fileExtension, byte[] pdf);

        KeyValuePair<bool, byte[]> DocumentOverlay(byte[] document, byte[] overlay);

        KeyValuePair<bool, byte[]> DocumentThumbnail(byte[] document, string id);
    }
}
