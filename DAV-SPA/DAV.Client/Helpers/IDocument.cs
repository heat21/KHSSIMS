using QuestPDF.Infrastructure;

namespace DAV.Client.Helpers
{
	public interface IDocument
	{
		DocumentMetadata GetMetadata();
		DocumentSettings GetSettings();
		void Compose(IDocumentContainer container);
	}
}
