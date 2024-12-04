using Impression.Business.Configuration.Interfaces;

namespace Impression.Business.Configuration;

public interface IConfiguration : IAdresseTransformerConfig,
                                  IApplicationConfig,
                                  IAxCryptConfig,
                                  ICarteVoteConfig,
                                  ICarteVoteXmlWriterConfig,
                                  ICoverPageConfig,
                                  IDirectoryConfig,
                                  IElecteurCsvConfig,
                                  IElecteurMergerConfig,
                                  IElecteurTransformerConfig,
                                  IElectionsConfig,
                                  IFopRendererConfig,
                                  IGsConfig,
                                  IImageMergerConfig,
                                  IIndexRecordConfig,
                                  INombreDePageConfig,
                                  IPsPostProcessorConfig,
                                  IReportConfig,
                                  IReportMergerConfig,
                                  IScrutinMergerConfig,
                                  ISignatureConfig,
                                  ISupervisorConfig,
                                  IXslTransformerConfig
{
}
