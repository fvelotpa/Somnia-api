using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Anagrafica ditta : dati aggiuntivi per pratiche CCIAA
/// </summary>
[Table("anaditaf")]
public partial class anaditaf
{
    /// <summary>
    /// Codice ditta
    /// </summary>
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Oggetto sociale : 1&apos; parte
    /// </summary>
    [StringLength(60)]
    [Unicode(false)]
    public string af_oggetto1 { get; set; } = null!;

    /// <summary>
    ///                          2&apos; parte
    /// </summary>
    [StringLength(60)]
    [Unicode(false)]
    public string af_oggetto2 { get; set; } = null!;

    /// <summary>
    ///                          3&apos; parte
    /// </summary>
    [StringLength(60)]
    [Unicode(false)]
    public string af_oggetto3 { get; set; } = null!;

    /// <summary>
    /// Iscrizioni in albi e ruoli : codice ente (ALB)                 [tabcalb]
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string af_albcdtalb { get; set; } = null!;

    /// <summary>
    ///                                    codice denominazione (RAL)  [tabcral]
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string af_albcdtral { get; set; } = null!;

    /// <summary>
    ///                                    data iscrizione
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime af_albiscrdt { get; set; }

    /// <summary>
    ///                                    numero iscrizione
    /// </summary>
    [StringLength(10)]
    [Unicode(false)]
    public string af_albiscrnu { get; set; } = null!;

    /// <summary>
    ///                                    sigla provincia                      [tabprov]
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string af_albiscrpr { get; set; } = null!;

    /// <summary>
    /// Licenze o autorizzazioni:codice ente o autorità  (LIC)  [tabclic]
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string af_liccdtlic { get; set; } = null!;

    /// <summary>
    ///                                    codice denominazione (LDN)  [tabcldn]
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string af_liccdtldn { get; set; } = null!;

    /// <summary>
    ///                                    data
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? af_liciscrdt { get; set; }

    /// <summary>
    ///                                    numero
    /// </summary>
    [StringLength(10)]
    [Unicode(false)]
    public string af_liciscrnu { get; set; } = null!;

    /// <summary>
    /// Codice tabella forma giuridica ordin. (FGO)                [tabcfgo]
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string af_codtbfgo { get; set; } = null!;

    /// <summary>
    ///                      forma giuridica REA    (FGS)                [tabcfgs]
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string af_codtbfgs { get; set; } = null!;

    /// <summary>
    ///                      settore merceologico  (MER)                [tabcmer]
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string af_codtbmer { get; set; } = null!;

    /// <summary>
    ///                      settore attività           (SET)                 [tabcset]
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string af_codtbset { get; set; } = null!;

    /// <summary>
    ///                      ufficio del registro      (URG)                [tabcurg]
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string af_codtburg { get; set; } = null!;

    /// <summary>
    ///                      carattere attività        (APA)                 [tabcapa]
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string af_codtbapa { get; set; } = null!;
}
