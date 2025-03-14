// (c) Copyright 2025 Swiss Post Ltd.

using Impression.CantonConfiguration.Interfaces;

namespace Impression.CantonConfiguration;

public interface IConfiguration : IAddressTransformerConfig,
                                  IApplicationConfig,
                                  IVotingCardConfig,
                                  IVotingCardXmlWriterConfig,
                                  ICoverPageConfig,
                                  IDirectoryConfig,
                                  IElectorCsvConfig,
                                  IElectorMergerConfig,
                                  IElectorTransformerConfig,
                                  IElectionsConfig,
                                  IEncryptionConfig,
                                  IFopRendererConfig,
                                  IGsConfig,
                                  IImageMergerConfig,
                                  IIndexRecordConfig,
                                  IPageNumberConfig,
                                  IPostScriptProcessorConfig,
                                  IReportConfig,
                                  IReportMergerConfig,
                                  IContestMergerConfig,
                                  ISignatureConfig,
                                  ISupervisorConfig,
                                  IXslTransformerConfig
{
}
