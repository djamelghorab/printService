// (c) Copyright 2025 Swiss Post Ltd.


// (c) Copyright 2025 Swiss Post Ltd.

using Impression.Configuration.Interfaces;

namespace Impression.Configuration;

public interface IConfiguration : IAddressTransformerConfig,
                                  IApplicationConfig,
                                  IVotingCardConfig,
                                  IVotingCardXmlWriterConfig,
                                  IDirectoryConfig,
                                  IElectorCsvConfig,
                                  IElectorMergerConfig,
                                  IElectorTransformerConfig,
                                  IEncryptionConfig,
                                  IFopRendererConfig,
                                  IGsConfig,
                                  IImageMergerConfig,
                                  IIndexRecordConfig,
                                  IPostScriptProcessorConfig,
                                  IReportConfig,
                                  IReportMergerConfig,
                                  IContestMergerConfig,
                                  ISignatureConfig,
                                  ISupervisorConfig,
                                  IXslTransformerConfig,
                                  IDynamicDataMatrixConfig
{
}
