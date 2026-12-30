// Copyright (c) 2007 - 2025 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.eFormSportFederationBase.Infrastructure.Data.Entities;

public class DebitBankAccountVersion : PnBase
{
    public int DebitBankAccountId { get; set; }
    public string BankName { get; set; } = null!;
    public string AccountHolderName { get; set; } = null!;
    public string IBAN { get; set; } = null!;
    public string SWIFTCode { get; set; } = null!;
    public string AccountNumber { get; set; } = null!;
    public string Currency { get; set; } = null!;
}
